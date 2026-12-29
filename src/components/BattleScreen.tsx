import React, { useEffect, useMemo, useState } from 'react';
import {
  BookOpen,
  Clock,
  Flame,
  Heart,
  Lightbulb,
  PenTool,
  ShieldAlert,
  Sparkles,
  Swords,
  Zap,
} from 'lucide-react';
import { BattleResult, MathQuestion, PanelColor, StageConfig } from '../types/game';
import { QUESTION_MAP } from '../data/questions';
import { CharacterPortrait } from './CharacterPortrait';
import { EnemySprite } from './EnemySprite';
import { MathDiagram } from './MathDiagram';
import { ScratchpadModal } from './ScratchpadModal';
import { ExplanationModal } from './ExplanationModal';
import { sound } from '../utils/sound';

interface BattleScreenProps {
  stage: StageConfig;
  relaxedMode: boolean;
  onRecordAnswer: (questionId: string, isCorrect: boolean) => void;
  onFinish: (result: BattleResult) => void;
  onRetreat: () => void;
}

interface PanelChoice {
  question: MathQuestion;
  overrideColor?: PanelColor;
}

const MAX_PARTY_HP = 1000;
const TIME_LIMIT_SEC = 45;

const PANEL_STYLES: Record<
  PanelColor,
  { bg: string; border: string; label: string; bonus: string }
> = {
  yellow: {
    bg: 'from-amber-500/25 to-yellow-600/20 hover:from-amber-500/40 hover:to-yellow-500/30',
    border: 'border-amber-400/70',
    label: 'きいろパネル（魔理沙 とくい）',
    bonus: '魔理沙 1.5倍',
  },
  red: {
    bg: 'from-rose-500/25 to-red-600/20 hover:from-rose-500/40 hover:to-red-500/30',
    border: 'border-rose-400/70',
    label: 'あかパネル（霊夢 とくい）',
    bonus: '霊夢 1.5倍',
  },
  blue: {
    bg: 'from-sky-500/25 to-blue-600/20 hover:from-sky-500/40 hover:to-blue-500/30',
    border: 'border-sky-400/70',
    label: 'あおパネル（バランス）',
    bonus: '2人 1.25倍',
  },
  multi: {
    bg: 'from-rose-500/30 via-amber-500/30 to-sky-500/30 hover:brightness-125',
    border: 'border-amber-300',
    label: 'にじ色パネル（2人攻撃！）',
    bonus: '大ダメージ＋Chain+2',
  },
};

function pickPanels(stageQuestionIds: string[], usedIds: Set<string>): PanelChoice[] {
  const pool = stageQuestionIds
    .map((id) => QUESTION_MAP[id])
    .filter((q): q is MathQuestion => Boolean(q));

  const unused = pool.filter((q) => !usedIds.has(q.id));
  const source = unused.length >= 3 ? [...unused] : [...pool];

  // シャッフルして3枚選ぶ
  for (let i = source.length - 1; i > 0; i--) {
    const j = Math.floor(Math.random() * (i + 1));
    [source[i], source[j]] = [source[j], source[i]];
  }
  return source.slice(0, 3).map((q) => ({ question: q }));
}

export const BattleScreen: React.FC<BattleScreenProps> = ({
  stage,
  relaxedMode,
  onRecordAnswer,
  onFinish,
  onRetreat,
}) => {
  const [phase, setPhase] = useState<'panel' | 'question' | 'feedback'>('panel');
  const [enemyHp, setEnemyHp] = useState(stage.enemy.maxHp);
  const [partyHp, setPartyHp] = useState(MAX_PARTY_HP);
  const [enemyCountdown, setEnemyCountdown] = useState(stage.enemy.attackInterval);

  const [chain, setChain] = useState(0);
  const [maxChain, setMaxChain] = useState(0);
  const [correctCount, setCorrectCount] = useState(0);
  const [totalAnswered, setTotalAnswered] = useState(0);
  const [wrongIds, setWrongIds] = useState<string[]>([]);

  // SSスキルチャージ
  const [reimuCharge, setReimuCharge] = useState(0);
  const [marisaCharge, setMarisaCharge] = useState(0);
  const [youmuCharge, setYoumuCharge] = useState(0);

  // パネル・問題管理
  const [usedIds, setUsedIds] = useState<Set<string>>(() => new Set());
  const [panels, setPanels] = useState<PanelChoice[]>(() => pickPanels(stage.questionIds, new Set()));
  const [activePanel, setActivePanel] = useState<PanelChoice | null>(null);

  // 問題中状態
  const [timeLeft, setTimeLeft] = useState(TIME_LIMIT_SEC);
  const [eliminatedChoices, setEliminatedChoices] = useState<number[]>([]);
  const [showHint, setShowHint] = useState(false);
  const [scratchpadOpen, setScratchpadOpen] = useState(false);

  // フィードバック・演出
  const [battleLog, setBattleLog] = useState<string>(
    `黒板から「${stage.enemy.name}」があらわれた！パネルを選んで算数クイズに答えよう！`
  );
  const [enemyHitFlash, setEnemyHitFlash] = useState(false);
  const [damagePopup, setDamagePopup] = useState<{ value: string; color: string } | null>(null);
  const [lastAnswerInfo, setLastAnswerInfo] = useState<{
    question: MathQuestion;
    selectedIndex: number | null;
    isCorrect: boolean;
  } | null>(null);
  const [showExplanation, setShowExplanation] = useState(false);

  const activeColor: PanelColor = useMemo(() => {
    if (!activePanel) return 'yellow';
    return activePanel.overrideColor ?? activePanel.question.panelColor;
  }, [activePanel]);

  // タイマー（問題中かつメモ帳や解説が閉じている間のみカウント）
  useEffect(() => {
    if (phase !== 'question' || relaxedMode || scratchpadOpen || showExplanation) return;
    if (timeLeft <= 0) {
      handleSubmitAnswer(null);
      return;
    }
    const timer = window.setTimeout(() => setTimeLeft((t) => t - 1), 1000);
    return () => window.clearTimeout(timer);
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [phase, relaxedMode, scratchpadOpen, showExplanation, timeLeft]);

  const triggerDamagePopup = (value: string, color: string) => {
    setDamagePopup({ value, color });
    window.setTimeout(() => setDamagePopup(null), 950);
  };

  const finalizeBattle = (
    won: boolean,
    nextCorrect: number,
    nextTotal: number,
    nextMaxChain: number,
    nextPartyHp: number,
    nextWrongIds: string[]
  ) => {
    if (won) sound.playVictory();
    const accuracy = nextTotal > 0 ? Math.round((nextCorrect / nextTotal) * 100) : 0;
    let stars = 0;
    if (won) {
      stars = 1;
      if (accuracy >= 80) stars = 2;
      if (nextWrongIds.length === 0 && nextPartyHp >= MAX_PARTY_HP * 0.5) stars = 3;
    }
    onFinish({
      stageId: stage.id,
      won,
      correctCount: nextCorrect,
      totalAnswered: nextTotal,
      maxChain: nextMaxChain,
      remainingHp: Math.max(0, nextPartyHp),
      maxHp: MAX_PARTY_HP,
      stars,
      wrongQuestionIds: nextWrongIds,
    });
  };

  const handleSelectPanel = (choice: PanelChoice) => {
    sound.playPanelSelect();
    setActivePanel(choice);
    setTimeLeft(TIME_LIMIT_SEC);
    setEliminatedChoices([]);
    setShowHint(false);
    setPhase('question');
  };

  const handleSubmitAnswer = (selectedIndex: number | null) => {
    if (!activePanel || phase !== 'question') return;
    const q = activePanel.question;
    const isCorrect = selectedIndex === q.answerIndex;

    onRecordAnswer(q.id, isCorrect);

    const nextUsed = new Set(usedIds);
    nextUsed.add(q.id);
    setUsedIds(nextUsed);

    const nextTotal = totalAnswered + 1;
    setTotalAnswered(nextTotal);

    setLastAnswerInfo({ question: q, selectedIndex, isCorrect });

    if (isCorrect) {
      sound.playCorrect();
      window.setTimeout(() => sound.playAttack(), 140);

      const nextCorrect = correctCount + 1;
      const chainAdd = activeColor === 'multi' ? 2 : 1;
      const nextChain = chain + chainAdd;
      const nextMaxChain = Math.max(maxChain, nextChain);

      setCorrectCount(nextCorrect);
      setChain(nextChain);
      setMaxChain(nextMaxChain);

      // チャージ増加
      setReimuCharge((c) => Math.min(2, c + 1));
      setMarisaCharge((c) => Math.min(3, c + 1));
      setYoumuCharge((c) => Math.min(2, c + 1));

      // ダメージ計算（黒ウィズ風）
      const baseDmg = 130 + q.difficulty * 25;
      const colorMult =
        activeColor === 'multi' ? 1.75 : activeColor === 'blue' ? 1.25 : 1.45;
      const chainMult = 1 + nextChain * 0.15;
      const speedBonus = !relaxedMode && timeLeft >= 25 ? 1.15 : 1.0;
      const totalDmg = Math.round(baseDmg * colorMult * chainMult * speedBonus);

      const nextEnemyHp = Math.max(0, enemyHp - totalDmg);
      setEnemyHp(nextEnemyHp);
      setEnemyHitFlash(true);
      window.setTimeout(() => setEnemyHitFlash(false), 450);
      triggerDamagePopup(`-${totalDmg}`, 'text-amber-300');

      const attackerText =
        activeColor === 'multi'
          ? '霊夢＆魔理沙の2人攻撃！'
          : activeColor === 'red'
          ? '霊夢の魔法アタック！'
          : activeColor === 'yellow'
          ? '魔理沙のスターアタック！'
          : '2人のどうじ攻撃！';

      setBattleLog(`正解！${attackerText} ${stage.enemy.name}に ${totalDmg} ダメージ！（${nextChain} 連続）`);

      if (nextEnemyHp <= 0) {
        setPhase('feedback');
        window.setTimeout(() => {
          finalizeBattle(true, nextCorrect, nextTotal, nextMaxChain, partyHp, wrongIds);
        }, 700);
        return;
      }

      // 敵ターン処理
      const nextCd = enemyCountdown - 1;
      if (nextCd <= 0) {
        const nextPartyHp = Math.max(0, partyHp - stage.enemy.attack);
        setPartyHp(nextPartyHp);
        setEnemyCountdown(stage.enemy.attackInterval);
        setBattleLog(
          `正解で ${totalDmg} ダメージ！でもモンスターの攻撃で ${stage.enemy.attack} ダメージをうけた！`
        );
        if (nextPartyHp <= 0) {
          setPhase('feedback');
          window.setTimeout(() => {
            finalizeBattle(false, nextCorrect, nextTotal, nextMaxChain, 0, wrongIds);
          }, 700);
          return;
        }
      } else {
        setEnemyCountdown(nextCd);
      }

      setPhase('feedback');
    } else {
      sound.playWrong();
      setChain(0);
      const nextWrongIds = wrongIds.includes(q.id) ? wrongIds : [...wrongIds, q.id];
      setWrongIds(nextWrongIds);

      const dmgTaken = stage.enemy.attack;
      const nextPartyHp = Math.max(0, partyHp - dmgTaken);
      setPartyHp(nextPartyHp);
      setEnemyCountdown(stage.enemy.attackInterval);
      triggerDamagePopup(`-${dmgTaken}`, 'text-rose-400');
      setBattleLog(
        selectedIndex === null
          ? `時間切れ…！連続がとぎれて、${dmgTaken} ダメージをうけた！`
          : `ざんねん…！連続がとぎれて、${dmgTaken} ダメージをうけた！`
      );
      setPhase('feedback');
      setShowExplanation(true);

      if (nextPartyHp <= 0) {
        // 解説を閉じたタイミングで敗北リザルトへ遷移する
      }
    }
  };

  const handleNextTurn = () => {
    setShowExplanation(false);
    if (partyHp <= 0) {
      finalizeBattle(false, correctCount, totalAnswered, maxChain, 0, wrongIds);
      return;
    }
    if (enemyHp <= 0) {
      finalizeBattle(true, correctCount, totalAnswered, maxChain, partyHp, wrongIds);
      return;
    }
    setPanels(pickPanels(stage.questionIds, usedIds));
    setActivePanel(null);
    setPhase('panel');
  };

  // スペシャルスキル発動
  const handleReimuSkill = () => {
    if (reimuCharge < 2) return;
    sound.playSkill();
    setReimuCharge(0);
    const healed = Math.min(MAX_PARTY_HP, partyHp + 220);
    setPartyHp(healed);

    if (phase === 'question' && activePanel) {
      const wrongIndices = [0, 1, 2, 3].filter((i) => i !== activePanel.question.answerIndex);
      for (let i = wrongIndices.length - 1; i > 0; i--) {
        const j = Math.floor(Math.random() * (i + 1));
        [wrongIndices[i], wrongIndices[j]] = [wrongIndices[j], wrongIndices[i]];
      }
      setEliminatedChoices(wrongIndices.slice(0, 2));
      setBattleLog('霊夢の秘密ワザ発動！間違いを2つ消して、HPを220回復した！');
    } else {
      setBattleLog('霊夢の秘密ワザ発動！みんなのHPを220回復した！');
    }
  };

  const handleMarisaSkill = () => {
    if (marisaCharge < 3) return;
    sound.playSkill();
    setMarisaCharge(0);
    const skillDmg = 260;
    const nextEnemyHp = Math.max(0, enemyHp - skillDmg);
    setEnemyHp(nextEnemyHp);
    setEnemyHitFlash(true);
    window.setTimeout(() => setEnemyHitFlash(false), 450);
    triggerDamagePopup(`-${skillDmg}!!`, 'text-yellow-300');
    if (phase === 'question') setShowHint(true);
    setBattleLog(`魔理沙の秘密ワザ発動！モンスターに ${skillDmg} ダメージ＆ヒントが出た！`);

    if (nextEnemyHp <= 0) {
      window.setTimeout(() => {
        finalizeBattle(true, correctCount, totalAnswered, maxChain, partyHp, wrongIds);
      }, 650);
    }
  };

  const handleYoumuSkill = () => {
    if (youmuCharge < 2) return;
    sound.playSkill();
    setYoumuCharge(0);
    if (phase === 'panel') {
      setPanels((prev) => prev.map((p) => ({ ...p, overrideColor: 'multi' })));
      setBattleLog('妖夢先生の黒板魔法発動！全部のパネルが「にじ色パネル」になった！');
    } else if (phase === 'question') {
      setShowHint(true);
      setTimeLeft(TIME_LIMIT_SEC);
      setBattleLog('妖夢先生のアドバイス発動！ヒントが出て、残り時間がまんたんになった！');
    }
  };

  const enemyHpPct = Math.max(0, Math.round((enemyHp / stage.enemy.maxHp) * 100));
  const partyHpPct = Math.max(0, Math.round((partyHp / MAX_PARTY_HP) * 100));
  const battleBg = `${import.meta.env.BASE_URL}assets/bg_classroom.png`;

  return (
    <div
      className="min-h-screen bg-slate-950 bg-cover bg-center text-slate-100 flex flex-col relative"
      style={{ backgroundImage: `url('${battleBg}')` }}
    >
      <div className="absolute inset-0 bg-slate-950/75 backdrop-blur-[1px] pointer-events-none" />
      <div className="relative z-10 flex flex-col flex-1">
      {/* 上部ステータスバー */}
      <header className="px-3 sm:px-5 py-2.5 bg-slate-900/90 border-b border-slate-800 flex items-center justify-between gap-2 flex-wrap">
        <div className="flex items-center gap-2">
          <button
            onClick={() => {
              sound.playClick();
              onRetreat();
            }}
            className="text-xs px-2.5 py-1 rounded-lg bg-slate-800 hover:bg-slate-700 border border-slate-700 text-slate-300"
          >
            戻る
          </button>
          <span className="font-bold text-xs sm:text-sm text-emerald-300 truncate max-w-[180px] sm:max-w-none">
            {stage.title}
          </span>
        </div>

        <div className="flex items-center gap-2">
          <div className="flex items-center gap-1 px-2.5 py-1 rounded-full bg-amber-950/70 border border-amber-500/40 text-amber-300 text-xs font-extrabold">
            <Flame className="w-3.5 h-3.5 fill-amber-400" />
            {chain} CHAIN
          </div>
          <button
            onClick={() => {
              sound.playClick();
              setScratchpadOpen(true);
            }}
            className="inline-flex items-center gap-1.5 px-3 py-1.5 rounded-xl bg-emerald-700/80 hover:bg-emerald-600 text-white text-xs font-bold shadow"
          >
            <PenTool className="w-3.5 h-3.5" /> 計算メモ
          </button>
        </div>
      </header>

      {/* メインエリア */}
      <main className="flex-1 max-w-4xl w-full mx-auto px-3 sm:px-5 py-3 flex flex-col justify-between gap-3">
        {/* 敵エリア */}
        <section className="relative rounded-2xl bg-slate-900/80 border border-slate-800 p-3 sm:p-4 flex flex-col sm:flex-row items-center justify-between gap-3 overflow-hidden">
          <div className="flex items-center gap-4">
            <div className="relative">
              <EnemySprite spriteType={stage.enemy.spriteType} hitFlash={enemyHitFlash} className="w-24 h-24 sm:w-28 sm:h-28" />
              {damagePopup && (
                <div
                  className={`absolute inset-x-0 top-2 text-center font-black text-2xl sm:text-3xl drop-shadow animate-pop-damage pointer-events-none ${damagePopup.color}`}
                >
                  {damagePopup.value}
                </div>
              )}
            </div>
            <div className="space-y-1">
              <div className="text-xs text-slate-400 font-semibold">{stage.enemy.title}</div>
              <div className="font-extrabold text-base sm:text-lg text-white flex items-center gap-1.5">
                {stage.enemy.isBoss && <Swords className="w-4 h-4 text-rose-400" />}
                {stage.enemy.name}
              </div>
              <div className="w-44 sm:w-56 h-3 rounded-full bg-slate-800 overflow-hidden border border-slate-700">
                <div
                  className="h-full bg-gradient-to-r from-rose-500 to-amber-400 transition-all duration-300"
                  style={{ width: `${enemyHpPct}%` }}
                />
              </div>
              <div className="text-xs text-slate-300 flex items-center gap-3">
                <span>HP {enemyHp} / {stage.enemy.maxHp}</span>
                <span className="inline-flex items-center gap-1 text-rose-300 font-bold">
                  <ShieldAlert className="w-3.5 h-3.5" /> 攻撃まで あと {enemyCountdown} 回
                </span>
              </div>
            </div>
          </div>

          {/* バトルログ吹き出し */}
          <div className="w-full sm:w-72 rounded-xl bg-slate-950/75 border border-slate-700/80 px-3.5 py-2.5 text-xs sm:text-sm text-slate-200 leading-relaxed">
            {battleLog}
          </div>
        </section>

        {/* 中央：パネル選択 OR クイズ解答 OR フィードバック */}
        <section className="flex-1 flex flex-col justify-center">
          {phase === 'panel' && (
            <div className="space-y-3">
              <div className="text-center text-sm font-bold text-amber-200">
                解く問題パネルを 1まい 選ぼう！
              </div>
              <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
                {panels.map((p, idx) => {
                  const color = p.overrideColor ?? p.question.panelColor;
                  const style = PANEL_STYLES[color];
                  return (
                    <button
                      key={`${p.question.id}-${idx}`}
                      onClick={() => handleSelectPanel(p)}
                      className={`rounded-2xl border-2 ${style.border} bg-gradient-to-br ${style.bg} p-4 text-left transition-all hover:scale-[1.02] active:scale-[0.98] shadow-lg flex flex-col justify-between gap-3`}
                    >
                      <div className="space-y-1">
                        <div className="text-[11px] font-bold text-white/85">{style.label}</div>
                        <div className="text-lg font-extrabold text-white">{p.question.category}</div>
                        <div className="text-xs text-amber-300">
                          難しさ：{'★'.repeat(p.question.difficulty)}{'☆'.repeat(3 - p.question.difficulty)}
                        </div>
                      </div>
                      <div className="text-xs font-bold px-2.5 py-1 rounded-lg bg-slate-950/60 text-emerald-200 inline-block w-fit">
                        {style.bonus}
                      </div>
                    </button>
                  );
                })}
              </div>
            </div>
          )}

          {phase === 'question' && activePanel && (
            <div className="rounded-2xl bg-slate-900/95 border border-slate-700 p-4 sm:p-5 space-y-4 shadow-xl">
              {/* 問題ヘッダー＆タイマー */}
              <div className="flex items-center justify-between gap-2 flex-wrap">
                <div className="flex items-center gap-2">
                  <span className="text-xs font-bold px-2.5 py-1 rounded-lg bg-slate-800 border border-slate-600 text-emerald-300">
                    {activePanel.question.category}
                  </span>
                  <span className="text-xs text-amber-300">
                    {'★'.repeat(activePanel.question.difficulty)}
                  </span>
                </div>

                {relaxedMode ? (
                  <span className="inline-flex items-center gap-1 text-xs font-bold px-2.5 py-1 rounded-full bg-emerald-950/70 border border-emerald-500/40 text-emerald-300">
                    <Clock className="w-3.5 h-3.5" /> じっくりモード（時間なし）
                  </span>
                ) : (
                  <div className="flex items-center gap-2">
                    <Clock className={`w-4 h-4 ${timeLeft <= 10 ? 'text-rose-400 animate-pulse' : 'text-sky-300'}`} />
                    <div className="w-28 h-2.5 rounded-full bg-slate-800 overflow-hidden">
                      <div
                        className={`h-full transition-all duration-500 ${
                          timeLeft <= 10 ? 'bg-rose-500' : 'bg-sky-400'
                        }`}
                        style={{ width: `${(timeLeft / TIME_LIMIT_SEC) * 100}%` }}
                      />
                    </div>
                    <span className="text-xs font-mono font-bold w-8 text-right">{timeLeft}s</span>
                  </div>
                )}
              </div>

              {/* 問題文 */}
              <div className="text-base sm:text-lg font-bold text-white leading-relaxed whitespace-pre-line bg-slate-950/60 p-4 rounded-xl border border-slate-800">
                {activePanel.question.prompt}
              </div>

              {/* 図解 */}
              {activePanel.question.diagramId && (
                <MathDiagram diagramId={activePanel.question.diagramId} />
              )}

              {/* ヒント表示 */}
              {showHint ? (
                <div className="flex items-start gap-2 rounded-xl bg-amber-950/40 border border-amber-500/40 px-3.5 py-2.5 text-xs sm:text-sm text-amber-100">
                  <Lightbulb className="w-4 h-4 text-amber-300 shrink-0 mt-0.5" />
                  <span>{activePanel.question.hint}</span>
                </div>
              ) : (
                <div className="flex justify-end">
                  <button
                    onClick={() => {
                      sound.playClick();
                      setShowHint(true);
                    }}
                    className="inline-flex items-center gap-1 text-xs text-amber-300 hover:text-amber-200 underline underline-offset-4"
                  >
                    <Lightbulb className="w-3.5 h-3.5" /> 妖夢先生のヒントを見る
                  </button>
                </div>
              )}

              {/* 4択ボタン */}
              <div className="grid grid-cols-2 gap-2.5 sm:gap-3">
                {activePanel.question.choices.map((choice, idx) => {
                  const eliminated = eliminatedChoices.includes(idx);
                  return (
                    <button
                      key={idx}
                      disabled={eliminated}
                      onClick={() => handleSubmitAnswer(idx)}
                      className={`px-4 py-3.5 rounded-xl border-2 text-left font-bold text-sm sm:text-base transition-all ${
                        eliminated
                          ? 'bg-slate-900/40 border-slate-800 text-slate-600 line-through cursor-not-allowed'
                          : 'bg-slate-800/90 hover:bg-emerald-900/50 border-slate-600 hover:border-emerald-400 text-white active:scale-[0.98]'
                      }`}
                    >
                      <span className="inline-block w-6 text-emerald-400 font-mono">
                        {['A', 'B', 'C', 'D'][idx]}.
                      </span>
                      {choice}
                    </button>
                  );
                })}
              </div>
            </div>
          )}

          {phase === 'feedback' && lastAnswerInfo && !showExplanation && (
            <div className="rounded-2xl bg-[#133a2b]/95 border-4 border-amber-800 p-5 text-center space-y-4 shadow-xl">
              <div className="text-xl font-extrabold text-amber-200">
                {lastAnswerInfo.isCorrect ? '正解！すごいぞー！' : 'おしい！'}
              </div>
              <p className="text-sm text-emerald-100">
                答え：<span className="font-bold text-white">{lastAnswerInfo.question.choices[lastAnswerInfo.question.answerIndex]}</span>
              </p>
              <div className="flex items-center justify-center gap-3 flex-wrap">
                <button
                  onClick={() => {
                    sound.playClick();
                    setShowExplanation(true);
                  }}
                  className="inline-flex items-center gap-1.5 px-4 py-2.5 rounded-xl bg-slate-900/90 hover:bg-slate-800 border border-emerald-500/40 text-sm font-bold text-emerald-200"
                >
                  <BookOpen className="w-4 h-4" /> 妖夢先生の説明を見る
                </button>
                <button
                  onClick={() => {
                    sound.playClick();
                    handleNextTurn();
                  }}
                  className="px-6 py-2.5 rounded-xl bg-emerald-600 hover:bg-emerald-500 text-white font-bold text-sm shadow"
                >
                  次のパネルへ進む
                </button>
              </div>
            </div>
          )}
        </section>

        {/* 下部：パーティHP＆3人のスキルカード */}
        <section className="rounded-2xl bg-slate-900/90 border border-slate-800 p-3 space-y-2.5">
          <div className="flex items-center justify-between text-xs">
            <span className="inline-flex items-center gap-1 font-bold text-emerald-300">
              <Heart className="w-3.5 h-3.5 fill-emerald-400 text-emerald-400" />
              パーティHP {partyHp} / {MAX_PARTY_HP}
            </span>
            <span className="text-slate-400">
              正解 {correctCount} / {totalAnswered} 問
            </span>
          </div>
          <div className="w-full h-2.5 rounded-full bg-slate-800 overflow-hidden">
            <div
              className={`h-full transition-all duration-300 ${
                partyHpPct > 40 ? 'bg-emerald-500' : 'bg-rose-500'
              }`}
              style={{ width: `${partyHpPct}%` }}
            />
          </div>

          <div className="grid grid-cols-3 gap-2">
            {/* 霊夢カード */}
            <button
              onClick={handleReimuSkill}
              disabled={reimuCharge < 2}
              className={`flex items-center gap-2 p-2 rounded-xl border text-left transition-all ${
                reimuCharge >= 2
                  ? 'bg-rose-950/70 border-rose-400 shadow-md shadow-rose-900/40 hover:bg-rose-900/70 cursor-pointer'
                  : 'bg-slate-950/60 border-slate-800 opacity-75 cursor-not-allowed'
              }`}
            >
              <CharacterPortrait character="reimu" expression={reimuCharge >= 2 ? 'happy' : 'normal'} size="sm" className="w-11 h-11 shrink-0" />
              <div className="min-w-0">
                <div className="text-[11px] font-extrabold text-rose-200 truncate">霊夢 ワザ</div>
                <div className="text-[10px] text-slate-300 truncate">2つ消去+回復</div>
                <div className="text-[10px] font-bold text-amber-300 flex items-center gap-0.5">
                  <Sparkles className="w-3 h-3" /> {reimuCharge >= 2 ? 'つかえる！' : `${reimuCharge}/2`}
                </div>
              </div>
            </button>

            {/* 魔理沙カード */}
            <button
              onClick={handleMarisaSkill}
              disabled={marisaCharge < 3}
              className={`flex items-center gap-2 p-2 rounded-xl border text-left transition-all ${
                marisaCharge >= 3
                  ? 'bg-amber-950/70 border-amber-400 shadow-md shadow-amber-900/40 hover:bg-amber-900/70 cursor-pointer'
                  : 'bg-slate-950/60 border-slate-800 opacity-75 cursor-not-allowed'
              }`}
            >
              <CharacterPortrait character="marisa" expression={marisaCharge >= 3 ? 'happy' : 'normal'} size="sm" className="w-11 h-11 shrink-0" />
              <div className="min-w-0">
                <div className="text-[11px] font-extrabold text-amber-200 truncate">魔理沙 ワザ</div>
                <div className="text-[10px] text-slate-300 truncate">260ダメ+ヒント</div>
                <div className="text-[10px] font-bold text-amber-300 flex items-center gap-0.5">
                  <Zap className="w-3 h-3" /> {marisaCharge >= 3 ? 'つかえる！' : `${marisaCharge}/3`}
                </div>
              </div>
            </button>

            {/* 妖夢カード */}
            <button
              onClick={handleYoumuSkill}
              disabled={youmuCharge < 2}
              className={`flex items-center gap-2 p-2 rounded-xl border text-left transition-all ${
                youmuCharge >= 2
                  ? 'bg-teal-950/70 border-teal-400 shadow-md shadow-teal-900/40 hover:bg-teal-900/70 cursor-pointer'
                  : 'bg-slate-950/60 border-slate-800 opacity-75 cursor-not-allowed'
              }`}
            >
              <CharacterPortrait character="youmu" expression={youmuCharge >= 2 ? 'serious' : 'normal'} size="sm" className="w-11 h-11 shrink-0" />
              <div className="min-w-0">
                <div className="text-[11px] font-extrabold text-teal-200 truncate">妖夢先生</div>
                <div className="text-[10px] text-slate-300 truncate">にじ色/時間回復</div>
                <div className="text-[10px] font-bold text-emerald-300 flex items-center gap-0.5">
                  <Sparkles className="w-3 h-3" /> {youmuCharge >= 2 ? 'つかえる！' : `${youmuCharge}/2`}
                </div>
              </div>
            </button>
          </div>
        </section>
      </main>

      {/* 手書き計算メモモーダル */}
      <ScratchpadModal
        open={scratchpadOpen}
        onClose={() => setScratchpadOpen(false)}
        promptSummary={activePanel?.question.prompt}
      />

      {/* 妖夢先生の解説モーダル */}
      {showExplanation && lastAnswerInfo && (
        <ExplanationModal
          question={lastAnswerInfo.question}
          selectedIndex={lastAnswerInfo.selectedIndex}
          isCorrect={lastAnswerInfo.isCorrect}
          onContinue={handleNextTurn}
          continueLabel={partyHp <= 0 ? '結果を見る' : 'つぎへ進む'}
        />
      )}
      </div>
    </div>
  );
};
