import fs from 'node:fs';
import path from 'node:path';
import { defineConfig, Plugin } from 'vite';
import react from '@vitejs/plugin-react';
import tailwindcss from '@tailwindcss/vite';

/**
 * ワークスペース直下の textures/ フォルダ（PSDファイル等）を
 * 開発サーバーでは /osotati/textures/* および /textures/* として配信し、
 * ビルド時は hosting_public/osotati/textures/ にコピーするプラグイン
 */
function serveTexturesPlugin(): Plugin {
  const texturesDir = path.resolve(__dirname, 'textures');
  const outTexturesDir = path.resolve(__dirname, 'hosting_public', 'osotati', 'textures');

  return {
    name: 'serve-textures-dir',
    configureServer(server) {
      const handler = (req: { url?: string }, res: { setHeader: (k: string, v: string) => void } & NodeJS.WritableStream, next: () => void) => {
        const reqPath = (req.url ?? '').split('?')[0].replace(/^\/+/, '');
        if (!reqPath) return next();
        const filePath = path.join(texturesDir, decodeURIComponent(reqPath));
        if (filePath.startsWith(texturesDir) && fs.existsSync(filePath) && fs.statSync(filePath).isFile()) {
          if (filePath.endsWith('.psd')) {
            res.setHeader('Content-Type', 'application/octet-stream');
          }
          fs.createReadStream(filePath).pipe(res);
          return;
        }
        next();
      };
      server.middlewares.use('/osotati/textures', handler);
      server.middlewares.use('/textures', handler);
    },
    closeBundle() {
      if (!fs.existsSync(texturesDir)) return;
      fs.mkdirSync(outTexturesDir, { recursive: true });
      for (const file of fs.readdirSync(texturesDir)) {
        const src = path.join(texturesDir, file);
        if (fs.statSync(src).isFile()) {
          fs.copyFileSync(src, path.join(outTexturesDir, file));
        }
      }
    },
  };
}

export default defineConfig({
  base: '/osotati/',
  build: {
    outDir: 'hosting_public/osotati',
    emptyOutDir: true,
  },
  plugins: [react(), tailwindcss(), serveTexturesPlugin()],
});
