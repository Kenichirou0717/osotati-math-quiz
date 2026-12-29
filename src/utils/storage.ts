import { GameSettings, SaveData, StageClearRecord } from '../types/game';

const STORAGE_KEY = 'gensokyo_sanda_math_save_v1';

const DEFAULT_SAVE: SaveData = {
  clearedStages: {},
  questionHistory: {},
  settings: {
    relaxedMode: false,
    soundEnabled: true,
  },
};

export function loadSaveData(): SaveData {
  try {
    const raw = localStorage.getItem(STORAGE_KEY);
    if (!raw) return structuredClone(DEFAULT_SAVE);
    const parsed = JSON.parse(raw) as Partial<SaveData>;
    return {
      clearedStages: parsed.clearedStages ?? {},
      questionHistory: parsed.questionHistory ?? {},
      settings: {
        relaxedMode: parsed.settings?.relaxedMode ?? false,
        soundEnabled: parsed.settings?.soundEnabled ?? true,
      },
    };
  } catch {
    return structuredClone(DEFAULT_SAVE);
  }
}

export function persistSaveData(data: SaveData): void {
  try {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(data));
  } catch {
    // ignore quota errors
  }
}

export function recordQuestionAnswer(
  save: SaveData,
  questionId: string,
  isCorrect: boolean
): SaveData {
  const prev = save.questionHistory[questionId];
  const updated: SaveData = {
    ...save,
    questionHistory: {
      ...save.questionHistory,
      [questionId]: {
        questionId,
        attempts: (prev?.attempts ?? 0) + 1,
        correctCount: (prev?.correctCount ?? 0) + (isCorrect ? 1 : 0),
        lastCorrect: isCorrect,
        lastAnsweredAt: new Date().toISOString(),
      },
    },
  };
  persistSaveData(updated);
  return updated;
}

export function recordStageClear(
  save: SaveData,
  record: StageClearRecord
): SaveData {
  const prev = save.clearedStages[record.stageId];
  const merged: StageClearRecord = {
    stageId: record.stageId,
    stars: Math.max(prev?.stars ?? 0, record.stars),
    bestAccuracy: Math.max(prev?.bestAccuracy ?? 0, record.bestAccuracy),
    bestMaxChain: Math.max(prev?.bestMaxChain ?? 0, record.bestMaxChain),
    clearedAt: record.clearedAt,
  };
  const updated: SaveData = {
    ...save,
    clearedStages: {
      ...save.clearedStages,
      [record.stageId]: merged,
    },
  };
  persistSaveData(updated);
  return updated;
}

export function updateSettings(
  save: SaveData,
  patch: Partial<GameSettings>
): SaveData {
  const updated: SaveData = {
    ...save,
    settings: {
      ...save.settings,
      ...patch,
    },
  };
  persistSaveData(updated);
  return updated;
}

export function resetSaveData(): SaveData {
  const fresh = structuredClone(DEFAULT_SAVE);
  persistSaveData(fresh);
  return fresh;
}
