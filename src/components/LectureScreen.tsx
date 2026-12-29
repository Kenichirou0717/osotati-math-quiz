import React, { useState } from 'react';
import { BookOpen, ChevronLeft, ChevronRight, FastForward, GraduationCap, Swords } from 'lucide-react';
import { StageLecture } from '../types/game';
import { CharacterPortrait } from './CharacterPortrait';
import { MathDiagram } from './MathDiagram';
import { sound } from '../utils/sound';

interface LectureScreenProps {
  lecture: StageLecture;
  onStartBattle: () => void;
}

export const LectureScreen: React.FC<LectureScreenProps> = ({
  lecture,
  onStartBattle,
}) => {
  const [slideIdx, setSlideIdx] = useState(0);
  const slide = lecture.slides[slideIdx];
  const isLast = slideIdx === lecture.slides.length - 1;

  const bgImage = `${import.meta.env.BASE_URL}assets/bg_classroom.png`;

  return (
    <div
      className="min-h-screen flex flex-col justify-between bg-slate-950 bg-cover bg-center relative"
      style={{ backgroundImage: `url('${bgImage}')` }}
    >
      <div className="absolute inset-0 bg-slate-950/65 backdrop-blur-[1.5px]" />

      <div className="relative z-10 max-w-4xl w-full mx-auto px-4 py-4 sm:py-6 flex-1 flex flex-col justify-between gap-4">
        {/* ヘッダー */}
        <div className="flex items-center justify-between gap-2 flex-wrap">
          <div className="inline-flex items-center gap-2 px-3.5 py-1.5 rounded-full bg-emerald-950/90 border border-amber-500/50 text-amber-100 text-xs sm:text-sm font-extrabold shadow">
            <GraduationCap className="w-4 h-4 text-amber-300" />
            妖夢先生の黒板授業（{slideIdx + 1} / {lecture.slides.length}）
          </div>
          <button
            onClick={() => {
              sound.playClick();
              onStartBattle();
            }}
            className="inline-flex items-center gap-1.5 px-3.5 py-1.5 rounded-xl bg-slate-900/85 hover:bg-slate-800 border border-slate-600 text-slate-200 text-xs font-bold"
          >
            <FastForward className="w-3.5 h-3.5" /> 説明をとばしてバトルへ
          </button>
        </div>

        {/* 授業メインエリア */}
        <div className="space-y-4">
          <div className="text-center space-y-1">
            <div className="text-xs font-bold text-amber-300">{lecture.title}</div>
            <h2 className="text-xl sm:text-2xl font-black text-white drop-shadow">
              {slide.heading}
            </h2>
          </div>

          {/* 大きな黒板パネル */}
          <div className="rounded-2xl bg-[#133a2b]/95 border-[6px] border-amber-800 shadow-2xl p-4 sm:p-6 space-y-4 relative">
            <div className="flex items-center gap-2 border-b border-emerald-700/70 pb-2">
              <BookOpen className="w-5 h-5 text-amber-300" />
              <h3 className="font-extrabold text-base sm:text-lg text-amber-200">
                {slide.boardTitle}
              </h3>
            </div>

            <ul className="space-y-2.5 text-sm sm:text-base text-white">
              {slide.boardPoints.map((pt, idx) => (
                <li key={idx} className="flex items-start gap-2.5">
                  <span className="inline-flex items-center justify-center w-5 h-5 rounded-full bg-amber-400/25 text-amber-200 text-xs font-bold shrink-0 mt-0.5">
                    {idx + 1}
                  </span>
                  <span className="leading-relaxed font-semibold">{pt}</span>
                </li>
              ))}
            </ul>

            {slide.diagramId && (
              <div className="pt-1">
                <MathDiagram diagramId={slide.diagramId} />
              </div>
            )}

            {slide.example && (
              <div className="rounded-xl bg-slate-950/60 border border-emerald-400/40 p-4 space-y-2">
                <div className="font-extrabold text-amber-300 text-sm sm:text-base">
                  {slide.example.problem}
                </div>
                <ol className="list-decimal list-inside space-y-1 text-xs sm:text-sm text-emerald-50">
                  {slide.example.solutionSteps.map((s, idx) => (
                    <li key={idx}>{s}</li>
                  ))}
                </ol>
                <div className="pt-1 text-sm sm:text-base font-black text-amber-200">
                  答え：{slide.example.answer}
                </div>
              </div>
            )}
          </div>

          {/* 妖夢先生の説明＆生徒の反応（茶番劇風） */}
          <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
            <div className="flex items-center gap-3 rounded-2xl bg-slate-950/90 border-2 border-teal-500/50 p-3 shadow-xl">
              <CharacterPortrait
                character="youmu"
                expression={slide.youmuExpression}
                size="sm"
                className="shrink-0"
              />
              <div className="space-y-0.5">
                <span className="inline-block text-xs font-extrabold px-2 py-0.5 rounded bg-teal-800/90 text-teal-100">
                  妖夢先生
                </span>
                <p className="text-xs sm:text-sm text-slate-100 leading-relaxed font-medium">
                  {slide.youmuText}
                </p>
              </div>
            </div>

            {slide.studentReaction && (
              <div className="flex items-center justify-end gap-3 rounded-2xl bg-slate-950/90 border-2 border-amber-500/40 p-3 shadow-xl">
                <div className="text-right space-y-0.5">
                  <span
                    className={`inline-block text-xs font-extrabold px-2 py-0.5 rounded ${
                      slide.studentReaction.character === 'reimu'
                        ? 'bg-rose-800/90 text-rose-100'
                        : 'bg-amber-700/90 text-amber-100'
                    }`}
                  >
                    {slide.studentReaction.character === 'reimu' ? '霊夢' : '魔理沙'}
                  </span>
                  <p className="text-xs sm:text-sm text-slate-100 leading-relaxed font-medium">
                    {slide.studentReaction.text}
                  </p>
                </div>
                <CharacterPortrait
                  character={slide.studentReaction.character}
                  expression={slide.studentReaction.expression}
                  size="sm"
                  flip
                  className="shrink-0"
                />
              </div>
            )}
          </div>
        </div>

        {/* フッターナビゲーション */}
        <div className="flex items-center justify-between gap-3 pt-1">
          <button
            disabled={slideIdx === 0}
            onClick={() => {
              sound.playClick();
              setSlideIdx((i) => Math.max(0, i - 1));
            }}
            className="inline-flex items-center gap-1.5 px-4 py-3 rounded-xl bg-slate-800/90 hover:bg-slate-700 disabled:opacity-40 disabled:cursor-not-allowed border border-slate-600 text-slate-200 text-sm font-bold"
          >
            <ChevronLeft className="w-4 h-4" /> 前の説明へ
          </button>

          {isLast ? (
            <button
              onClick={() => {
                sound.playPanelSelect();
                onStartBattle();
              }}
              className="inline-flex items-center gap-2 px-7 py-3.5 rounded-2xl bg-gradient-to-r from-emerald-500 to-teal-600 hover:from-emerald-400 hover:to-teal-500 text-white font-black text-base shadow-xl shadow-emerald-950/60 transition-transform hover:scale-[1.02]"
            >
              <Swords className="w-5 h-5" /> わかった！クイズバトルへ！
            </button>
          ) : (
            <button
              onClick={() => {
                sound.playClick();
                setSlideIdx((i) => i + 1);
              }}
              className="inline-flex items-center gap-1.5 px-6 py-3 rounded-xl bg-emerald-600 hover:bg-emerald-500 text-white font-bold text-sm shadow-lg"
            >
              次のポイントへ <ChevronRight className="w-4 h-4" />
            </button>
          )}
        </div>
      </div>
    </div>
  );
};
