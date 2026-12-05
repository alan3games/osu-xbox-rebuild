using System;
using System.Threading;

namespace Veldrid.D3D11
{
    public static class UwpDiagnostics
    {
        public static Action<string> Log;

        public static long LastPresentTick;
        public static long PresentCount;

        public static Action<Action> RunOnUiThread;

        public static void Dispatch(Action action)
        {
            var dispatcher = RunOnUiThread;

            if (dispatcher == null)
                throw new InvalidOperationException(
                    "UWP dispatcher is not configured.");

            dispatcher(action);
        }

        public static void Write(string message)
        {
            try
            {
                Log?.Invoke(message);
            }
            catch
            {
            }
        }

        public static void MarkPresent()
        {
            Interlocked.Increment(ref PresentCount);
            Interlocked.Exchange(
                ref LastPresentTick,
                Environment.TickCount64);
        }
    }
}
