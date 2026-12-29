import React from 'react';
import { BookOpen, Map, RotateCcw, Star, Trophy } from 'lucide-react';
import { BattleResult, StageConfig } from '../types/game';
import { CharacterPortrait } from './CharacterPortrait';
import { sound } from '../utils/sound';

interface ResultScreenProps {
  stage: StageConfig;
  result: BattleResult;
  onRetry: () => void;
  onBackMap: () => void;
  onOpenReview: () => void;
}

export const ResultScreen: React.FC<ResultScreenProps> = ({
  stage,
  result,
  onRetry,
  onBackMap,
  onOpenReview,
}) => {
  const accuracy =
    result.totalAnswered > 0
      ? Math.round((result.correctCount / result.totalAnswered) * 100)
      : 0;

  return (
    <div className="min-h-screen flex items-center justify-center px-4 py-8 bg-gradient-to-b from-slate-900 via-slate-950 to-slate-950">
      <div className="w-full max-w-xl rounded-3xl border border-slate-700 bg-slate-900/95 shadow-2xl p-6 sm:p-8 text-center space-y-6">
        <div className="space-y-1">
          <div className="text-xs font-bold text-emerald-300">{stage.title}</div>
          <h2
            className={`text-3xl sm:text-4xl font-black flex items-center justify-center gap-2 ${
              result.won ? 'text-amber-300' : 'text-rose-400'
            }`}
          >
            {result.won && <Trophy className="w-8 h-8 text-amber-400" />}
            {result.won ? 'ステージクリア！' : 'おしくもまけてしまった…'}
          </h2>
        </div>

        {/* 星評価 */}
        <div className="flex items-center justify-center gap-3">
          {[1, 2, 3].map((s) => (
            <Star
              key={s}
              className={`w-10 h-10 transition-transform ${
                result.stars >= s
                  ? 'fill-amber-400 text-amber-400 scale-110 drop-shadow'
                  : 'text-slate-700'
              }`}
            />
          ))}
        </div>

        {/* 妖夢先生コメント */}
        <div className="flex items-center gap-4 rounded-2xl bg-slate-950/70 border border-slate-800 p-4 text-left">
          <CharacterPortrait
            character="youmu"
            expression={result.won ? 'happy' : 'troubled'}
            size="sm"
            className="shrink-0"
          />
          <p className="text-sm text-slate-200 leading-relaxed">
            {result.won
              ? result.stars === 3
                ? 'はなまる満点！パーフェクトに近いかつやくでした！このちょうしで次の授業もがんばろう！'
                : 'クリアおめでとう！間違えた問題があったら、復習ノートでもう一度見なおしておこうね！'
              : 'だいじょうぶ！算数は解き直すとぐんと上手になるよ！じっくりモードや復習ノートをつかってもう一度チャレンジしよう！'}
          </p>
        </div>

        {/* スコア詳細 */}
        <div className="grid grid-cols-3 gap-3">
          <div className="rounded-xl bg-slate-800/70 p-3 border border-slate-700">
            <div className="text-xs text-slate-400">正解率</div>
            <div className="text-xl font-extrabold text-emerald-300 mt-1">{accuracy}%</div>
            <div className="text-[11px] text-slate-400">
              {result.correctCount}/{result.totalAnswered}問
            </div>
          </div>
          <div className="rounded-xl bg-slate-800/70 p-3 border border-slate-700">
            <div className="text-xs text-slate-400">最大連続</div>
            <div className="text-xl font-extrabold text-amber-300 mt-1">{result.maxChain}</div>
            <div className="text-[11px] text-slate-400">CHAIN</div>
          </div>
          <div className="rounded-xl bg-slate-800/70 p-3 border border-slate-700">
            <div className="text-xs text-slate-400">残りHP</div>
            <div className="text-xl font-extrabold text-sky-300 mt-1">{result.remainingHp}</div>
            <div className="text-[11px] text-slate-400">/ {result.maxHp}</div>
          </div>
        </div>

        {/* アクションボタン */}
        <div className="flex flex-col sm:flex-row gap-3 pt-2">
          <button
            onClick={() => {
              sound.playClick();
              onBackMap();
            }}
            className="flex-1 inline-flex items-center justify-center gap-2 px-5 py-3 rounded-xl bg-emerald-600 hover:bg-emerald-500 text-white font-bold shadow"
          >
            <Map className="w-4 h-4" /> マップへ戻る
          </button>
          <button
            onClick={() => {
              sound.playClick();
              onRetry();
            }}
            className="flex-1 inline-flex items-center justify-center gap-2 px-5 py-3 rounded-xl bg-slate-800 hover:bg-slate-700 border border-slate-600 text-slate-100 font-bold"
          >
            <RotateCcw className="w-4 h-4" /> もう一度チャレンジ
          </button>
        </div>

        {result.wrongQuestionIds.length > 0 && (
          <button
            onClick={() => {
              sound.playClick();
              onOpenReview();
            }}
            className="w-full inline-flex items-center justify-center gap-2 px-4 py-2.5 rounded-xl bg-amber-950/60 hover:bg-amber-900/60 border border-amber-500/40 text-amber-200 text-sm font-bold"
          >
            <BookOpen className="w-4 h-4" /> 間違えた {result.wrongQuestionIds.length} 問を復習ノートで見る
          </button>
        )}
      </div>
    </div>
  );
};
