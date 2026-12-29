import React from 'react';
import { ArrowLeft, BookOpen, Lock, Play, Star, Swords } from 'lucide-react';
import { CHAPTERS } from '../data/chapters';
import { SaveData } from '../types/game';
import { sound } from '../utils/sound';

interface MapScreenProps {
  saveData: SaveData;
  onSelectStage: (stageId: string) => void;
  onBackTitle: () => void;
  onOpenReview: () => void;
}

export const MapScreen: React.FC<MapScreenProps> = ({
  saveData,
  onSelectStage,
  onBackTitle,
  onOpenReview,
}) => {
  const totalStars = Object.values(saveData.clearedStages).reduce((acc, r) => acc + r.stars, 0);
  const maxAvailableStars = CHAPTERS.filter((c) => c.available).reduce(
    (acc, c) => acc + c.stages.length * 3,
    0
  );

  return (
    <div className="min-h-screen bg-slate-950 text-slate-100 pb-12">
      {/* ヘッダー */}
      <header className="sticky top-0 z-20 bg-slate-900/90 backdrop-blur border-b border-slate-800 px-4 py-3">
        <div className="max-w-4xl mx-auto flex items-center justify-between gap-2">
          <button
            onClick={() => {
              sound.playClick();
              onBackTitle();
            }}
            className="inline-flex items-center gap-1.5 text-sm text-slate-300 hover:text-white px-3 py-1.5 rounded-lg hover:bg-slate-800"
          >
            <ArrowLeft className="w-4 h-4" /> タイトルへ
          </button>

          <div className="flex items-center gap-3">
            <div className="flex items-center gap-1.5 px-3 py-1 rounded-full bg-amber-950/60 border border-amber-500/40 text-amber-300 text-sm font-bold">
              <Star className="w-4 h-4 fill-amber-400 text-amber-400" />
              {totalStars} / {maxAvailableStars}
            </div>
            <button
              onClick={() => {
                sound.playClick();
                onOpenReview();
              }}
              className="inline-flex items-center gap-1.5 px-3 py-1.5 rounded-xl bg-slate-800 hover:bg-slate-700 border border-slate-700 text-xs sm:text-sm font-semibold"
            >
              <BookOpen className="w-4 h-4 text-emerald-400" /> 復習ノート
            </button>
          </div>
        </div>
      </header>

      <main className="max-w-4xl mx-auto px-4 pt-6 space-y-6">
        <div className="space-y-1">
          <h2 className="text-2xl font-extrabold text-white">遅達学園の 授業マップ</h2>
          <p className="text-sm text-slate-400">
            きょうはどの授業に出る？妖夢先生の黒板説明のあと、クイズバトルがはじまるよ！
          </p>
        </div>

        <div className="space-y-5">
          {CHAPTERS.map((chapter) => (
            <section
              key={chapter.id}
              className={`rounded-2xl border overflow-hidden ${
                chapter.available
                  ? 'border-slate-700 bg-slate-900/90 shadow-lg'
                  : 'border-slate-800/80 bg-slate-900/40 opacity-75'
              }`}
            >
              <div className={`px-5 py-4 bg-gradient-to-r ${chapter.themeColor} flex items-center justify-between gap-3 flex-wrap`}>
                <div>
                  <div className="text-xs font-bold tracking-wider text-white/85">
                    第{chapter.number}章
                  </div>
                  <h3 className="text-lg sm:text-xl font-extrabold text-white">
                    {chapter.title}
                  </h3>
                  <p className="text-xs sm:text-sm text-white/90 mt-0.5">{chapter.subtitle}</p>
                </div>
                <span className="text-xs px-3 py-1 rounded-full bg-slate-950/40 text-white border border-white/20">
                  {chapter.examFocus}
                </span>
              </div>

              {chapter.available ? (
                <div className="p-4 grid grid-cols-1 md:grid-cols-2 gap-3">
                  {chapter.stages.map((stage) => {
                    const record = saveData.clearedStages[stage.id];
                    return (
                      <button
                        key={stage.id}
                        onClick={() => {
                          sound.playPanelSelect();
                          onSelectStage(stage.id);
                        }}
                        className="text-left rounded-xl p-4 bg-slate-800/70 hover:bg-slate-800 border border-slate-700 hover:border-emerald-400/60 transition-all group flex flex-col justify-between gap-3"
                      >
                        <div className="space-y-1">
                          <div className="flex items-center justify-between gap-2">
                            <span className="text-xs font-semibold px-2 py-0.5 rounded bg-slate-950/70 text-emerald-300 border border-emerald-500/30">
                              {stage.recommendedLevel}
                            </span>
                            <div className="flex items-center gap-0.5">
                              {[1, 2, 3].map((s) => (
                                <Star
                                  key={s}
                                  className={`w-4 h-4 ${
                                    (record?.stars ?? 0) >= s
                                      ? 'fill-amber-400 text-amber-400'
                                      : 'text-slate-600'
                                  }`}
                                />
                              ))}
                            </div>
                          </div>
                          <div className="font-bold text-base text-white group-hover:text-emerald-300 transition-colors flex items-center gap-1.5">
                            {stage.enemy.isBoss && <Swords className="w-4 h-4 text-rose-400 shrink-0" />}
                            {stage.title}
                          </div>
                          <p className="text-xs text-slate-400">{stage.subtitle}</p>
                        </div>

                        <div className="flex items-center justify-between text-xs pt-2 border-t border-slate-700/70">
                          <span className="text-slate-400">
                            {record
                              ? `正解率 ${record.bestAccuracy}% ／ 最大${record.bestMaxChain}連続`
                              : `相手：${stage.enemy.name}（HP ${stage.enemy.maxHp}）`}
                          </span>
                          <span className="inline-flex items-center gap-1 font-bold text-emerald-400">
                            スタート <Play className="w-3.5 h-3.5 fill-current" />
                          </span>
                        </div>
                      </button>
                    );
                  })}
                </div>
              ) : (
                <div className="px-5 py-4 flex items-center gap-2 text-sm text-slate-400">
                  <Lock className="w-4 h-4 text-slate-500" />
                  <span>こんどのアップデートで 追加予定だよ！おたのしみに！</span>
                </div>
              )}
            </section>
          ))}
        </div>
      </main>
    </div>
  );
};
