import React, { useEffect, useRef, useState } from 'react';
import { Eraser, PenTool, Trash2, X } from 'lucide-react';

interface ScratchpadModalProps {
  open: boolean;
  onClose: () => void;
  promptSummary?: string;
}

const COLORS = [
  { label: '白', value: '#f8fafc' },
  { label: '黄', value: '#fde047' },
  { label: '水色', value: '#38bdf8' },
  { label: '赤', value: '#fb7185' },
];

export const ScratchpadModal: React.FC<ScratchpadModalProps> = ({
  open,
  onClose,
  promptSummary,
}) => {
  const canvasRef = useRef<HTMLCanvasElement | null>(null);
  const drawingRef = useRef(false);
  const [color, setColor] = useState('#f8fafc');
  const [isEraser, setIsEraser] = useState(false);

  useEffect(() => {
    if (!open) return;
    const canvas = canvasRef.current;
    if (!canvas) return;
    const rect = canvas.getBoundingClientRect();
    if (canvas.width !== Math.floor(rect.width) || canvas.height !== Math.floor(rect.height)) {
      canvas.width = Math.max(320, Math.floor(rect.width));
      canvas.height = Math.max(260, Math.floor(rect.height));
    }
  }, [open]);

  if (!open) return null;

  const getPos = (e: React.PointerEvent<HTMLCanvasElement>) => {
    const canvas = canvasRef.current!;
    const rect = canvas.getBoundingClientRect();
    return {
      x: ((e.clientX - rect.left) * canvas.width) / rect.width,
      y: ((e.clientY - rect.top) * canvas.height) / rect.height,
    };
  };

  const handlePointerDown = (e: React.PointerEvent<HTMLCanvasElement>) => {
    e.currentTarget.setPointerCapture(e.pointerId);
    drawingRef.current = true;
    const ctx = canvasRef.current?.getContext('2d');
    if (!ctx) return;
    const { x, y } = getPos(e);
    ctx.beginPath();
    ctx.moveTo(x, y);
  };

  const handlePointerMove = (e: React.PointerEvent<HTMLCanvasElement>) => {
    if (!drawingRef.current) return;
    const ctx = canvasRef.current?.getContext('2d');
    if (!ctx) return;
    const { x, y } = getPos(e);
    ctx.lineCap = 'round';
    ctx.lineJoin = 'round';
    if (isEraser) {
      ctx.globalCompositeOperation = 'destination-out';
      ctx.lineWidth = 22;
    } else {
      ctx.globalCompositeOperation = 'source-over';
      ctx.strokeStyle = color;
      ctx.lineWidth = 3;
    }
    ctx.lineTo(x, y);
    ctx.stroke();
  };

  const handlePointerUp = () => {
    drawingRef.current = false;
  };

  const clearCanvas = () => {
    const canvas = canvasRef.current;
    const ctx = canvas?.getContext('2d');
    if (!canvas || !ctx) return;
    ctx.clearRect(0, 0, canvas.width, canvas.height);
  };

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-slate-950/75 backdrop-blur-sm p-3">
      <div className="w-full max-w-2xl rounded-2xl border border-emerald-500/40 bg-slate-900 shadow-2xl overflow-hidden flex flex-col">
        <div className="flex items-center justify-between px-4 py-3 bg-slate-800/90 border-b border-slate-700">
          <div className="flex items-center gap-2">
            <PenTool className="w-4 h-4 text-emerald-400" />
            <span className="font-bold text-sm text-emerald-300">計算メモ（途中の式や図を書こう！）</span>
          </div>
          <button
            onClick={onClose}
            className="p-1.5 rounded-lg hover:bg-slate-700 text-slate-300"
            aria-label="閉じる"
          >
            <X className="w-5 h-5" />
          </button>
        </div>

        {promptSummary && (
          <div className="px-4 py-2 text-xs text-slate-300 bg-slate-950/60 border-b border-slate-800 whitespace-pre-line">
            {promptSummary}
          </div>
        )}

        <div className="flex items-center justify-between gap-2 px-4 py-2 bg-slate-800/60 border-b border-slate-700 flex-wrap">
          <div className="flex items-center gap-2">
            {COLORS.map((c) => (
              <button
                key={c.value}
                onClick={() => {
                  setColor(c.value);
                  setIsEraser(false);
                }}
                className={`w-7 h-7 rounded-full border-2 transition-transform ${
                  !isEraser && color === c.value ? 'border-emerald-400 scale-110' : 'border-slate-600'
                }`}
                style={{ backgroundColor: c.value }}
                title={c.label}
              />
            ))}
            <button
              onClick={() => setIsEraser(true)}
              className={`flex items-center gap-1 px-2.5 py-1 rounded-lg text-xs font-semibold border ${
                isEraser
                  ? 'bg-emerald-600/30 border-emerald-400 text-emerald-200'
                  : 'bg-slate-800 border-slate-600 text-slate-300'
              }`}
            >
              <Eraser className="w-3.5 h-3.5" /> 消しゴム
            </button>
          </div>
          <button
            onClick={clearCanvas}
            className="flex items-center gap-1 px-2.5 py-1 rounded-lg text-xs font-semibold bg-rose-950/60 border border-rose-700/60 text-rose-200 hover:bg-rose-900/60"
          >
            <Trash2 className="w-3.5 h-3.5" /> 全部消す
          </button>
        </div>

        <div className="relative h-72 sm:h-80 bg-slate-950 touch-none">
          {/* 方眼ガイド */}
          <div
            className="absolute inset-0 pointer-events-none opacity-15"
            style={{
              backgroundImage:
                'linear-gradient(to right, #64748b 1px, transparent 1px), linear-gradient(to bottom, #64748b 1px, transparent 1px)',
              backgroundSize: '24px 24px',
            }}
          />
          <canvas
            ref={canvasRef}
            onPointerDown={handlePointerDown}
            onPointerMove={handlePointerMove}
            onPointerUp={handlePointerUp}
            onPointerCancel={handlePointerUp}
            className="w-full h-full cursor-crosshair"
          />
        </div>

        <div className="px-4 py-2.5 bg-slate-800/80 border-t border-slate-700 flex justify-end">
          <button
            onClick={onClose}
            className="px-5 py-2 rounded-xl bg-emerald-600 hover:bg-emerald-500 text-white text-sm font-bold shadow"
          >
            問題に戻る
          </button>
        </div>
      </div>
    </div>
  );
};
