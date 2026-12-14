// Xbox UWP audio backend.
// Retains the existing software mixer interface.

#if XBOX
using System;
using System.Diagnostics;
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
        private const int low_latency_buffer_count = 2;
        private const int stable_trial_delay_ms = 60000;
        private const int max_safe_render_us = 8000;
        private const int max_safe_worker_gap_us = 15000;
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
        private static int queueDepth;
        private static int targetQueueDepth = buffer_count;
        private static long emptyQueueEpisodes;
        private static long queueFallbacks;
        private static int maxRenderMicroseconds;
        private static int maxWorkerGapMicroseconds;

        public static int QueueDepth => Volatile.Read(ref queueDepth);
        public static int TargetQueueDepth => Volatile.Read(ref targetQueueDepth);
        public static int QueueBudgetMilliseconds => TargetQueueDepth * frames_per_buffer * 1000 / OUTPUT_RATE;
        public static long EmptyQueueEpisodes => Interlocked.Read(ref emptyQueueEpisodes);
        public static long QueueFallbacks => Interlocked.Read(ref queueFallbacks);
        public static int TakeMaxRenderMicroseconds() => Interlocked.Exchange(ref maxRenderMicroseconds, 0);
        public static int TakeMaxWorkerGapMicroseconds() => Interlocked.Exchange(ref maxWorkerGapMicroseconds, 0);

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
                    {
                        Interlocked.Exchange(ref framesRendered, 0);
                        Interlocked.Exchange(ref emptyQueueEpisodes, 0);
                        Interlocked.Exchange(ref queueFallbacks, 0);
                    }

                    Interlocked.Exchange(ref peakBits, 0);
                    Interlocked.Exchange(ref maxRenderMicroseconds, 0);
                    Interlocked.Exchange(ref maxWorkerGapMicroseconds, 0);
                    Volatile.Write(ref queueDepth, 0);
                    Volatile.Write(ref targetQueueDepth, buffer_count);

                    // The worker primes all three buffers before starting playback.
                    running = true;
                    initialised = true;

                    worker = new Thread(() => audioLoop(recovering))
                    {
                        IsBackground = true,
                        Name = "Xbox XAudio2 output"
                    };

                    worker.Start();

                    Logger.Log(
                        "V23: XAudio2 configured, 48000 Hz, stereo, Float32; priming 3 x 10 ms buffers");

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

        private static void updateMaximum(ref int maximum, int value)
        {
            int previous = Volatile.Read(ref maximum);

            while (value > previous)
            {
                int observed = Interlocked.CompareExchange(ref maximum, value, previous);
                if (observed == previous)
                    return;

                previous = observed;
            }
        }

        private static int elapsedMicroseconds(long start, long end) =>
            (int)Math.Min(int.MaxValue, (end - start) * (1000000.0 / Stopwatch.Frequency));

        private static void audioLoop(bool recovering)
        {
            int next = 0;
            int primed = 0;
            bool started = false;
            bool emptyObserved = false;
            bool trialPending = !recovering;
            long trialAt = 0;
            long lastLoop = Stopwatch.GetTimestamp();

            void restoreSafeQueue()
            {
                // Do not repeatedly retry low latency after a scheduling or queue problem.
                trialPending = false;

                if (Volatile.Read(ref targetQueueDepth) != buffer_count)
                {
                    Volatile.Write(ref targetQueueDepth, buffer_count);
                    Interlocked.Increment(ref queueFallbacks);
                }
            }

            void observeQueue(int queued)
            {
                Volatile.Write(ref queueDepth, queued);

                if (!started)
                    return;

                if (queued == 0)
                {
                    if (!emptyObserved)
                        Interlocked.Increment(ref emptyQueueEpisodes);

                    emptyObserved = true;
                    restoreSafeQueue();
                }
                else
                    emptyObserved = false;
            }

            try
            {
                // Best effort only. Do not fail audio initialization on platforms
                // that disallow changing managed thread priority.
                try
                {
                    Thread.CurrentThread.Priority = ThreadPriority.AboveNormal;
                }
                catch (Exception e)
                {
                    Logger.Log($"V23: XAudio2 worker priority unavailable: {e.GetType().Name}");
                }

                while (running)
                {
                    long loopNow = Stopwatch.GetTimestamp();

                    if (started)
                    {
                        int gap = elapsedMicroseconds(lastLoop, loopNow);
                        updateMaximum(ref maxWorkerGapMicroseconds, gap);

                        if (gap >= max_safe_worker_gap_us)
                            restoreSafeQueue();
                    }

                    lastLoop = loopNow;

                    int queued = (int)source.StateNoSamplesPlayed.BuffersQueued;
                    observeQueue(queued);

                    if (started && trialPending && Environment.TickCount64 >= trialAt)
                    {
                        // Only try two buffers after a full minute without observed
                        // starvation or long render/scheduling delays.
                        trialPending = false;
                        Volatile.Write(ref targetQueueDepth, low_latency_buffer_count);
                    }

                    if (queued >= Volatile.Read(ref targetQueueDepth))
                    {
                        Thread.Sleep(1);
                        continue;
                    }

                    long renderStart = Stopwatch.GetTimestamp();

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

                    // Recheck before submission: starvation can occur while mixing.
                    if (started)
                        observeQueue((int)source.StateNoSamplesPlayed.BuffersQueued);

                    source.SubmitSourceBuffer(buffer);

                    Interlocked.Add(
                        ref framesRendered, frames_per_buffer);

                    next = (next + 1) % buffer_count;

                    if (!started)
                    {
                        if (++primed == buffer_count)
                        {
                            source.Start();
                            started = true;
                            trialAt = Environment.TickCount64 + stable_trial_delay_ms;
                            lastLoop = Stopwatch.GetTimestamp();
                        }
                    }
                    else
                    {
                        int renderTime = elapsedMicroseconds(renderStart, Stopwatch.GetTimestamp());
                        updateMaximum(ref maxRenderMicroseconds, renderTime);

                        if (renderTime >= max_safe_render_us)
                            restoreSafeQueue();
                    }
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
            Volatile.Write(ref queueDepth, 0);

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
