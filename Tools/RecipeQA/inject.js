// Injected before the Unity loader: taps Web Audio, starts recording the canvas at "[Autoplay] begin" and stops
// shortly after "[Autoplay] done", sending chunks and log lines back to the local recorder server.
(() => {
  const originalLog = console.log;
  let recorder = null, start = 0, chain = Promise.resolve(), stopped = false;
  const contexts = [];

  // Tap every audio context the moment it is made (Unity makes its own at start-up, before any sound plays).
  for (const key of ['AudioContext', 'webkitAudioContext']) {
    const Base = window[key];
    if (!Base) continue;
    window[key] = class extends Base {
      constructor(...args) {
        super(...args);
        this.__recordTap = this.createMediaStreamDestination();
        contexts.push(this);
      }
    };
  }

  const connect = AudioNode.prototype.connect;
  AudioNode.prototype.connect = function (target, ...rest) {
    const result = connect.call(this, target, ...rest);
    try {
      if (target instanceof AudioDestinationNode) {
        const ctx = target.context;
        if (!ctx.__recordTap) {
          ctx.__recordTap = ctx.createMediaStreamDestination();
          contexts.push(ctx);
        }
        connect.call(this, ctx.__recordTap);
      }
    } catch (e) { }
    return result;
  };

  const post = (where, data) => (chain = chain.then(() => fetch(where, { method: 'POST', body: data }).catch(() => { })));
  const log = msg => post('/log', JSON.stringify({ t: start ? (performance.now() - start) / 1000 : 0, msg }));

  function begin() {
    const canvas = document.querySelector('#unity-canvas');
    const stream = canvas.captureStream(30);
    for (const ctx of contexts) {
      try { ctx.resume(); } catch (e) { }
      ctx.__recordTap.stream.getAudioTracks().forEach(t => stream.addTrack(t));
      break;
    }
    const audio = stream.getAudioTracks().length > 0;
    const types = audio ? ['video/webm;codecs=vp9,opus', 'video/webm;codecs=vp8,opus', 'video/webm']
                        : ['video/webm;codecs=vp9', 'video/webm;codecs=vp8', 'video/webm'];
    const mimeType = types.find(t => MediaRecorder.isTypeSupported(t));
    recorder = new MediaRecorder(stream, { mimeType, videoBitsPerSecond: 8000000, audioBitsPerSecond: 128000 });
    recorder.ondataavailable = e => { if (e.data && e.data.size) post('/chunk', e.data); };
    recorder.onstop = () => post('/end', '');
    recorder.start(2000);
    start = performance.now();
    log(`[rec] recording ${mimeType} canvas ${canvas.width}x${canvas.height} audio ${audio}`);
    let frames = 0;
    const tick = () => { frames++; requestAnimationFrame(tick); };
    requestAnimationFrame(tick);
    setInterval(() => { log(`[rec] fps ${(frames / 10).toFixed(1)}`); frames = 0; }, 10000);
  }

  console.log = function (...args) {
    originalLog.apply(console, args);
    const msg = args.map(String).join(' ');
    if (!msg.includes('[Autoplay]'))
      return;
    if (msg.includes('[Autoplay] begin') && !recorder)
      begin();
    log(msg.split('\n')[0]);
    if (msg.includes('[Autoplay] done') && !stopped) {
      stopped = true;
      setTimeout(() => recorder && recorder.stop(), 2000);
    }
  };
  window.addEventListener('error', e => log(`[rec] page error ${e.message}`));
})();
