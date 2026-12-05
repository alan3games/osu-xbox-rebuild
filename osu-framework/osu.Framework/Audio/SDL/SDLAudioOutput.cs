// Xbox UWP audio backend.
// Retains the existing software mixer interface.

#if XBOX
using System;
using System.Runtime.InteropServices;
using System.Threading;
using osu.Framework.Logging;
using Vortice.XAudio2;
using Vortice.Multimedia;

namespace osu.Framework.Audio.SDL
{
    internal static unsafe class SDLAudioOutput
    {
        public const int OUTPUT_RATE = 48000;
        public const int CHANNELS = 2;

        private const int frames_per_buffer = 480;
        private const int buffer_count = 3;
        private const int buffer_bytes =
            frames_per_buffer * CHANNELS * sizeof(float);

        private static readonly object gate = new object();

        private static volatile SDLAudioMixer[] mixers =
            Array.Empty<SDLAudioMixer>();

        private static IXAudio2 engine;
        private static IXAudio2MasteringVoice mastering;
        private static IXAudio2SourceVoice source;

        private static readonly IntPtr[] buffers =
            new IntPtr[buffer_count];

        private static Thread worker;
        private static volatile bool running;
        private static volatile bool initialised;

        private static long framesRendered;
        private static int peakBits;

        public static bool IsInitialised => initialised;

        public static int DeviceBufferFrames =>
            frames_per_buffer;

        public static long FramesRendered =>
            Interlocked.Read(ref framesRendered);

        public static float TakePeak() =>
            BitConverter.Int32BitsToSingle(
                Interlocked.Exchange(ref peakBits, 0));

        [DllImport("xaudio2_9.dll",
            ExactSpelling = true)]
        private static extern int XAudio2Create(
            out IntPtr engine,
            uint flags,
            uint processor);



        public static bool Init(bool recovering = false)
        {
            lock (gate)
            {
                if (initialised)
                    return true;

                if (engine != null || worker != null)
                    cleanup();

                try
                {
                    int hr = XAudio2Create(
                        out IntPtr native,
                        0,
                        0xFFFFFFFF);

                    if (hr < 0 || native == IntPtr.Zero)
                        throw new InvalidOperationException(
                            $"XAudio2Create: 0x{hr:X8}");

                    engine = new IXAudio2(native);

                    mastering = engine.CreateMasteringVoice(
                        CHANNELS, OUTPUT_RATE);

                    var format = WaveFormat.CreateIeeeFloatWaveFormat(OUTPUT_RATE, CHANNELS);

                    source = engine.CreateSourceVoice(
                        format,
                        VoiceFlags.None,
                        1.0f,
                        false
                    );

                    for (int i = 0; i < buffer_count; i++)
                    {
                        buffers[i] =
                            Marshal.AllocHGlobal(buffer_bytes);
                    }

                    if (!recovering)
                        Interlocked.Exchange(ref framesRendered, 0);
                    Interlocked.Exchange(ref peakBits, 0);

                    source.Start();

                    running = true;
                    initialised = true;

                    worker = new Thread(audioLoop)
                    {
                        IsBackground = true,
                        Name = "Xbox XAudio2 output"
                    };

                    worker.Start();

                    Logger.Log(
                        "V11: XAudio2 initialized, 48000 Hz, stereo, Float32");

                    return true;
                }
                catch (Exception e)
                {
                    Logger.Log(
                        $"V11: XAudio2 initialization failed: {e}",
                        LoggingTarget.Runtime,
                        LogLevel.Error);

                    cleanup();
                    return false;
                }
            }
        }

        private static void audioLoop()
        {
            int next = 0;

            try
            {
                while (running)
                {
                    if (source.StateNoSamplesPlayed.BuffersQueued
                        >= buffer_count)
                    {
                        Thread.Sleep(1);
                        continue;
                    }

                    var samples = new Span<float>(
                        buffers[next].ToPointer(),
                        frames_per_buffer * CHANNELS);

                    samples.Clear();

                    var current = mixers;

                    foreach (var mixer in current)
                        mixer.Render(samples, frames_per_buffer);

                    float peak = 0;

                    for (int i = 0; i < samples.Length; i++)
                    {
                        float value = samples[i];

                        if (!float.IsFinite(value))
                            value = 0;

                        value = Math.Clamp(value, -1f, 1f);

                        samples[i] = value;
                        peak = Math.Max(peak, Math.Abs(value));
                    }

                    int oldPeak;
                    int newPeak = BitConverter.SingleToInt32Bits(peak);

                    do
                    {
                        oldPeak = Volatile.Read(ref peakBits);

                        if (newPeak <= oldPeak)
                            break;
                    }
                    while (Interlocked.CompareExchange(
                        ref peakBits, newPeak, oldPeak) != oldPeak);

                    using var buffer = new AudioBuffer(
                        buffers[next],
                        buffer_bytes,
                        BufferFlags.None);

                    source.SubmitSourceBuffer(buffer);

                    Interlocked.Add(
                        ref framesRendered, frames_per_buffer);

                    next = (next + 1) % buffer_count;
                }
            }
            catch (Exception e)
            {
                running = false;
                initialised = false;

                Logger.Log(
                    $"V16: XAudio2 worker failed: {e}",
                    LoggingTarget.Runtime,
                    LogLevel.Error);
            }
        }

        public static void Shutdown()
        {
            lock (gate)
                cleanup();
        }

        private static void cleanup()
        {
            running = false;
            initialised = false;

            if (worker != null && worker.IsAlive)
                worker.Join();
            worker = null;

            if (source != null)
            {
                source.Stop();
                source.DestroyVoice();
                source = null;
            }

            if (mastering != null)
            {
                mastering.DestroyVoice();
                mastering = null;
            }

            engine?.Dispose();
            engine = null;

            for (int i = 0; i < buffers.Length; i++)
            {
                if (buffers[i] == IntPtr.Zero)
                    continue;

                Marshal.FreeHGlobal(buffers[i]);
                buffers[i] = IntPtr.Zero;
            }
        }

        public static void Register(SDLAudioMixer mixer)
        {
            lock (gate)
            {
                var next = new SDLAudioMixer[mixers.Length + 1];

                Array.Copy(mixers, next, mixers.Length);

                next[^1] = mixer;
                mixers = next;
            }
        }

        public static void Unregister(SDLAudioMixer mixer)
        {
            lock (gate)
                mixers = Array.FindAll(mixers, m => m != mixer);
        }
    }
}
#endif
