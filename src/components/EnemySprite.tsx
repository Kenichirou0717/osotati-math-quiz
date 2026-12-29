import React, { useState } from 'react';
import { EnemyConfig } from '../types/game';

interface EnemySpriteProps {
  spriteType: EnemyConfig['spriteType'];
  hitFlash?: boolean;
  className?: string;
}

const BASE = import.meta.env.BASE_URL;

const ENEMY_IMAGE_MAP: Record<EnemyConfig['spriteType'], string> = {
  ghost: `${BASE}assets/enemy_ghost.png`,
  book: `${BASE}assets/enemy_book.png`,
  golem: `${BASE}assets/enemy_book.png`,
  boss_sword: `${BASE}assets/enemy_boss_sword.png`,
  boss_crystal: `${BASE}assets/enemy_boss_crystal.png`,
};

export const EnemySprite: React.FC<EnemySpriteProps> = ({
  spriteType,
  hitFlash = false,
  className = '',
}) => {
  const [imgFailed, setImgFailed] = useState(false);
  const src = ENEMY_IMAGE_MAP[spriteType];

  return (
    <div
      className={`relative inline-flex items-center justify-center transition-transform ${
        hitFlash ? 'animate-shake brightness-150' : 'animate-float-slow'
      } ${className}`}
    >
      {!imgFailed ? (
        <img
          src={src}
          alt={spriteType}
          onError={() => setImgFailed(true)}
          className="w-full h-full object-cover rounded-2xl border-2 border-slate-600/80 shadow-[0_0_24px_rgba(16,185,129,0.28)] select-none"
        />
      ) : (
        <div className="w-full h-full rounded-2xl bg-slate-800 border-2 border-slate-600 flex items-center justify-center text-sm font-bold text-amber-300">
          式神
        </div>
      )}
    </div>
  );
};
