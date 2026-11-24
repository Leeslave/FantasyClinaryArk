// Serves a Unity WebGL build, opens it in headless Chrome with ?autoplay, records the game canvas (and its
// Web Audio) with MediaRecorder inside the page, and turns the result into an mp4 with chapters.
// usage: node record.mjs <buildDir> <outDir> <name> [query]
import http from 'node:http';
import fs from 'node:fs';
import path from 'node:path';
import os from 'node:os';
import { spawn, spawnSync } from 'node:child_process';

const [buildDir, outDir, name, query = 'autoplay'] = process.argv.slice(2);
let port = 0;
const chrome = 'C:/Program Files/Google/Chrome/Application/chrome.exe';
fs.mkdirSync(outDir, { recursive: true });
const raw = path.join(outDir, name + '.webm');
const logFile = path.join(outDir, name + '.log.txt');
fs.writeFileSync(raw, '');
fs.writeFileSync(logFile, '');
const chapters = [];
let browser;

const types = { '.js': 'application/javascript', '.wasm': 'application/wasm', '.data': 'application/octet-stream',
  '.html': 'text/html; charset=utf-8', '.css': 'text/css', '.png': 'image/png', '.ico': 'image/x-icon', '.json': 'application/json' };

const recorder = fs.readFileSync(new URL('./inject.js', import.meta.url), 'utf8');
const style = '<style>html,body{margin:0;padding:0;background:#000;overflow:hidden}' +
  '#unity-container{position:static!important;transform:none!important}' +
  '#unity-canvas{width:1280px!important;height:720px!important;display:block}' +
  '#unity-footer,#unity-warning,#unity-loading-bar{display:none!important}</style>';

function body(req) {
  return new Promise(resolve => { const parts = []; req.on('data', d => parts.push(d)); req.on('end', () => resolve(Buffer.concat(parts))); });
}

function note(line) {
  fs.appendFileSync(logFile, line + '\n');
  console.log(line);
}

const server = http.createServer(async (req, res) => {
  const url = new URL(req.url, 'http://x');
  if (req.method === 'POST') {
    const data = await body(req);
    if (url.pathname === '/chunk') fs.appendFileSync(raw, data);
    else if (url.pathname === '/log') {
      const { t, msg } = JSON.parse(data.toString('utf8'));
      note(`${t.toFixed(2)}\t${msg}`);
      const m = /\[Autoplay\] start (\S+) (.*)/.exec(msg);
      if (m) chapters.push({ t, title: `${m[1]} ${m[2]}` });
    } else if (url.pathname === '/end') {
      res.end('ok');
      finish();
      return;
    }
    res.end('ok');
    return;
  }

  let file = url.pathname === '/' ? '/index.html' : decodeURIComponent(url.pathname);
  if (file === '/__rec.js') {
    res.writeHead(200, { 'Content-Type': 'application/javascript' });
    res.end(recorder);
    return;
  }
  const full = path.join(buildDir, file);
  if (!fs.existsSync(full)) { res.writeHead(404); res.end(); return; }
  let ext = path.extname(full), headers = {};
  if (ext === '.br' || ext === '.gz') {
    headers['Content-Encoding'] = ext === '.br' ? 'br' : 'gzip';
    ext = path.extname(full.slice(0, -ext.length));
  }
  headers['Content-Type'] = types[ext] || 'application/octet-stream';
  let content = fs.readFileSync(full);
  if (file === '/index.html')
    content = Buffer.from(content.toString('utf8').replace('<head>', '<head><script src="/__rec.js"></script>' + style));
  res.writeHead(200, headers);
  res.end(content);
});

let finished = false;
function finish() {
  if (finished) return;
  finished = true;
  setTimeout(() => {
    try { browser?.kill(); } catch { }
    server.close();
    const mp4 = path.join(outDir, name + '.mp4');
    const meta = path.join(outDir, name + '.chapters.txt');
    const total = chapters.length ? chapters[chapters.length - 1].t + 120 : 0;
    let ff = ';FFMETADATA1\n';
    chapters.forEach((c, i) => {
      const end = i + 1 < chapters.length ? chapters[i + 1].t : total;
      ff += `[CHAPTER]\nTIMEBASE=1/1000\nSTART=${Math.round(c.t * 1000)}\nEND=${Math.round(end * 1000)}\ntitle=${c.title}\n`;
    });
    fs.writeFileSync(meta, ff);
    const list = chapters.map(c => {
      const s = Math.max(0, Math.floor(c.t)), h = Math.floor(s / 3600), m = Math.floor(s / 60) % 60, sec = s % 60;
      return `${h}:${String(m).padStart(2, '0')}:${String(sec).padStart(2, '0')} ${c.title}`;
    }).join('\n');
    fs.writeFileSync(path.join(outDir, name + '.timestamps.txt'), list + '\n');
    note('[rec] encoding mp4');
    const r = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-fflags', '+genpts', '-i', raw, '-i', meta, '-map_metadata', '1',
      '-map', '0:v', '-map', '0:a?', '-r', '30', '-c:v', 'libx264', '-preset', 'medium', '-crf', '22', '-pix_fmt', 'yuv420p',
      '-af', 'volume=12dB,alimiter=limit=0.9', '-c:a', 'aac', '-b:a', '160k', '-movflags', '+faststart', mp4], { stdio: 'inherit' });
    note(`[rec] ffmpeg exit ${r.status}`);
    process.exit(r.status ?? 1);
  }, 1500);
}

server.listen(0, "127.0.0.1", () => {
  port = server.address().port;
  const profile = fs.mkdtempSync(path.join(os.tmpdir(), 'reclab-'));
  const args = ['--headless=new', `--user-data-dir=${profile}`, '--no-first-run', '--no-default-browser-check',
    '--window-size=1280,720', '--hide-scrollbars', '--autoplay-policy=no-user-gesture-required',
    '--ignore-gpu-blocklist', '--enable-gpu-rasterization', '--disable-background-timer-throttling',
    '--disable-renderer-backgrounding', '--disable-backgrounding-occluded-windows',
    ...(process.env.REC_FLAGS ? process.env.REC_FLAGS.split(' ') : []),
    `http://127.0.0.1:${port}/?${query}`];
  note(`[rec] chrome ${args.join(' ')}`);
  browser = spawn(chrome, args, { stdio: 'ignore' });
  browser.on('exit', code => { note(`[rec] chrome exited ${code}`); if (!finished) finish(); });
});

const limit = Number(process.env.REC_LIMIT_MIN || 120) * 60000;
setTimeout(() => { note('[rec] time limit reached'); finish(); }, limit);
