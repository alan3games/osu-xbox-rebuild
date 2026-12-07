using System;
using System.IO;
using System.Threading;
using System.Runtime.InteropServices;
using Windows.Storage;

namespace UwpOsu;

internal static unsafe class GameInputMouseReader
{
    private const int MouseKind = 0x20;

    private static readonly Guid ReadingId =
        new Guid("2156947A-E1FA-4DE0-A30B-D812931DBD8D");

    private static readonly string LogPath =
        Path.Combine(
            ApplicationData.Current.LocalFolder.Path,
            "native-mouse.log");

    private static int started;

    [StructLayout(LayoutKind.Explicit, Size = 40)]
    private struct MouseState
    {
        [FieldOffset(0)] public uint Buttons;
        [FieldOffset(8)] public long X;
        [FieldOffset(16)] public long Y;
        [FieldOffset(24)] public long WheelX;
        [FieldOffset(32)] public long WheelY;
    }

    private static void Write(string message)
    {
        try
        {
            osu.Framework.Logging.XboxLogRotation.Append(
                LogPath,
                $"{DateTime.Now:HH:mm:ss.fff} V21 {message}\n");
        }
        catch
        {
        }
    }

    private static void Release(IntPtr instance)
    {
        if (instance == IntPtr.Zero)
            return;

        IntPtr* table = *(IntPtr**)instance;

        var release =
            (delegate* unmanaged[Stdcall]
                <IntPtr, uint>)table[2];

        release(instance);
    }

    internal static void Start(IntPtr instance)
    {
        try
        {
            string flag = Path.Combine(
                ApplicationData.Current.LocalFolder.Path,
                "gameinput-mouse.txt");

            if (!File.Exists(flag) ||
                File.ReadAllText(flag).Trim() != "1")
                return;

            if (instance == IntPtr.Zero ||
                Interlocked.Exchange(ref started, 1) != 0)
                return;

            Thread worker = new Thread(() => Run(instance))
            {
                IsBackground = true,
                Name = "GameInput Mouse Probe"
            };

            worker.Start();
        }
        catch (Exception ex)
        {
            Write("START ERROR: " + ex);
        }
    }

    private static void Run(IntPtr instance)
    {
        Write("===== NATIVE MOUSE PROBE START =====");
        Write($"MouseStateSize={sizeof(MouseState)}");
        Write("Mode=DiagnosticOnly");

        IntPtr* table = *(IntPtr**)instance;

        var current =
            (delegate* unmanaged[Stdcall]
                <IntPtr, int, IntPtr, IntPtr*, int>)table[4];

        MouseState previous = default;
        bool hasPrevious = false;

        long samples = 0;
        long changes = 0;
        long failures = 0;

        int lastHr = int.MinValue;

        long lastSummary = Environment.TickCount64;

        try
        {
            while (true)
            {
                IntPtr reading = IntPtr.Zero;
                IntPtr verified = IntPtr.Zero;

                try
                {
                    int hr = current(
                        instance,
                        MouseKind,
                        IntPtr.Zero,
                        &reading);

                    if (hr != lastHr)
                    {
                        Write($"GetCurrentReading HR=0x{unchecked((uint)hr):X8}");
                        lastHr = hr;
                    }

                    if (hr >= 0 && reading != IntPtr.Zero)
                    {
                        IntPtr* rt = *(IntPtr**)reading;

                        var query =
                            (delegate* unmanaged[Stdcall]
                                <IntPtr, Guid*, IntPtr*, int>)rt[0];

                        Guid iid = ReadingId;

                        int qhr = query(
                            reading, &iid, &verified);

                        if (qhr >= 0 &&
                            verified != IntPtr.Zero)
                        {
                            IntPtr* vt = *(IntPtr**)verified;

                            var mouse =
                                (delegate* unmanaged[Stdcall]
                                    <IntPtr, MouseState*, byte>)vt[16];

                            MouseState state = default;

                            if (mouse(verified, &state) != 0)
                            {
                                samples++;

                                bool changed =
                                    !hasPrevious ||
                                    state.X != previous.X ||
                                    state.Y != previous.Y ||
                                    state.Buttons != previous.Buttons ||
                                    state.WheelX != previous.WheelX ||
                                    state.WheelY != previous.WheelY;

                                if (changed)
                                {
                                    changes++;

                                    long dx = hasPrevious
                                        ? state.X - previous.X : 0;

                                    long dy = hasPrevious
                                        ? state.Y - previous.Y : 0;

                                    if (changes <= 100 ||
                                        changes % 100 == 0 ||
                                        state.Buttons != previous.Buttons)
                                    {
                                        Write(
                                            $"STATE #{changes}: " +
                                            $"X={state.X}, Y={state.Y}, " +
                                            $"DX={dx}, DY={dy}, " +
                                            $"Buttons=0x{state.Buttons:X}, " +
                                            $"WheelX={state.WheelX}, " +
                                            $"WheelY={state.WheelY}");
                                    }

                                    previous = state;
                                    hasPrevious = true;
                                }
                            }
                            else
                            {
                                failures++;
                                hasPrevious = false;

                                if (failures <= 5)
                                    Write("GetMouseState returned false");
                            }
                        }
                        else
                        {
                            failures++;
                            hasPrevious = false;

                            if (failures <= 5)
                                Write($"Reading QI failed: 0x{unchecked((uint)qhr):X8}");
                        }
                    }
                    else
                    {
                        failures++;
                        hasPrevious = false;
                    }
                }
                finally
                {
                    Release(verified);
                    Release(reading);
                }

                long now = Environment.TickCount64;

                if (now - lastSummary >= 2000)
                {
                    Write(
                        $"SUMMARY: Samples={samples}, " +
                        $"Changes={changes}, Failures={failures}");

                    lastSummary = now;
                }

                Thread.Sleep(8);
            }
        }
        catch (Exception ex)
        {
            Write("PROBE ERROR: " + ex);
        }

        Write("===== NATIVE MOUSE PROBE STOP =====");
    }
}
