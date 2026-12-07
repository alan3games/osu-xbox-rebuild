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


    // V21-4E: Individual mouse diagnostics.
    private sealed class DeviceSample
    {
        public MouseState State;
        public ulong Sequence;
        public ulong Timestamp;
        public bool Ready;
        // V21-4F: Reading freshness diagnostics.
        public long Samples;
        public long FreshReadings;
        public long RepeatedReadings;
        public long SequenceChanges;
        public long TimestampChanges;
        public bool HasReading;
        public int LastStatus = int.MinValue;
        public long Changes;
        public long Failures;
        public int LastHr = int.MinValue;
        public long LastSummary;
    }

    private static readonly
        System.Collections.Generic.Dictionary<IntPtr, DeviceSample>
        individual = new();

    private static void ProbeIndividual(IntPtr instance)
    {
        IntPtr[] devices =
            GameInputDevices.AcquireDevices(MouseKind);

        try
        {
            var stale =
                new System.Collections.Generic.List<IntPtr>();

            foreach (var entry in individual)
            {
                if (Array.IndexOf(devices, entry.Key) < 0)
                    stale.Add(entry.Key);
            }

            foreach (IntPtr device in stale)
            {
                individual.Remove(device);
                Write($"INDIVIDUAL REMOVED: Device=0x{device.ToInt64():X}");
            }

            IntPtr* table = *(IntPtr**)instance;

            var current =
                (delegate* unmanaged[Stdcall]<
                    IntPtr, int, IntPtr, IntPtr*, int>)table[4];

            foreach (IntPtr device in devices)
            {
                if (!individual.TryGetValue(device, out var sample))
                {
                    sample = new DeviceSample();
                    individual.Add(device, sample);

                    Write($"INDIVIDUAL START: Device=0x{device.ToInt64():X}");
                }

                IntPtr reading = IntPtr.Zero;
                IntPtr verified = IntPtr.Zero;
                IntPtr source = IntPtr.Zero;

                try
                {
                    int hr = current(
                        instance,
                        MouseKind,
                        device,
                        &reading);

                    if (sample.LastHr != hr)
                    {
                        sample.LastHr = hr;

                        Write(
                            $"INDIVIDUAL HR: Device=0x{device.ToInt64():X}, " +
                            $"HR=0x{unchecked((uint)hr):X8}");
                    }

                    if (hr < 0 || reading == IntPtr.Zero)
                    {
                        sample.Failures++;
                        sample.Ready = false;
                        continue;
                    }

                    IntPtr* rt = *(IntPtr**)reading;

                    var query =
                        (delegate* unmanaged[Stdcall]<
                            IntPtr, Guid*, IntPtr*, int>)rt[0];

                    Guid iid = ReadingId;

                    int qhr = query(
                        reading, &iid, &verified);

                    if (qhr < 0 || verified == IntPtr.Zero)
                    {
                        sample.Failures++;
                        sample.Ready = false;
                        continue;
                    }

                    IntPtr* vt = *(IntPtr**)verified;

                    var getKind =
                        (delegate* unmanaged[Stdcall]<
                            IntPtr, int>)vt[3];

                    var getSequence =
                        (delegate* unmanaged[Stdcall]<
                            IntPtr, int, ulong>)vt[4];

                    var getTimestamp =
                        (delegate* unmanaged[Stdcall]<
                            IntPtr, ulong>)vt[5];

                    var getDevice =
                        (delegate* unmanaged[Stdcall]<
                            IntPtr, IntPtr*, void>)vt[6];

                    var getMouse =
                        (delegate* unmanaged[Stdcall]<
                            IntPtr, MouseState*, byte>)vt[16];

                    int kind = getKind(verified);

                    ulong sequence =
                        getSequence(verified, MouseKind);

                    ulong timestamp =
                        getTimestamp(verified);

                    MouseState state = default;

                    if (getMouse(verified, &state) == 0)
                    {
                        sample.Failures++;
                        sample.Ready = false;
                        continue;
                    }

                    sample.Samples++;

                    bool sequenceChanged =
                        sample.HasReading &&
                        sequence != sample.Sequence;

                    bool timestampChanged =
                        sample.HasReading &&
                        timestamp != sample.Timestamp;

                    if (sequenceChanged)
                        sample.SequenceChanges++;

                    if (timestampChanged)
                        sample.TimestampChanges++;

                    if (!sample.HasReading ||
                        sequenceChanged ||
                        timestampChanged)
                    {
                        sample.FreshReadings++;
                    }
                    else
                    {
                        sample.RepeatedReadings++;
                    }

                    sample.HasReading = true;

                    bool changed =
                        !sample.Ready ||
                        state.X != sample.State.X ||
                        state.Y != sample.State.Y ||
                        state.Buttons != sample.State.Buttons ||
                        state.WheelX != sample.State.WheelX ||
                        state.WheelY != sample.State.WheelY;

                    if (changed)
                    {
                        sample.Changes++;

                        long dx = sample.Ready
                            ? state.X - sample.State.X : 0;

                        long dy = sample.Ready
                            ? state.Y - sample.State.Y : 0;

                        if (sample.Changes <= 100 ||
                            sample.Changes % 100 == 0 ||
                            state.Buttons != sample.State.Buttons)
                        {
                            getDevice(verified, &source);

                            Write(
                                $"INDIVIDUAL STATE: " +
                                $"Requested=0x{device.ToInt64():X}, " +
                                $"Source=0x{source.ToInt64():X}, " +
                                $"Kind=0x{kind:X}, " +
                                $"Seq={sequence}, Time={timestamp}, " +
                                $"X={state.X}, Y={state.Y}, " +
                                $"DX={dx}, DY={dy}, " +
                                $"Buttons=0x{state.Buttons:X}, " +
                                $"WheelX={state.WheelX}, " +
                                $"WheelY={state.WheelY}");
                        }
                    }

                    sample.State = state;
                    sample.Sequence = sequence;
                    sample.Timestamp = timestamp;
                    sample.Ready = true;
                }
                finally
                {
                    Release(source);
                    Release(verified);
                    Release(reading);

                    long now = Environment.TickCount64;

                    if (now - sample.LastSummary >= 2000)
                    {
                        IntPtr* dt = *(IntPtr**)device;

                        var getStatus =
                            (delegate* unmanaged[Stdcall]<
                                IntPtr, int>)dt[4];

                        int status = getStatus(device);

                        if (sample.LastStatus != status)
                        {
                            sample.LastStatus = status;

                            Write(
                                $"INDIVIDUAL STATUS: " +
                                $"Device=0x{device.ToInt64():X}, " +
                                $"Status=0x{status:X8}, " +
                                $"Connected={(status & 1) != 0}, " +
                                $"InputEnabled={(status & 2) != 0}, " +
                                $"RawIoEnabled={(status & 8) != 0}");
                        }

                        Write(
                            $"INDIVIDUAL SUMMARY: " +
                            $"Device=0x{device.ToInt64():X}, " +
                            $"Samples={sample.Samples}, " +
                            $"Fresh={sample.FreshReadings}, " +
                            $"Repeated={sample.RepeatedReadings}, " +
                            $"SequenceChanges={sample.SequenceChanges}, " +
                            $"TimestampChanges={sample.TimestampChanges}, " +
                            $"Changes={sample.Changes}, " +
                            $"Failures={sample.Failures}, " +
                            $"Seq={sample.Sequence}, " +
                            $"Time={sample.Timestamp}");

                        sample.LastSummary = now;
                    }
                }
            }
        }
        finally
        {
            foreach (IntPtr device in devices)
                GameInputDevices.ReleaseDevice(device);
        }
    }


    // V21-4H: Native mouse callback diagnostics.
    // V21-4I: Diagnostic isolation.
    private static ulong callbackToken;
    private static bool callbackRegistered;
    private static long callbackInspected;
    private static long individualErrors;
    private static long callbackCount;
    private static long callbackOverruns;
    private static long callbackFailures;

    [System.Runtime.InteropServices.UnmanagedCallersOnly(
        CallConvs = new[] {
            typeof(System.Runtime.CompilerServices.CallConvStdcall)
        })]
    private static void OnMouseReading(
        ulong token,
        IntPtr context,
        IntPtr reading,
        byte overrun)
    {
        try
        {
            long count =
                Interlocked.Increment(ref callbackCount);

            if (overrun != 0)
                Interlocked.Increment(ref callbackOverruns);

            if (reading == IntPtr.Zero)
            {
                Interlocked.Increment(ref callbackFailures);
                return;
            }

            // Limit detailed logging.
            if (count > 100 && count % 100 != 0)
                return;

            Interlocked.Increment(ref callbackInspected);

            IntPtr verified = IntPtr.Zero;
            IntPtr source = IntPtr.Zero;

            try
            {
                IntPtr* rt = *(IntPtr**)reading;

                var query =
                    (delegate* unmanaged[Stdcall]<
                        IntPtr, Guid*, IntPtr*, int>)rt[0];

                Guid iid = ReadingId;

                int hr = query(
                    reading, &iid, &verified);

                if (hr < 0 || verified == IntPtr.Zero)
                {
                    Interlocked.Increment(
                        ref callbackFailures);
                    return;
                }

                IntPtr* vt = *(IntPtr**)verified;

                var getSequence =
                    (delegate* unmanaged[Stdcall]<
                        IntPtr, int, ulong>)vt[4];

                var getTimestamp =
                    (delegate* unmanaged[Stdcall]<
                        IntPtr, ulong>)vt[5];

                var getDevice =
                    (delegate* unmanaged[Stdcall]<
                        IntPtr, IntPtr*, void>)vt[6];

                var getMouse =
                    (delegate* unmanaged[Stdcall]<
                        IntPtr, MouseState*, byte>)vt[16];

                MouseState state = default;

                if (getMouse(verified, &state) == 0)
                {
                    Interlocked.Increment(
                        ref callbackFailures);
                    return;
                }

                getDevice(verified, &source);

                Write(
                    $"CALLBACK STATE #{count}: " +
                    $"Device=0x{source.ToInt64():X}, " +
                    $"Seq={getSequence(verified, MouseKind)}, " +
                    $"Time={getTimestamp(verified)}, " +
                    $"X={state.X}, Y={state.Y}, " +
                    $"Buttons=0x{state.Buttons:X}, " +
                    $"WheelX={state.WheelX}, " +
                    $"WheelY={state.WheelY}, " +
                    $"Overrun={overrun != 0}");
            }
            finally
            {
                Release(source);
                Release(verified);
            }
        }
        catch
        {
            Interlocked.Increment(ref callbackFailures);
        }
    }

    private static void RegisterMouseCallback(
        IntPtr instance)
    {
        string flag = Path.Combine(
            ApplicationData.Current.LocalFolder.Path,
            "gameinput-callback.txt");

        if (!File.Exists(flag) ||
            File.ReadAllText(flag).Trim() != "1")
        {
            Write("CALLBACK: Disabled");
            return;
        }

        IntPtr* table = *(IntPtr**)instance;

        var register =
            (delegate* unmanaged[Stdcall]<
                IntPtr,
                IntPtr,
                int,
                float,
                IntPtr,
                delegate* unmanaged[Stdcall]<
                    ulong, IntPtr, IntPtr, byte, void>,
                ulong*,
                int>)table[8];

        ulong token = 0;

        int hr = register(
            instance,
            IntPtr.Zero,
            MouseKind,
            0.0f,
            IntPtr.Zero,
            &OnMouseReading,
            &token);

        callbackRegistered = hr >= 0 && token != 0;
        callbackToken = callbackRegistered ? token : 0;

        Write(
            $"CALLBACK REGISTER: " +
            $"HR=0x{unchecked((uint)hr):X8}, " +
            $"Token={token}");
    }

    private static void Run(IntPtr instance)
    {
        Write("===== NATIVE MOUSE PROBE START =====");
        try
        {
            RegisterMouseCallback(instance);
        }
        catch (Exception ex)
        {
            Write("CALLBACK REGISTER ERROR: " + ex);
        }
        long callbackSummary = 0;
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

                try
                {
                    ProbeIndividual(instance);
                }
                catch (Exception ex)
                {
                    long errors = ++individualErrors;

                    if (errors <= 5 || errors % 100 == 0)
                        Write("INDIVIDUAL ERROR: " + ex);
                }

                long callbackNow = Environment.TickCount64;

                if (callbackRegistered &&
                    callbackNow - callbackSummary >= 2000)
                {
                    Write(
                        $"CALLBACK SUMMARY: " +
                        $"Token={callbackToken}, " +
                        $"Events={Interlocked.Read(ref callbackCount)}, " +
                        $"Inspected={Interlocked.Read(ref callbackInspected)}, " +
                        $"Overruns={Interlocked.Read(ref callbackOverruns)}, " +
                        $"Failures={Interlocked.Read(ref callbackFailures)}");

                    callbackSummary = callbackNow;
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
