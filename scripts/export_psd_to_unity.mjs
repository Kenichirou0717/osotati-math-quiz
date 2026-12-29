// textures/*.psd から 3人×5表情の透過PNGを自動合成して書き出すスクリプト（外部ネイティブ依存なし）
import fs from 'node:fs';
import path from 'node:path';
import zlib from 'node:zlib';
import { initializeCanvas, readPsd } from 'ag-psd';

// Node環境で useImageData: true を動かすための最小 ImageData ファクトリ
initializeCanvas(
  () => { throw new Error('canvas unused'); },
  (width, height) => ({ width, height, data: new Uint8ClampedArray(width * height * 4) })
);

const CHARACTERS = [
  { id: 'youmu', file: 'konpaku-youmu.psd' },
  { id: 'reimu', file: 'hakurei-reimu.psd' },
  { id: 'marisa', file: 'kirisame-marisa.psd' },
];

const PRESETS = {
  normal: { eye: '*普通目', mouth: '*普通口', brow: '*普通眉', extras: [] },
  happy: { eye: '*にこっ', mouth: '*にこ', brow: '*普通眉', extras: [] },
  surprised: { eye: '*ビックリ', mouth: '*口大', brow: '*つり眉', extras: [] },
  troubled: { eye: '*たれ目', mouth: '*ふぇ', brow: '*さがり眉', extras: ['汗1'] },
  serious: { eye: '*つり目', mouth: '*真一文字', brow: '*つり眉2', extras: [] },
};

// CRC32 テーブル（PNGチャンク用）
const crcTable = new Uint32Array(256);
for (let n = 0; n < 256; n++) {
  let c = n;
  for (let k = 0; k < 8; k++) c = (c & 1) ? (0xedb88320 ^ (c >>> 1)) : (c >>> 1);
  crcTable[n] = c >>> 0;
}
function crc32(buf) {
  let c = 0xffffffff;
  for (let i = 0; i < buf.length; i++) c = crcTable[(c ^ buf[i]) & 0xff] ^ (c >>> 8);
  return (c ^ 0xffffffff) >>> 0;
}
function pngChunk(type, data) {
  const typeBuf = Buffer.from(type, 'ascii');
  const lenBuf = Buffer.alloc(4);
  lenBuf.writeUInt32BE(data.length, 0);
  const crcBuf = Buffer.alloc(4);
  crcBuf.writeUInt32BE(crc32(Buffer.concat([typeBuf, data])), 0);
  return Buffer.concat([lenBuf, typeBuf, data, crcBuf]);
}
function encodePng(width, height, rgba) {
  const sig = Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]);
  const ihdr = Buffer.alloc(13);
  ihdr.writeUInt32BE(width, 0);
  ihdr.writeUInt32BE(height, 4);
  ihdr[8] = 8; // bit depth
  ihdr[9] = 6; // RGBA
  ihdr[10] = 0;
  ihdr[11] = 0;
  ihdr[12] = 0;

  const stride = width * 4;
  const raw = Buffer.alloc((stride + 1) * height);
  for (let y = 0; y < height; y++) {
    raw[y * (stride + 1)] = 0; // filter None
    rgba.copy(raw, y * (stride + 1) + 1, y * stride, (y + 1) * stride);
  }
  const idat = zlib.deflateSync(raw, { level: 6 });
  return Buffer.concat([
    sig,
    pngChunk('IHDR', ihdr),
    pngChunk('IDAT', idat),
    pngChunk('IEND', Buffer.alloc(0)),
  ]);
}

function compositeLayer(dst, dstW, dstH, layer) {
  const img = layer.imageData;
  if (!img || !img.data) return;
  const src = img.data;
  const srcW = img.width;
  const srcH = img.height;
  const left = layer.left ?? 0;
  const top = layer.top ?? 0;
  const layerOpacity = layer.opacity ?? 1;
  const isMultiply = layer.blendMode === 'multiply';

  for (let sy = 0; sy < srcH; sy++) {
    const dy = top + sy;
    if (dy < 0 || dy >= dstH) continue;
    for (let sx = 0; sx < srcW; sx++) {
      const dx = left + sx;
      if (dx < 0 || dx >= dstW) continue;
      const si = (sy * srcW + sx) * 4;
      const sa = (src[si + 3] / 255) * layerOpacity;
      if (sa <= 0) continue;

      const di = (dy * dstW + dx) * 4;
      const da = dst[di + 3] / 255;

      let sr = src[si] / 255;
      let sg = src[si + 1] / 255;
      let sb = src[si + 2] / 255;

      const dr = dst[di] / 255;
      const dg = dst[di + 1] / 255;
      const db = dst[di + 2] / 255;

      if (isMultiply && da > 0) {
        sr = sr * dr;
        sg = sg * dg;
        sb = sb * db;
      }

      const outA = sa + da * (1 - sa);
      if (outA <= 0) continue;

      dst[di] = Math.round(((sr * sa + dr * da * (1 - sa)) / outA) * 255);
      dst[di + 1] = Math.round(((sg * sa + dg * da * (1 - sa)) / outA) * 255);
      dst[di + 2] = Math.round(((sb * sa + db * da * (1 - sa)) / outA) * 255);
      dst[di + 3] = Math.round(outA * 255);
    }
  }
}

function walkAndDraw(dst, w, h, layers, preset, parentGroup = '') {
  if (!layers) return;
  for (const layer of layers) {
    const name = (layer.name ?? '').trim();
    if (layer.children && layer.children.length > 0) {
      if (layer.hidden) continue;
      walkAndDraw(dst, w, h, layer.children, preset, name);
      continue;
    }
    let visible = !layer.hidden;
    if (parentGroup === '目') visible = name === preset.eye;
    else if (parentGroup === 'くち') visible = name === preset.mouth;
    else if (parentGroup === '眉') visible = name === preset.brow;
    else if (parentGroup === 'その他') visible = !layer.hidden || preset.extras.includes(name);

    if (visible) compositeLayer(dst, w, h, layer);
  }
}

const outDir = path.resolve('unity_osotati', 'Assets', 'Resources', 'Characters');
fs.mkdirSync(outDir, { recursive: true });

for (const ch of CHARACTERS) {
  const buf = fs.readFileSync(path.resolve('textures', ch.file));
  const psd = readPsd(buf, { useImageData: true, skipCompositeImageData: true, skipThumbnail: true });
  for (const [expName, preset] of Object.entries(PRESETS)) {
    const rgba = Buffer.alloc(psd.width * psd.height * 4);
    walkAndDraw(rgba, psd.width, psd.height, psd.children, preset);
    const png = encodePng(psd.width, psd.height, rgba);
    const outPath = path.join(outDir, `${ch.id}_${expName}.png`);
    fs.writeFileSync(outPath, png);
    console.log(`Exported: ${ch.id}_${expName}.png (${Math.round(png.length / 1024)} KB)`);
  }
}
