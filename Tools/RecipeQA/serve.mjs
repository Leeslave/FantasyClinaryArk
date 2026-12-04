// Serve a local RecipeLab build for visual input checks.
// Usage from the repository root: node Tools/RecipeQA/serve.mjs [buildDir] [port]
import http from 'node:http';
import { createReadStream, existsSync, statSync } from 'node:fs';
import path from 'node:path';

const root = path.resolve(process.argv[2] ?? 'Builds/RecipeLabWeb');
const port = Number(process.argv[3] ?? 8765);
const types = {
  '.js': 'application/javascript', '.wasm': 'application/wasm',
  '.data': 'application/octet-stream', '.html': 'text/html; charset=utf-8',
  '.css': 'text/css', '.png': 'image/png', '.ico': 'image/x-icon',
};

const server = http.createServer((req, res) => {
  let route;
  try { route = decodeURIComponent(new URL(req.url, 'http://localhost').pathname); }
  catch { res.writeHead(400); res.end(); return; }
  const file = path.resolve(root, '.' + (route === '/' ? '/index.html' : route));
  if (!file.startsWith(root + path.sep) || !existsSync(file) || !statSync(file).isFile()) {
    res.writeHead(404); res.end(); return;
  }
  const headers = {};
  let ext = path.extname(file);
  if (ext === '.br') {
    headers['Content-Encoding'] = 'br';
    ext = path.extname(file.slice(0, -3));
  }
  headers['Content-Type'] = types[ext] ?? 'application/octet-stream';
  res.writeHead(200, headers);
  createReadStream(file).pipe(res);
});
server.listen(port, '127.0.0.1', () => {
  console.log(`Recipe QA browser server: http://127.0.0.1:${server.address().port}/`);
});
