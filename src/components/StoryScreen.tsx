import React, { useState } from 'react';
import { ChevronRight, FastForward } from 'lucide-react';
import { StoryLine } from '../types/game';
import { CharacterPortrait } from './CharacterPortrait';
import { sound } from '../utils/sound';

interface StoryScreenProps {
  lines: StoryLine[];
  stageTitle: string;
  onFinish: () => void;
}

export const StoryScreen: React.FC<StoryScreenProps> = ({
  lines,
  stageTitle,
  onFinish,
}) => {
  const [index, setIndex] = useState(0);
  const current = lines[index];

  if (!current) {
    onFinish();
    return null;
  }

  const bgImage = `${import.meta.env.BASE_URL}assets/bg_classroom.png`;

  const handleNext = () => {
    sound.playClick();
    if (index + 1 < lines.length) {
      setIndex(index + 1);
    } else {
      onFinish();
    }
  };

  return (
    <div
      onClick={handleNext}
      className="min-h-screen flex flex-col justify-between bg-slate-950 bg-cover bg-center p-4 sm:p-6 cursor-pointer select-none relative"
      style={{ backgroundImage: `url('${bgImage}')` }}
    >
      <div className="absolute inset-0 bg-slate-950/35 pointer-events-none" />
      <div className="relative z-10 flex flex-col justify-between flex-1">
        {/* 上部バー */}
        <div className="max-w-4xl w-full mx-auto flex items-center justify-between">
          <span className="text-xs sm:text-sm font-bold px-3.5 py-1.5 rounded-full bg-emerald-950/90 border border-amber-700/70 text-amber-100 shadow">
            🏫 {stageTitle}
          </span>
          <button
            onClick={(e) => {
              e.stopPropagation();
              sound.playClick();
              onFinish();
            }}
            className="inline-flex items-center gap-1.5 text-xs font-bold px-3.5 py-1.5 rounded-xl bg-slate-900/85 hover:bg-slate-800 border border-slate-600 text-slate-200"
          >
            <FastForward className="w-3.5 h-3.5" /> スキップ
          </button>
        </div>

        {/* 立ち絵エリア（ゆっくり茶番劇風に教室の前で掛け合い） */}
        <div className="max-w-4xl w-full mx-auto flex-1 flex items-end justify-center gap-4 sm:gap-12 py-4">
          {current.centerChar ? (
            <div className="transition-all duration-300">
              <CharacterPortrait
                character={current.centerChar.id}
                expression={current.centerChar.expression}
                size="lg"
              />
            </div>
          ) : (
            <>
              <div
                className={`transition-all duration-300 ${
                  current.leftChar
                    ? current.speaker === current.leftChar.id
                      ? 'scale-105 opacity-100'
                      : 'scale-95 opacity-70'
                    : 'opacity-0'
                }`}
              >
                {current.leftChar && (
                  <CharacterPortrait
                    character={current.leftChar.id}
                    expression={current.leftChar.expression}
                    size="lg"
                  />
                )}
              </div>
              <div
                className={`transition-all duration-300 ${
                  current.rightChar
                    ? current.speaker === current.rightChar.id
                      ? 'scale-105 opacity-100'
                      : 'scale-95 opacity-70'
                    : 'opacity-0'
                }`}
              >
                {current.rightChar && (
                  <CharacterPortrait
                    character={current.rightChar.id}
                    expression={current.rightChar.expression}
                    size="lg"
                    flip
                  />
                )}
              </div>
            </>
          )}
        </div>

        {/* ゆっくり茶番劇風・字幕メッセージウィンドウ */}
        <div className="max-w-4xl w-full mx-auto">
          <div className="rounded-2xl bg-slate-950/90 border-4 border-amber-700/80 shadow-2xl p-5 sm:p-6 space-y-2.5">
            <div className="flex items-center justify-between">
              <span
                className={`text-sm sm:text-base font-extrabold px-3.5 py-0.5 rounded-lg ${
                  current.speaker === 'youmu'
                    ? 'bg-teal-800/90 text-teal-100 border border-teal-400/50'
                    : current.speaker === 'reimu'
                    ? 'bg-rose-800/90 text-rose-100 border border-rose-400/50'
                    : current.speaker === 'marisa'
                    ? 'bg-amber-700/90 text-amber-100 border border-amber-400/50'
                    : 'bg-slate-800 text-slate-200'
                }`}
              >
                {current.speakerName}
              </span>
              <span className="text-xs text-slate-400">
                {index + 1} / {lines.length}
              </span>
            </div>

            <p className="text-base sm:text-xl font-bold text-white leading-relaxed min-h-[4.5rem]">
              {current.text}
            </p>

            <div className="flex justify-end items-center text-xs text-amber-300 font-bold gap-1">
              クリックしてつぎへ <ChevronRight className="w-4 h-4 animate-pulse" />
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};
