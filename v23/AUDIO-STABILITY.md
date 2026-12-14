# V23 XAudio2 stability and latency trial

Scope: Xbox audio output only. Based on V22's 48 kHz stereo float mixer and three 480-frame buffers (10 ms per buffer).

- Prime the three existing buffers before starting the source voice to avoid a startup underrun.
- Keep the physical ring size at three. Start with a nominal 30 ms submission budget. After 60 seconds without observed starvation, a render taking at least 8 ms, or a worker gap of at least 15 ms, try a two-buffer (20 ms) queue.
- Restore the three-buffer target immediately if the queue is observed empty or a render/worker timing threshold is exceeded. No repeated trial after fallback; recovery starts conservatively.
- Try AboveNormal managed worker priority, with a safe fallback if unsupported.
- Report observed queue depth, target budget, empty-queue episodes, fallback count, maximum render/submission duration and worker-loop gap every two seconds in the audio log.
- Preserve V22 sample rate, mixer, recovery logic, graphics, input and package identities.

Queue budget is not end-to-end latency. Empty-queue observations are an indicator, not a direct measurement of audible gaps; polling can miss brief starvation. This is an experimental patch and has not been compiled or tested on Xbox. The thresholds are initial engineering choices, not measured device limits. Compare V22 and V23 on the same ordinary beatmap and note whether music disappears while hitsounds continue or both stop.
