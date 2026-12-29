import React from 'react';
import { BookOpen, Clock, Play, Sparkles, Volume2, VolumeX } from 'lucide-react';
import { GameSettings } from '../types/game';
import { CharacterPortrait } from './CharacterPortrait';
import { sound } from '../utils/sound';

interface TitleScreenProps {
  settings: GameSettings;
  hasProgress: boolean;
  onStart: () => void;
  onOpenReview: () => void;
  onToggleSetting: (key: keyof GameSettings) => void;
}

export const TitleScreen: React.FC<TitleScreenProps> = ({
  settings,
  hasProgress,
  onStart,
  onOpenReview,
  onToggleSetting,
}) => {
  return (
    <div
      className="min-h-screen flex flex-col items-center justify-center px-4 py-8 bg-slate-950 bg-cover bg-center relative overflow-hidden"
      style={{ backgroundImage: `url('${import.meta.env.BASE_URL}assets/bg_classroom.png')` }}
    >
      {/* 暗めオーバーレイ */}
      <div className="absolute inset-0 bg-slate-950/65 backdrop-blur-[1.5px] pointer-events-none" />

      <div className="relative z-10 w-full max-w-3xl text-center space-y-6">
        <div className="inline-flex items-center gap-2 px-4 py-1.5 rounded-full bg-emerald-950/90 border border-emerald-400/50 text-emerald-200 text-xs sm:text-sm font-bold shadow">
          <Sparkles className="w-4 h-4 text-amber-300" />
          小学校のふしぎな教室 × 魔法の算数クイズバトル
        </div>

        {/* 黒板風タイトルボード */}
        <div className="rounded-3xl bg-emerald-950/90 border-4 border-amber-800/90 px-5 py-6 shadow-2xl space-y-2">
          <h1 className="text-3xl sm:text-5xl font-extrabold tracking-tight text-transparent bg-clip-text bg-gradient-to-r from-amber-200 via-white to-emerald-200 drop-shadow">
            遅達学園のふしぎな算数教室
          </h1>
          <p className="text-sm sm:text-base text-emerald-100/90 font-semibold">
            ～ 妖夢先生の黒板授業＆霊夢・魔理沙の大冒険 ～
          </p>
        </div>

        {/* キャラクター3人並び */}
        <div className="flex items-end justify-center gap-2 sm:gap-6 py-1">
          <div className="flex flex-col items-center">
            <CharacterPortrait character="reimu" expression="happy" size="md" />
            <span className="mt-1 text-xs font-bold px-2.5 py-0.5 rounded-full bg-rose-950/90 border border-rose-400/50 text-rose-100">
              生徒：霊夢
            </span>
          </div>
          <div className="flex flex-col items-center -translate-y-2">
            <CharacterPortrait character="youmu" expression="happy" size="lg" />
            <span className="mt-1 text-xs font-bold px-3 py-0.5 rounded-full bg-teal-950/90 border border-teal-400/50 text-teal-100">
              先生：妖夢先生
            </span>
          </div>
          <div className="flex flex-col items-center">
            <CharacterPortrait character="marisa" expression="happy" size="md" />
            <span className="mt-1 text-xs font-bold px-2.5 py-0.5 rounded-full bg-amber-950/90 border border-amber-400/50 text-amber-100">
              生徒：魔理沙
            </span>
          </div>
        </div>

        {/* メインアクション */}
        <div className="flex flex-col sm:flex-row items-center justify-center gap-3 pt-1">
          <button
            onClick={() => {
              sound.playClick();
              onStart();
            }}
            className="w-full sm:w-auto inline-flex items-center justify-center gap-2.5 px-8 py-4 rounded-2xl bg-gradient-to-r from-emerald-500 to-teal-600 hover:from-emerald-400 hover:to-teal-500 text-white font-extrabold text-lg shadow-xl shadow-emerald-950/60 transition-all hover:scale-[1.02] active:scale-[0.98]"
          >
            <Play className="w-5 h-5 fill-current" />
            {hasProgress ? '授業をつづける' : '授業をはじめる'}
          </button>

          <button
            onClick={() => {
              sound.playClick();
              onOpenReview();
            }}
            className="w-full sm:w-auto inline-flex items-center justify-center gap-2 px-6 py-4 rounded-2xl bg-slate-900/90 hover:bg-slate-800 border border-slate-600 text-slate-100 font-bold text-base transition-colors"
          >
            <BookOpen className="w-5 h-5 text-amber-300" />
            復習ノート
          </button>
        </div>

        {/* 設定トグル */}
        <div className="flex flex-wrap items-center justify-center gap-3 pt-1">
          <button
            onClick={() => {
              sound.playClick();
              onToggleSetting('relaxedMode');
            }}
            className={`inline-flex items-center gap-2 px-4 py-2 rounded-xl text-xs font-semibold border transition-colors ${
              settings.relaxedMode
                ? 'bg-emerald-950/80 border-emerald-400/60 text-emerald-100'
                : 'bg-slate-900/80 border-slate-700 text-slate-200'
            }`}
          >
            <Clock className="w-4 h-4" />
            じっくりモード（時間なし）：{settings.relaxedMode ? 'ON' : 'OFF（45秒）'}
          </button>

          <button
            onClick={() => onToggleSetting('soundEnabled')}
            className={`inline-flex items-center gap-2 px-4 py-2 rounded-xl text-xs font-semibold border transition-colors ${
              settings.soundEnabled
                ? 'bg-slate-900/80 border-slate-700 text-slate-200'
                : 'bg-slate-900/50 border-slate-800 text-slate-500'
            }`}
          >
            {settings.soundEnabled ? <Volume2 className="w-4 h-4 text-emerald-400" /> : <VolumeX className="w-4 h-4" />}
            効果音：{settings.soundEnabled ? 'ON' : 'OFF'}
          </button>
        </div>

        {/* クレジット */}
        <footer className="pt-3 text-xs text-slate-300">
          <p className="inline-block px-3.5 py-1 rounded-full bg-slate-950/70 border border-slate-700/80">
            立ち絵 : くまの巣式 様
          </p>
        </footer>
      </div>
    </div>
  );
};
