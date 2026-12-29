import { Layer, Psd, readPsd } from 'ag-psd';
import { CharacterId, Expression } from '../types/game';

const BASE = import.meta.env.BASE_URL;

const PSD_URL_MAP: Record<CharacterId, string> = {
  youmu: `${BASE}textures/konpaku-youmu.psd`,
  reimu: `${BASE}textures/hakurei-reimu.psd`,
  marisa: `${BASE}textures/kirisame-marisa.psd`,
};

interface ExpressionPreset {
  eye: string;
  mouth: string;
  brow: string;
  extras: string[];
}

const EXPRESSION_PRESETS: Record<Expression, ExpressionPreset> = {
  normal: {
    eye: '*普通目',
    mouth: '*普通口',
    brow: '*普通眉',
    extras: [],
  },
  happy: {
    eye: '*にこっ',
    mouth: '*にこ',
    brow: '*普通眉',
    extras: [],
  },
  surprised: {
    eye: '*ビックリ',
    mouth: '*口大',
    brow: '*つり眉',
    extras: [],
  },
  troubled: {
    eye: '*たれ目',
    mouth: '*ふぇ',
    brow: '*さがり眉',
    extras: ['汗1'],
  },
  serious: {
    eye: '*つり目',
    mouth: '*真一文字',
    brow: '*つり眉2',
    extras: [],
  },
};

const psdCache = new Map<CharacterId, Promise<Psd>>();
const renderedCache = new Map<string, string>();

function loadPsd(character: CharacterId): Promise<Psd> {
  const existing = psdCache.get(character);
  if (existing) return existing;

  const promise = fetch(PSD_URL_MAP[character])
    .then((res) => {
      if (!res.ok) throw new Error(`Failed to fetch PSD: ${PSD_URL_MAP[character]}`);
      return res.arrayBuffer();
    })
    .then((buf) =>
      readPsd(buf, {
        skipCompositeImageData: true,
        skipThumbnail: true,
      })
    );

  psdCache.set(character, promise);
  return promise;
}

function mapBlendMode(mode?: string): GlobalCompositeOperation {
  switch (mode) {
    case 'multiply':
      return 'multiply';
    case 'screen':
      return 'screen';
    case 'overlay':
      return 'overlay';
    case 'darken':
      return 'darken';
    case 'lighten':
      return 'lighten';
    default:
      return 'source-over';
  }
}

function drawLayers(
  ctx: CanvasRenderingContext2D,
  layers: Layer[] | undefined,
  preset: ExpressionPreset,
  parentGroupName = ''
) {
  if (!layers) return;

  for (const layer of layers) {
    const name = (layer.name ?? '').trim();

    // グループ（フォルダ）の処理
    if (layer.children && layer.children.length > 0) {
      // 後ろ姿グループなどは非表示のままスキップ
      if (layer.hidden) continue;
      drawLayers(ctx, layer.children, preset, name);
      continue;
    }

    // グループごとに表示するレイヤーを表情プリセットで決定
    let visible = !layer.hidden;
    if (parentGroupName === '目') {
      visible = name === preset.eye;
    } else if (parentGroupName === 'くち') {
      visible = name === preset.mouth;
    } else if (parentGroupName === '眉') {
      visible = name === preset.brow;
    } else if (parentGroupName === 'その他') {
      // 魔理沙の「帽子(前)」など元々表示されているパーツは維持しつつ、表情用エフェクト（汗1など）を追加表示
      visible = !layer.hidden || preset.extras.includes(name);
    }

    if (!visible || !layer.canvas) continue;

    ctx.save();
    ctx.globalAlpha = layer.opacity ?? 1;
    ctx.globalCompositeOperation = mapBlendMode(layer.blendMode);
    ctx.drawImage(layer.canvas, layer.left ?? 0, layer.top ?? 0);
    ctx.restore();
  }
}

/**
 * PSDから指定キャラクター・表情の立ち絵を合成し、キャッシュ済みDataURLを返す
 */
export async function renderCharacterExpression(
  character: CharacterId,
  expression: Expression
): Promise<string> {
  const key = `${character}:${expression}`;
  const cached = renderedCache.get(key);
  if (cached) return cached;

  const psd = await loadPsd(character);
  const preset = EXPRESSION_PRESETS[expression];

  // 表示用に適度なサイズ（最大600px）へ縮小してメモリ節約＆高速化
  const scale = Math.min(1, 600 / Math.max(psd.width, psd.height));
  const canvas = document.createElement('canvas');
  canvas.width = Math.round(psd.width * scale);
  canvas.height = Math.round(psd.height * scale);

  const ctx = canvas.getContext('2d');
  if (!ctx) throw new Error('Canvas 2D context unavailable');

  ctx.scale(scale, scale);
  drawLayers(ctx, psd.children, preset);

  const dataUrl = canvas.toDataURL('image/png');
  renderedCache.set(key, dataUrl);
  return dataUrl;
}
