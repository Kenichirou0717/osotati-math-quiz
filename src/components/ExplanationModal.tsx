import React from 'react';
import { CheckCircle2, XCircle, ArrowRight } from 'lucide-react';
import { MathQuestion } from '../types/game';
import { CharacterPortrait } from './CharacterPortrait';
import { MathDiagram } from './MathDiagram';

interface ExplanationModalProps {
  question: MathQuestion;
  selectedIndex: number | null;
  isCorrect: boolean;
  onContinue: () => void;
  continueLabel?: string;
}

export const ExplanationModal: React.FC<ExplanationModalProps> = ({
  question,
  selectedIndex,
  isCorrect,
  onContinue,
  continueLabel = '次のターンへ',
}) => {
  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-slate-950/80 backdrop-blur-sm p-3 overflow-y-auto">
      <div className="w-full max-w-xl rounded-2xl border border-slate-700 bg-slate-900 shadow-2xl overflow-hidden my-auto">
        <div
          className={`px-5 py-3.5 flex items-center justify-between ${
            isCorrect
              ? 'bg-gradient-to-r from-emerald-800/80 to-teal-900/80 border-b border-emerald-500/40'
              : 'bg-gradient-to-r from-rose-900/80 to-slate-900 border-b border-rose-500/40'
          }`}
        >
          <div className="flex items-center gap-2">
            {isCorrect ? (
              <CheckCircle2 className="w-6 h-6 text-emerald-300" />
            ) : (
              <XCircle className="w-6 h-6 text-rose-300" />
            )}
            <span className="font-bold text-lg text-white">
              {isCorrect ? '正解！すごいね！' : 'おしい！黒板で確認しよう'}
            </span>
          </div>
          <span className="text-xs px-2.5 py-1 rounded-full bg-slate-950/50 text-slate-200 border border-slate-600">
            {question.category}
          </span>
        </div>

        <div className="p-5 space-y-4 max-h-[75vh] overflow-y-auto">
          <div className="rounded-xl bg-slate-950/70 border border-slate-800 p-3.5 text-sm text-slate-200 whitespace-pre-line">
            {question.prompt}
          </div>

          {question.diagramId && <MathDiagram diagramId={question.diagramId} />}

          <div className="grid grid-cols-2 gap-2 text-sm">
            <div className="rounded-xl bg-emerald-950/50 border border-emerald-600/40 p-3">
              <div className="text-xs text-emerald-300 font-semibold">正解</div>
              <div className="text-lg font-bold text-white mt-0.5">
                {question.choices[question.answerIndex]}
              </div>
            </div>
            <div className="rounded-xl bg-slate-800/60 border border-slate-700 p-3">
              <div className="text-xs text-slate-400 font-semibold">選んだ答え</div>
              <div
                className={`text-lg font-bold mt-0.5 ${
                  isCorrect ? 'text-emerald-300' : 'text-rose-300'
                }`}
              >
                {selectedIndex !== null ? question.choices[selectedIndex] : '時間切れ'}
              </div>
            </div>
          </div>

          {/* 途中式ステップ */}
          <div className="rounded-xl bg-[#133a2b]/90 border-2 border-amber-700/80 p-4 space-y-2">
            <div className="text-xs font-bold text-amber-300 tracking-wider">
              黒板メモ：途中の式と考え方
            </div>
            <ol className="space-y-1.5 text-sm text-white list-decimal list-inside">
              {question.explanation.steps.map((step, idx) => (
                <li key={idx} className="leading-relaxed">
                  {step}
                </li>
              ))}
            </ol>
          </div>

          {/* 妖夢先生のワンポイント */}
          <div className="flex items-center gap-3 rounded-xl bg-teal-950/50 border border-teal-500/30 p-3">
            <CharacterPortrait
              character="youmu"
              expression={isCorrect ? 'happy' : 'normal'}
              size="sm"
              className="shrink-0"
            />
            <div>
              <div className="text-xs font-bold text-teal-300">妖夢先生のワンポイント</div>
              <p className="text-sm text-slate-100 leading-relaxed mt-0.5">
                {question.explanation.youmuComment}
              </p>
            </div>
          </div>
        </div>

        <div className="px-5 py-3.5 bg-slate-800/80 border-t border-slate-700 flex justify-end">
          <button
            onClick={onContinue}
            className="inline-flex items-center gap-2 px-6 py-2.5 rounded-xl bg-emerald-600 hover:bg-emerald-500 text-white font-bold shadow-lg transition-colors"
          >
            {continueLabel}
            <ArrowRight className="w-4 h-4" />
          </button>
        </div>
      </div>
    </div>
  );
};
