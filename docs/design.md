# 基本設計書：幻想郷・遅達学園 算数クイズ道場

## 1. ディレクトリ構成

```text
12_算数/
├── docs/
│   ├── requirements.md        # 要件定義書
│   └── design.md              # 基本設計書（本ファイル）
├── public/
│   └── assets/                # 将来的な立ち絵・敵画像差し替え用フォルダ
├── src/
│   ├── types/
│   │   └── game.ts            # 全ドメイン型定義（問題・ストーリー・ステージ・セーブ）
│   ├── data/
│   │   ├── chapters.ts        # 全6章のメタデータ＆ステージ定義（第1〜2章実装済み）
│   │   ├── stories.ts         # 導入・クリア後ストーリー台本
│   │   └── questions.ts       # 遅達学園レベルの算数問題データ（SVG図解対応）
│   ├── utils/
│   │   ├── sound.ts           # Web Audio API 効果音エンジン
│   │   └── storage.ts         # LocalStorage セーブ・ロード＆復習データ管理
│   ├── components/
│   │   ├── CharacterPortrait.tsx  # 妖夢・霊夢・魔理沙 SVG立ち絵（画像差し替え対応）
│   │   ├── EnemySprite.tsx        # 試練の式神・ボスSVGイラスト
│   │   ├── MathDiagram.tsx        # 問題・解説用SVG図形レンダラー
│   │   ├── ScratchpadModal.tsx    # 手書き計算メモパッド（Canvas）
│   │   ├── ExplanationModal.tsx   # 妖夢先生の途中式・ポイント解説モーダル
│   │   ├── TitleScreen.tsx        # タイトル画面
│   │   ├── MapScreen.tsx          # 章・ステージ選択マップ
│   │   ├── StoryScreen.tsx        # ノベル形式ストーリー再生画面
│   │   ├── BattleScreen.tsx       # 黒ウィズ風クイズバトル画面
│   │   ├── ResultScreen.tsx       # リザルト画面
│   │   └── ReviewScreen.tsx       # 復習ノート＆単元別成績画面
│   ├── App.tsx                # 画面遷移・グローバル状態管理
│   ├── main.tsx
│   └── index.css              # Tailwind CSS + カスタムアニメーション
├── index.html
├── package.json
├── tsconfig.json
└── vite.config.ts
```

## 2. 主要データ構造（`src/types/game.ts`）

### 2.1 パネル属性（黒ウィズ風）
- `yellow`（計算・文章題）：**霧雨魔理沙**が得意（攻撃倍率 1.5x）
- `red`（図形・空間）：**博麗霊夢**が得意（攻撃倍率 1.5x）
- `blue`（数の性質・規則性）：バランス型（2人とも 1.25x）
- `multi`（複色・応用問題）：高難度だが**2人同時連携攻撃**（大ダメージ＋チェイン+2）

### 2.2 問題スキーマ（`MathQuestion`）
- `id`: 一意ID（例: `ch1_calc_01`）
- `chapterId`: 章ID
- `category`: 単元ラベル（例: `四則混合計算`, `逆算`, `計算の工夫`, `約数と倍数`, `等差数列`, `周期算`）
- `panelColor`: `'yellow' | 'red' | 'blue' | 'multi'`
- `difficulty`: `1 | 2 | 3`（星表示＆パネル難易度）
- `prompt`: 問題文
- `diagramId?`: 問題用SVG図解ID
- `choices`: 4択配列（`[string, string, string, string]`）
- `answerIndex`: 正解インデックス（`0..3`）
- `hint`: 妖夢・魔理沙のワンポイントヒント（SSスキルやヒントボタン用）
- `explanation`: 妖夢先生の丁寧な解説（途中式ステップ配列 + まとめコメント）

### 2.3 クイズバトル状態設計
- **パーティ**：霊夢（HP共有 or 合計HP 1000）＋魔理沙、ナビゲーター：妖夢
- **チェイン**：連続正解で +1（複色パネルは +2）。ダメージ倍率 = `1 + chain * 0.15`。誤答でチェインリセット。
- **スペシャルスキル（SS）**：
  - 霊夢SS（必要正解数 2）：**「博麗の直感」** — 現在の問題の誤答選択肢を2つ消去＆パーティHPを200回復。
  - 魔理沙SS（必要正解数 3）：**「恋符『マスタースパーク計算』」** — 敵に固定300ダメージを与え、現在の問題のヒントを表示。
  - 妖夢SS（必要正解数 2）：**「人鬼『未来永劫斬』」** — 選択パネルをすべて有利パネル（または複色）に変換＆ヒント解放。
- **制限時間**：通常モード 45秒（算数の計算時間を考慮）／じっくりモード（制限時間なし）。

## 3. 画像差し替え設計（`CharacterPortrait`）
`CharacterPortrait` コンポーネントは `character`（`youmu | reimu | marisa`）と `expression`（`normal | happy | surprised | troubled | serious`）を受け取る。
オプションで `customImageUrl` を指定可能、または将来的に `public/assets/characters/{character}_{expression}.png` を配置すれば自動的に `<img>` へフォールバック切り替えできる設計とし、デフォルトでは高品質なSVGイラストを描画する。
