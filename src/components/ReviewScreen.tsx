import React, { useMemo, useState } from 'react';
import { ArrowLeft, CheckCircle2, HelpCircle, RotateCcw, Trash2 } from 'lucide-react';
import { QUESTIONS } from '../data/questions';
import { MathQuestion, SaveData } from '../types/game';
import { CharacterPortrait } from './CharacterPortrait';
import { ExplanationModal } from './ExplanationModal';
import { MathDiagram } from './MathDiagram';
import { sound } from '../utils/sound';

interface ReviewScreenProps {
  saveData: SaveData;
  onRecordAnswer: (questionId: string, isCorrect: boolean) => void;
  onResetSave: () => void;
  onBack: () => void;
}

export const ReviewScreen: React.FC<ReviewScreenProps> = ({
  saveData,
  onRecordAnswer,
  onResetSave,
  onBack,
}) => {
  const [practiceQuestion, setPracticeQuestion] = useState<MathQuestion | null>(null);
  const [selectedChoice, setSelectedChoice] = useState<number | null>(null);

  const stats = useMemo(() => {
    const histories = Object.values(saveData.questionHistory);
    const totalAttempts = histories.reduce((s, h) => s + h.attempts, 0);
    const totalCorrect = histories.reduce((s, h) => s + h.correctCount, 0);
    const accuracy = totalAttempts > 0 ? Math.round((totalCorrect / totalAttempts) * 100) : 0;

    const weakQuestions = QUESTIONS.filter((q) => {
      const h = saveData.questionHistory[q.id];
      return h && !h.lastCorrect;
    });

    return { totalAttempts, totalCorrect, accuracy, weakQuestions };
  }, [saveData]);

  const handlePracticeAnswer = (idx: number) => {
    if (!practiceQuestion) return;
    const isCorrect = idx === practiceQuestion.answerIndex;
    if (isCorrect) sound.playCorrect();
    else sound.playWrong();
    onRecordAnswer(practiceQuestion.id, isCorrect);
    setSelectedChoice(idx);
  };

  return (
    <div className="min-h-screen bg-slate-950 text-slate-100 pb-12">
      <header className="sticky top-0 z-20 bg-slate-900/90 backdrop-blur border-b border-slate-800 px-4 py-3">
        <div className="max-w-4xl mx-auto flex items-center justify-between">
          <button
            onClick={() => {
              sound.playClick();
              onBack();
            }}
            className="inline-flex items-center gap-1.5 text-sm text-slate-300 hover:text-white px-3 py-1.5 rounded-lg hover:bg-slate-800"
          >
            <ArrowLeft className="w-4 h-4" /> 戻る
          </button>
          <span className="font-bold text-sm text-emerald-300">妖夢先生の 復習ノート</span>
        </div>
      </header>

      <main className="max-w-4xl mx-auto px-4 pt-6 space-y-6">
        {/* 成績サマリー */}
        <section className="rounded-2xl bg-slate-900 border border-slate-800 p-5 flex flex-col sm:flex-row items-center justify-between gap-4">
          <div className="flex items-center gap-4">
            <CharacterPortrait character="youmu" expression="normal" size="sm" />
            <div>
              <h2 className="font-extrabold text-lg text-white">これまでの記録</h2>
              <p className="text-xs sm:text-sm text-slate-400">
                解いた問題 {stats.totalAttempts} 問 ／ 正解率 {stats.accuracy}%
              </p>
            </div>
          </div>
          <button
            onClick={() => {
              if (window.confirm('記録を全部けして、はじめからにしますか？')) {
                onResetSave();
              }
            }}
            className="inline-flex items-center gap-1.5 px-3 py-1.5 rounded-xl bg-rose-950/60 hover:bg-rose-900/60 border border-rose-700/50 text-rose-200 text-xs font-semibold"
          >
            <Trash2 className="w-3.5 h-3.5" /> 記録をけす
          </button>
        </section>

        {/* 要復習リスト */}
        <section className="space-y-3">
          <h3 className="text-base font-extrabold text-amber-300 flex items-center gap-2">
            <HelpCircle className="w-5 h-5" />
            このまえ間違えた問題（{stats.weakQuestions.length}問）
          </h3>

          {stats.weakQuestions.length === 0 ? (
            <div className="rounded-2xl bg-slate-900/70 border border-slate-800 p-6 text-center text-sm text-slate-400 space-y-2">
              <CheckCircle2 className="w-8 h-8 text-emerald-400 mx-auto" />
              <p>いま、間違えたままの問題はありません！すごいね！</p>
            </div>
          ) : (
            <div className="space-y-2.5">
              {stats.weakQuestions.map((q) => (
                <div
                  key={q.id}
                  className="rounded-xl bg-slate-900 border border-slate-800 p-4 flex flex-col sm:flex-row items-start sm:items-center justify-between gap-3"
                >
                  <div className="space-y-1">
                    <span className="text-[11px] font-bold px-2 py-0.5 rounded bg-slate-800 text-emerald-300">
                      {q.category}
                    </span>
                    <p className="text-sm text-slate-100 whitespace-pre-line">{q.prompt}</p>
                  </div>
                  <button
                    onClick={() => {
                      sound.playPanelSelect();
                      setPracticeQuestion(q);
                      setSelectedChoice(null);
                    }}
                    className="shrink-0 inline-flex items-center gap-1.5 px-4 py-2 rounded-xl bg-emerald-600 hover:bg-emerald-500 text-white text-xs font-bold"
                  >
                    <RotateCcw className="w-3.5 h-3.5" /> 解き直す
                  </button>
                </div>
              ))}
            </div>
          )}
        </section>

        {/* 全問題ライブラリ */}
        <section className="space-y-3">
          <h3 className="text-base font-extrabold text-slate-200">
            全部の問題リスト（全{QUESTIONS.length}問・いつでも練習できるよ）
          </h3>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-2.5">
            {QUESTIONS.map((q) => {
              const hist = saveData.questionHistory[q.id];
              return (
                <button
                  key={q.id}
                  onClick={() => {
                    sound.playClick();
                    setPracticeQuestion(q);
                    setSelectedChoice(null);
                  }}
                  className="text-left rounded-xl bg-slate-900/80 hover:bg-slate-800 border border-slate-800 hover:border-emerald-500/50 p-3.5 transition-colors space-y-1.5"
                >
                  <div className="flex items-center justify-between text-xs">
                    <span className="font-bold text-emerald-300">{q.category}</span>
                    <span className="text-slate-400">
                      {hist
                        ? hist.lastCorrect
                          ? `〇 正解 (${hist.correctCount}/${hist.attempts})`
                          : `× もう一回 (${hist.correctCount}/${hist.attempts})`
                        : 'まだ'}
                    </span>
                  </div>
                  <p className="text-xs text-slate-200 line-clamp-2 whitespace-pre-line">{q.prompt}</p>
                </button>
              );
            })}
          </div>
        </section>
      </main>

      {/* 個別解き直しモーダル */}
      {practiceQuestion && selectedChoice === null && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-slate-950/80 backdrop-blur-sm p-3">
          <div className="w-full max-w-xl rounded-2xl bg-slate-900 border border-slate-700 p-5 space-y-4 shadow-2xl">
            <div className="flex items-center justify-between">
              <span className="text-xs font-bold px-2.5 py-1 rounded bg-slate-800 text-emerald-300">
                復習：{practiceQuestion.category}
              </span>
              <button
                onClick={() => setPracticeQuestion(null)}
                className="text-xs text-slate-400 hover:text-white"
              >
                閉じる
              </button>
            </div>
            <div className="text-base font-bold text-white whitespace-pre-line bg-slate-950/70 p-4 rounded-xl border border-slate-800">
              {practiceQuestion.prompt}
            </div>
            {practiceQuestion.diagramId && <MathDiagram diagramId={practiceQuestion.diagramId} />}
            <div className="grid grid-cols-2 gap-2.5">
              {practiceQuestion.choices.map((c, idx) => (
                <button
                  key={idx}
                  onClick={() => handlePracticeAnswer(idx)}
                  className="px-4 py-3 rounded-xl bg-slate-800 hover:bg-emerald-900/50 border border-slate-600 hover:border-emerald-400 text-left font-bold text-sm text-white"
                >
                  {['A', 'B', 'C', 'D'][idx]}. {c}
                </button>
              ))}
            </div>
          </div>
        </div>
      )}

      {practiceQuestion && selectedChoice !== null && (
        <ExplanationModal
          question={practiceQuestion}
          selectedIndex={selectedChoice}
          isCorrect={selectedChoice === practiceQuestion.answerIndex}
          onContinue={() => {
            setPracticeQuestion(null);
            setSelectedChoice(null);
          }}
          continueLabel="復習リストに戻る"
        />
      )}
    </div>
  );
};
