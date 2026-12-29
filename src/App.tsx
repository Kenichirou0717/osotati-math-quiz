import React, { useEffect, useState } from 'react';
import { BattleResult, GameSettings, SaveData, ScreenType } from './types/game';
import { findStageById } from './data/chapters';
import { STORIES } from './data/stories';
import { LECTURES } from './data/lectures';
import {
  loadSaveData,
  recordQuestionAnswer,
  recordStageClear,
  resetSaveData,
  updateSettings,
} from './utils/storage';
import { sound } from './utils/sound';
import { TitleScreen } from './components/TitleScreen';
import { MapScreen } from './components/MapScreen';
import { StoryScreen } from './components/StoryScreen';
import { LectureScreen } from './components/LectureScreen';
import { BattleScreen } from './components/BattleScreen';
import { ResultScreen } from './components/ResultScreen';
import { ReviewScreen } from './components/ReviewScreen';

export const App: React.FC = () => {
  const [saveData, setSaveData] = useState<SaveData>(() => loadSaveData());
  const [screen, setScreen] = useState<ScreenType>('title');
  const [prevScreenBeforeReview, setPrevScreenBeforeReview] = useState<ScreenType>('title');

  const [activeStageId, setActiveStageId] = useState<string | null>(null);
  const [storyMode, setStoryMode] = useState<'intro' | 'outro'>('intro');
  const [battleSessionId, setBattleSessionId] = useState(0);
  const [lastBattleResult, setLastBattleResult] = useState<BattleResult | null>(null);

  useEffect(() => {
    sound.setEnabled(saveData.settings.soundEnabled);
  }, [saveData.settings.soundEnabled]);

  const activeStageInfo = activeStageId ? findStageById(activeStageId) : null;

  const handleToggleSetting = (key: keyof GameSettings) => {
    setSaveData((prev) => updateSettings(prev, { [key]: !prev.settings[key] }));
  };

  const handleSelectStage = (stageId: string) => {
    setActiveStageId(stageId);
    setStoryMode('intro');
    setScreen('story');
  };

  const handleRecordAnswer = (questionId: string, isCorrect: boolean) => {
    setSaveData((prev) => recordQuestionAnswer(prev, questionId, isCorrect));
  };

  const handleBattleFinish = (result: BattleResult) => {
    setLastBattleResult(result);
    if (result.won) {
      const accuracy =
        result.totalAnswered > 0
          ? Math.round((result.correctCount / result.totalAnswered) * 100)
          : 0;
      setSaveData((prev) =>
        recordStageClear(prev, {
          stageId: result.stageId,
          stars: result.stars,
          bestAccuracy: accuracy,
          bestMaxChain: result.maxChain,
          clearedAt: new Date().toISOString(),
        })
      );
      setStoryMode('outro');
      setScreen('story');
    } else {
      setScreen('result');
    }
  };

  const openReviewFrom = (from: ScreenType) => {
    setPrevScreenBeforeReview(from);
    setScreen('review');
  };

  if (screen === 'title') {
    return (
      <TitleScreen
        settings={saveData.settings}
        hasProgress={Object.keys(saveData.clearedStages).length > 0}
        onStart={() => setScreen('map')}
        onOpenReview={() => openReviewFrom('title')}
        onToggleSetting={handleToggleSetting}
      />
    );
  }

  if (screen === 'map') {
    return (
      <MapScreen
        saveData={saveData}
        onSelectStage={handleSelectStage}
        onBackTitle={() => setScreen('title')}
        onOpenReview={() => openReviewFrom('map')}
      />
    );
  }

  if (screen === 'story' && activeStageInfo) {
    const storyId =
      storyMode === 'intro'
        ? activeStageInfo.stage.introStoryId
        : activeStageInfo.stage.outroStoryId;
    const lines = STORIES[storyId] ?? [];
    return (
      <StoryScreen
        key={`${storyId}-${storyMode}`}
        lines={lines}
        stageTitle={activeStageInfo.stage.title}
        onFinish={() => {
          if (storyMode === 'intro') {
            if (LECTURES[activeStageInfo.stage.id]) {
              setScreen('lecture');
            } else {
              setBattleSessionId((n) => n + 1);
              setScreen('battle');
            }
          } else {
            setScreen('result');
          }
        }}
      />
    );
  }

  if (screen === 'lecture' && activeStageInfo) {
    const lecture = LECTURES[activeStageInfo.stage.id];
    if (lecture) {
      return (
        <LectureScreen
          key={lecture.stageId}
          lecture={lecture}
          onStartBattle={() => {
            setBattleSessionId((n) => n + 1);
            setScreen('battle');
          }}
        />
      );
    }
  }

  if (screen === 'battle' && activeStageInfo) {
    return (
      <BattleScreen
        key={`${activeStageInfo.stage.id}-${battleSessionId}`}
        stage={activeStageInfo.stage}
        relaxedMode={saveData.settings.relaxedMode}
        onRecordAnswer={handleRecordAnswer}
        onFinish={handleBattleFinish}
        onRetreat={() => setScreen('map')}
      />
    );
  }

  if (screen === 'result' && activeStageInfo && lastBattleResult) {
    return (
      <ResultScreen
        stage={activeStageInfo.stage}
        result={lastBattleResult}
        onRetry={() => {
          setBattleSessionId((n) => n + 1);
          setScreen('battle');
        }}
        onBackMap={() => setScreen('map')}
        onOpenReview={() => openReviewFrom('result')}
      />
    );
  }

  if (screen === 'review') {
    return (
      <ReviewScreen
        saveData={saveData}
        onRecordAnswer={handleRecordAnswer}
        onResetSave={() => setSaveData(resetSaveData())}
        onBack={() => setScreen(prevScreenBeforeReview)}
      />
    );
  }

  return null;
};

export default App;
