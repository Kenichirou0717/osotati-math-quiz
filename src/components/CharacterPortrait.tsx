import React, { useEffect, useState } from 'react';
import { CharacterId, Expression } from '../types/game';
import { renderCharacterExpression } from '../utils/psdRenderer';

interface CharacterPortraitProps {
  character: CharacterId;
  expression?: Expression;
  size?: 'sm' | 'md' | 'lg';
  flip?: boolean;
  className?: string;
  /** 外部イラストを指定する場合に上書き可能（デフォルトは textures/*.psd を直接合成） */
  customImageUrl?: string;
}

const SIZE_MAP = {
  sm: 'w-16 h-16',
  md: 'w-28 h-28 sm:w-32 sm:h-32',
  lg: 'w-44 h-44 sm:w-56 sm:h-56',
};

export const CharacterPortrait: React.FC<CharacterPortraitProps> = ({
  character,
  expression = 'normal',
  size = 'md',
  flip = false,
  className = '',
  customImageUrl,
}) => {
  const [renderedUrl, setRenderedUrl] = useState<string | null>(customImageUrl ?? null);
  const [failed, setFailed] = useState(false);

  useEffect(() => {
    if (customImageUrl) {
      setRenderedUrl(customImageUrl);
      setFailed(false);
      return;
    }

    let cancelled = false;
    setFailed(false);

    renderCharacterExpression(character, expression)
      .then((url) => {
        if (!cancelled) setRenderedUrl(url);
      })
      .catch(() => {
        if (!cancelled) setFailed(true);
      });

    return () => {
      cancelled = true;
    };
  }, [character, expression, customImageUrl]);

  if (failed) {
    return (
      <div
        className={`${SIZE_MAP[size]} rounded-full bg-slate-800 border-2 border-slate-600 flex items-center justify-center text-xs font-bold text-slate-200 ${className}`}
      >
        {character}
      </div>
    );
  }

  return (
    <div className={`relative inline-flex items-end justify-center select-none ${SIZE_MAP[size]} ${className}`}>
      {renderedUrl ? (
        <img
          src={renderedUrl}
          alt={`${character}-${expression}`}
          className={`w-full h-full object-contain drop-shadow-[0_6px_14px_rgba(0,0,0,0.65)] transition-transform ${
            flip ? '-scale-x-100' : ''
          }`}
        />
      ) : (
        <div className="w-10 h-10 rounded-full border-2 border-emerald-400/50 border-t-transparent animate-spin" />
      )}
    </div>
  );
};
