#if XBOX
using System;
using System.IO;
using System.Text;

namespace osu.Framework.Logging
{
    public static class XboxLogRotation
    {
        public const long MaxBytes = 10L * 1024 * 1024;

        private static readonly object sync = new object();
        private static readonly Encoding encoding =
            new UTF8Encoding(false);

        public static void Append(string path, string message)
        {
            lock (sync)
            {
                try
                {
                    if (message.Length > 262144)
                        message = message.Substring(0, 262144)
                            + "\n[Entry truncated]\n";

                    int bytes = encoding.GetByteCount(message);

                    if (File.Exists(path) &&
                        new FileInfo(path).Length + bytes > MaxBytes)
                    {
                        Rotate(path);
                    }

                    File.AppendAllText(path, message, encoding);
                }
                catch
                {
                    // Diagnostics must never crash the game.
                }
            }
        }

        private static void Rotate(string path)
        {
            string first = path + ".1";
            string second = path + ".2";

            if (File.Exists(second))
                File.Delete(second);

            if (File.Exists(first))
                File.Move(first, second);

            if (File.Exists(path))
                File.Move(path, first);
        }
    }
}
#endif
