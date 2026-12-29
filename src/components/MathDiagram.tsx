import React from 'react';

interface MathDiagramProps {
  diagramId: string;
}

/**
 * 問題・解説用のSVG図解レンダラー
 * 数列の図・周期図・平面図形・立体図形を鮮明に描画する
 */
export const MathDiagram: React.FC<MathDiagramProps> = ({ diagramId }) => {
  switch (diagramId) {
    case 'ch2_tile_pattern':
      return (
        <svg viewBox="0 0 360 110" className="w-full max-w-md mx-auto bg-slate-900/70 rounded-lg border border-slate-700 p-2">
          <text x="14" y="22" fill="#94a3b8" fontSize="12">白(○)と黒(●)の並び方（5個で1組）</text>
          {[0, 1, 2, 3, 4, 5, 6, 7, 8, 9].map((i) => {
            const isBlack = i % 5 === 0 || i % 5 === 1;
            const cx = 30 + i * 32;
            return (
              <g key={i}>
                <circle
                  cx={cx}
                  cy={58}
                  r={11}
                  fill={isBlack ? '#1e293b' : '#f8fafc'}
                  stroke={isBlack ? '#38bdf8' : '#94a3b8'}
                  strokeWidth="2.2"
                />
                <text x={cx} y={88} textAnchor="middle" fill="#cbd5e1" fontSize="11">
                  {i + 1}
                </text>
              </g>
            );
          })}
          <text x="342" y="62" fill="#cbd5e1" fontSize="16">…</text>
          {/* 1周期のカッコ */}
          <path d="M 18 96 L 18 102 L 170 102 L 170 96" fill="none" stroke="#38bdf8" strokeWidth="1.5" />
        </svg>
      );

    case 'ch2_matchstick_squares':
      return (
        <svg viewBox="0 0 360 110" className="w-full max-w-md mx-auto bg-slate-900/70 rounded-lg border border-slate-700 p-2">
          <text x="14" y="20" fill="#94a3b8" fontSize="12">マッチぼうで正方形を横に並べる</text>
          {[0, 1, 2, 3].map((i) => {
            const x = 35 + i * 52;
            return (
              <g key={i}>
                <rect x={x} y={36} width={52} height={52} fill="none" stroke="#f59e0b" strokeWidth="4" />
                <text x={x + 26} y={66} textAnchor="middle" fill="#fef3c7" fontSize="13" fontWeight="bold">
                  {i + 1}個目
                </text>
              </g>
            );
          })}
          <text x="275" y="66" fill="#cbd5e1" fontSize="15">…… 20個</text>
        </svg>
      );

    case 'ch2_group_sequence':
      return (
        <svg viewBox="0 0 360 115" className="w-full max-w-md mx-auto bg-slate-900/70 rounded-lg border border-slate-700 p-2">
          <text x="14" y="20" fill="#94a3b8" fontSize="12">1段目からじゅんに数が並ぶピラミッド</text>
          <text x="180" y="42" textAnchor="middle" fill="#f8fafc" fontSize="14" fontWeight="bold">1段目：  1</text>
          <text x="180" y="62" textAnchor="middle" fill="#bae6fd" fontSize="14" fontWeight="bold">2段目：  2   3</text>
          <text x="180" y="82" textAnchor="middle" fill="#a7f3d0" fontSize="14" fontWeight="bold">3段目：  4   5   6</text>
          <text x="180" y="102" textAnchor="middle" fill="#fde68a" fontSize="14" fontWeight="bold">4段目：  7   8   9  10</text>
        </svg>
      );

    default:
      return null;
  }
};
