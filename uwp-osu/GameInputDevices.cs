using System;
using System.IO;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Windows.Storage;

namespace UwpOsu;

internal static unsafe class GameInputDevices
{
    private const int Keyboard = 0x10;
    private const int Mouse = 0x20;
    private const int Gamepad = 0x40000;

    private const int AnyStatus = 0xFFFFFF;
    private const int BlockingEnumeration = 2;

    private static readonly ConcurrentQueue<string> events = new();
    private static int eventCount;

    // V21-3E.1B: Persistent device monitor.
    private static readonly ConcurrentDictionary<
        (int Kind, IntPtr Device), string> connected = new();

    // V21-4D: Owned native device references.
    private static readonly object deviceLock = new();

    private static void AddRefDevice(IntPtr device)
    {
        IntPtr* table = *(IntPtr**)device;
        var addRef =
            (delegate* unmanaged[Stdcall]<
                IntPtr, uint>)table[1];

        addRef(device);
    }

    internal static void ReleaseDevice(IntPtr device)
    {
        if (device == IntPtr.Zero)
            return;

        IntPtr* table = *(IntPtr**)device;
        var release =
            (delegate* unmanaged[Stdcall]<
                IntPtr, uint>)table[2];

        release(device);
    }

    internal static IntPtr[] AcquireDevices(int kind)
    {
        lock (deviceLock)
        {
            var devices =
                new System.Collections.Generic.List<IntPtr>();

            try
            {
                foreach (var entry in connected)
                {
                    if (entry.Key.Kind != kind)
                        continue;

                    IntPtr device = entry.Key.Device;
                    AddRefDevice(device);

                    try
                    {
                        devices.Add(device);
                    }
                    catch
                    {
                        ReleaseDevice(device);
                        throw;
                    }
                }

                return devices.ToArray();
            }
            catch
            {
                foreach (IntPtr device in devices)
                    ReleaseDevice(device);

                throw;
            }
        }
    }

    private static int monitorStarted;
    private static int monitorRegistrations;
    private static long monitorEvents;
    private static int monitorReady;

    internal static string MonitorSnapshot()
    {
        if (Volatile.Read(ref monitorStarted) == 0)
            return "Native monitor: Disabled";

        if (Volatile.Read(ref monitorReady) == 0)
            return "Native monitor: Initializing";

        var text = new System.Text.StringBuilder();

        text.Append("Native filters: ");
        text.Append(Volatile.Read(ref monitorRegistrations));
        text.Append("/3");

        text.Append("\nDevice events: ");
        text.Append(Interlocked.Read(ref monitorEvents));

        int shown = 0;

        foreach (var entry in connected)
        {
            if (shown++ >= 8)
                break;

            text.Append("\n");
            text.Append(KindName(entry.Key.Kind));
            text.Append(": Connected");
            text.Append("\n");
            text.Append(entry.Value);
        }

        if (connected.IsEmpty)
            text.Append("\nNo native devices reported");

        return text.ToString();
    }


    private static readonly Guid DeviceInterfaceId =
        new Guid("31DD86FB-4C1B-408A-868F-439B3CD47125");

    private static string ReadDeviceIdentity(IntPtr device)
    {
        if (device == IntPtr.Zero)
            return "Identity=Unavailable";

        IntPtr verified = IntPtr.Zero;

        try
        {
            IntPtr* table = *(IntPtr**)device;

            var query =
                (delegate* unmanaged[Stdcall]<
                    IntPtr, Guid*, IntPtr*, int>)table[0];

            Guid iid = DeviceInterfaceId;

            int hr = query(device, &iid, &verified);

            if (hr < 0 || verified == IntPtr.Zero)
            {
                verified = IntPtr.Zero;

                return $"DeviceQI=0x{unchecked((uint)hr):X8}, " +
                       "Identity=Unavailable";
            }

            IntPtr* verifiedTable = *(IntPtr**)verified;

            var getInfo =
                (delegate* unmanaged[Stdcall]<
                    IntPtr, IntPtr>)verifiedTable[3];

            IntPtr info = getInfo(verified);

            if (info == IntPtr.Zero)
                return "DeviceQI=OK, Info=Null";

            uint size = *(uint*)info;

            if (size < 8)
                return $"DeviceQI=OK, InfoSize={size}, Identity=Unavailable";

            ushort vendor = *(ushort*)((byte*)info + 4);
            ushort product = *(ushort*)((byte*)info + 6);

            return $"DeviceQI=OK, InfoSize={size}, " +
                   $"VID=0x{vendor:X4}, PID=0x{product:X4}";
        }
        catch (Exception ex)
        {
            return $"IdentityError={ex.GetType().Name}";
        }
        finally
        {
            if (verified != IntPtr.Zero)
            {
                IntPtr* table = *(IntPtr**)verified;

                var release =
                    (delegate* unmanaged[Stdcall]<
                        IntPtr, uint>)table[2];

                release(verified);
            }
        }
    }

    private static void Write(string message)
    {
        try
        {
            string path = Path.Combine(
                ApplicationData.Current.LocalFolder.Path,
                "devices.log");

            osu.Framework.Logging.XboxLogRotation.Append(
                path,
                $"{DateTime.Now:HH:mm:ss.fff} V21 {message}\n");
        }
        catch
        {
        }
    }

    private static string KindName(int kind) => kind switch
    {
        Keyboard => "Keyboard",
        Mouse => "Mouse",
        Gamepad => "Gamepad",
        _ => "Unknown"
    };

    [UnmanagedCallersOnly(
        CallConvs = new[] { typeof(CallConvStdcall) })]
    private static void OnDevice(
        ulong token,
        IntPtr context,
        IntPtr device,
        ulong timestamp,
        int currentStatus,
        int previousStatus)
    {
        try
        {
            int number = Interlocked.Increment(ref eventCount);

            if (number > 128)
                return;

            int kind = context.ToInt32();

            events.Enqueue(
                $"Event={number}, " +
                $"KindFilter={KindName(kind)}, " +
                $"DeviceValid={device != IntPtr.Zero}, " +
                $"Connected={(currentStatus & 1) != 0}, " +
                $"InputEnabled={(currentStatus & 2) != 0}, " +
                $"Status=0x{currentStatus:X8}, " +
                $"Previous=0x{previousStatus:X8}, " +
                $"Timestamp={timestamp}, " +
                ReadDeviceIdentity(device));
        }
        catch
        {
        }
    }

    [UnmanagedCallersOnly(
        CallConvs = new[] { typeof(CallConvStdcall) })]
    private static void OnMonitorDevice(
        ulong token,
        IntPtr context,
        IntPtr device,
        ulong timestamp,
        int currentStatus,
        int previousStatus)
    {
        try
        {
            if (device == IntPtr.Zero)
                return;

            int kind = context.ToInt32();
            var key = (kind, device);

            bool present = (currentStatus & 1) != 0;

            Interlocked.Increment(ref monitorEvents);

            lock (deviceLock)
            {
                if (present)
                {
                    if (connected.Count < 64 ||
                        connected.ContainsKey(key))
                    {
                        string identity =
                            ReadDeviceIdentity(device);

                        if (!connected.ContainsKey(key))
                        {
                            AddRefDevice(device);

                            try
                            {
                                connected[key] = identity;
                            }
                            catch
                            {
                                ReleaseDevice(device);
                                throw;
                            }
                        }
                        else
                        {
                            connected[key] = identity;
                        }

                        Write($"IDENTITY: Kind={KindName(kind)}, " +
                              $"Device=0x{device.ToInt64():X}, " +
                              identity);
                    }
                }
                else
                {
                    if (connected.TryRemove(key, out _))
                        ReleaseDevice(device);
                }
            }

            Write($"MONITOR: Kind={KindName(kind)}, " +
                  $"Connected={present}, " +
                  $"Status=0x{currentStatus:X8}, " +
                  $"Previous=0x{previousStatus:X8}");
        }
        catch
        {
        }
    }

    internal static bool StartMonitoring(IntPtr instance)
    {
        if (instance == IntPtr.Zero)
            return true;

        if (Interlocked.Exchange(ref monitorStarted, 1) != 0)
            return false;

        Write("===== PERSISTENT MONITOR START =====");

        IntPtr* table = *(IntPtr**)instance;

        var register =
            (delegate* unmanaged[Stdcall]<
                IntPtr,
                IntPtr,
                int,
                int,
                int,
                IntPtr,
                delegate* unmanaged[Stdcall]<
                    ulong, IntPtr, IntPtr, ulong,
                    int, int, void>,
                ulong*,
                int>)table[9];

        bool retain = false;

        try
        {
            foreach (int kind in new[] {
                Mouse, Keyboard, Gamepad })
            {
                ulong token = 0;

                retain = true;

                int hr = register(
                    instance,
                    IntPtr.Zero,
                    kind,
                    AnyStatus,
                    BlockingEnumeration,
                    new IntPtr(kind),
                    &OnMonitorDevice,
                    &token);

                Write($"MONITOR REGISTER: " +
                      $"Kind={KindName(kind)}, " +
                      $"HRESULT=0x{unchecked((uint)hr):X8}, " +
                      $"Token={token}");

                if (hr >= 0 && token != 0)
                    Interlocked.Increment(
                        ref monitorRegistrations);
            }
        }
        finally
        {
            Volatile.Write(ref monitorReady, 1);
        }

        Write("===== PERSISTENT MONITOR READY =====");

        return !retain;
    }

    private static void FlushEvents()
    {
        while (events.TryDequeue(out var entry))
            Write(entry);
    }

    internal static bool Enumerate(IntPtr instance)
    {
        if (instance == IntPtr.Zero)
            return true;

        Write("===== ENUMERATION START =====");

        IntPtr* table = *(IntPtr**)instance;

        var register =
            (delegate* unmanaged[Stdcall]<
                IntPtr,
                IntPtr,
                int,
                int,
                int,
                IntPtr,
                delegate* unmanaged[Stdcall]<
                    ulong, IntPtr, IntPtr, ulong,
                    int, int, void>,
                ulong*,
                int>)table[9];

        var stop =
            (delegate* unmanaged[Stdcall]<
                IntPtr, ulong, void>)table[12];

        var unregister =
            (delegate* unmanaged[Stdcall]<
                IntPtr, ulong, ulong, byte>)table[13];

        foreach (int kind in new[] { Mouse, Keyboard, Gamepad })
        {
            Interlocked.Exchange(ref eventCount, 0);

            ulong token = 0;

            Write($"Enumerating {KindName(kind)}");

            int hr = register(
                instance,
                IntPtr.Zero,
                kind,
                AnyStatus,
                BlockingEnumeration,
                new IntPtr(kind),
                &OnDevice,
                &token);

            Write($"Register HRESULT=0x{unchecked((uint)hr):X8}");

            if (hr < 0)
            {
                FlushEvents();

                if (token != 0)
                {
                    Write("Unexpected callback token; retain resources");
                    return false;
                }

                continue;
            }

            if (token == 0)
            {
                Write("Missing callback token; retain resources");
                return false;
            }

            stop(instance, token);

            bool removed =
                unregister(instance, token, 1000000UL) != 0;

            FlushEvents();

            Write($"Events={Volatile.Read(ref eventCount)}");
            Write($"CallbackUnregistered={removed}");

            if (!removed)
            {
                Write("Cleanup incomplete; retain resources");
                return false;
            }
        }

        Write("===== ENUMERATION COMPLETE =====");
        return true;
    }
}
