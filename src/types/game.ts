export type CharacterId = 'youmu' | 'reimu' | 'marisa';

export type Expression = 'normal' | 'happy' | 'surprised' | 'troubled' | 'serious';

export type PanelColor = 'yellow' | 'red' | 'blue' | 'multi';

export type ScreenType =
  | 'title'
  | 'map'
  | 'story'
  | 'lecture'
  | 'battle'
  | 'result'
  | 'review';

export interface LectureSlide {
  heading: string;
  youmuText: string;
  youmuExpression: Expression;
  boardTitle: string;
  boardPoints: string[];
  example?: {
    problem: string;
    solutionSteps: string[];
    answer: string;
  };
  studentReaction?: {
    character: 'reimu' | 'marisa';
    expression: Expression;
    text: string;
  };
  diagramId?: string;
}

export interface StageLecture {
  stageId: string;
  title: string;
  background: 'hakugyokurou' | 'forest';
  slides: LectureSlide[];
}

export interface StoryLine {
  speaker: CharacterId | 'narrator';
  speakerName: string;
  expression?: Expression;
  text: string;
  leftChar?: { id: CharacterId; expression: Expression };
  rightChar?: { id: CharacterId; expression: Expression };
  centerChar?: { id: CharacterId; expression: Expression };
  background?: 'hakugyokurou' | 'forest' | 'shrine' | 'exam';
}

export interface MathQuestion {
  id: string;
  chapterId: string;
  stageId: string;
  category: string;
  panelColor: PanelColor;
  difficulty: 1 | 2 | 3;
  prompt: string;
  diagramId?: string;
  choices: [string, string, string, string];
  answerIndex: 0 | 1 | 2 | 3;
  hint: string;
  explanation: {
    steps: string[];
    youmuComment: string;
  };
}

export interface EnemyConfig {
  id: string;
  name: string;
  title: string;
  maxHp: number;
  attack: number;
  attackInterval: number;
  spriteType: 'ghost' | 'golem' | 'book' | 'boss_sword' | 'boss_crystal';
  isBoss?: boolean;
}

export interface StageConfig {
  id: string;
  chapterId: string;
  order: number;
  title: string;
  subtitle: string;
  enemy: EnemyConfig;
  introStoryId: string;
  outroStoryId: string;
  questionIds: string[];
  recommendedLevel: string;
}

export interface ChapterConfig {
  id: string;
  number: number;
  title: string;
  subtitle: string;
  themeColor: string;
  examFocus: string;
  available: boolean;
  stages: StageConfig[];
}

export interface StageClearRecord {
  stageId: string;
  stars: number; // 1..3
  bestAccuracy: number; // 0..100
  bestMaxChain: number;
  clearedAt: string;
}

export interface QuestionHistoryItem {
  questionId: string;
  attempts: number;
  correctCount: number;
  lastCorrect: boolean;
  lastAnsweredAt: string;
}

export interface GameSettings {
  relaxedMode: boolean; // true = 制限時間なし（じっくりモード）
  soundEnabled: boolean;
}

export interface SaveData {
  clearedStages: Record<string, StageClearRecord>;
  questionHistory: Record<string, QuestionHistoryItem>;
  settings: GameSettings;
}

export interface BattleResult {
  stageId: string;
  won: boolean;
  correctCount: number;
  totalAnswered: number;
  maxChain: number;
  remainingHp: number;
  maxHp: number;
  stars: number;
  wrongQuestionIds: string[];
}
