using System;
using System.IO;
using Windows.Storage;

namespace UwpOsu;

internal static unsafe class GameInputNative
{
    private static readonly Guid InterfaceId =
        new Guid("11BE2A7E-4254-445A-9C09-FFC40F006918");

    private static readonly string LogPath =
        Path.Combine(
            ApplicationData.Current.LocalFolder.Path,
            "gameinput.log");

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

    internal static void VerifyInterface(IntPtr instance)
    {
        if (instance == IntPtr.Zero)
        {
            Write("Invalid instance");
            return;
        }

        IntPtr verified = IntPtr.Zero;

        try
        {
            Write("===== INTERFACE PROBE =====");
            Write($"Requested IID={InterfaceId}");

            IntPtr* table = *(IntPtr**)instance;

            var query =
                (delegate* unmanaged[Stdcall]
                    <IntPtr, Guid*, IntPtr*, int>)table[0];

            Guid iid = InterfaceId;

            int hr = query(instance, &iid, &verified);

            Write($"QueryInterface HRESULT=0x{unchecked((uint)hr):X8}");
            Write($"InterfaceValid={verified != IntPtr.Zero}");

            if (hr < 0 || verified == IntPtr.Zero)
            {
                Write("Interface verification failed");
                return;
            }

            Write("Reference interface supported");
        }
        catch (Exception ex)
        {
            Write("Probe failed: " + ex);
        }
        finally
        {
            if (verified != IntPtr.Zero)
            {
                IntPtr* table = *(IntPtr**)verified;

                var release =
                    (delegate* unmanaged[Stdcall]
                        <IntPtr, uint>)table[2];

                release(verified);
                Write("Probe reference released");
            }
        }
    }
}
