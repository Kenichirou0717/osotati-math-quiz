---
name: ymm4-voice
description: >-
  Use YMM4 with AI (Invoke-Ymm4.ps1) via PowerShell 7 (pwsh) to synthesize and
  export voice WAV files directly from dialogue scripts (@キャラ:セリフ) or single lines.
---

# YMM4 with AI 音声生成スキル

このスキルは、ローカルで起動中の **ゆっくりMovieMaker4（YMM4）＋ YMM4 with AI プラグイン** を PowerShell 7（`pwsh`）経由で操作し、台本やセリフから音声（WAV）を自動生成する手順を定義します。

## 前提条件
- ユーザーが YMM4 を起動し、編集ウィンドウを表示していること（最小化しないこと）。
- YMM4 内の **「ツール → with AI 設定」** で、以下が許可されていること：
  - 閲覧（`characters` / `status`）
  - 編集（`add-voice` / `delete`）
  - 音声書き出し（`export-audio`）
- PowerShell 7.4 以降（`pwsh`）がインストールされていること。

## 実行コマンド

### 1. 台本ファイル（`@キャラ:セリフ`）から連番一括生成
```powershell
pwsh -NoProfile -File scripts\generate_voices_ymm4.ps1 `
  -Ymm4Directory "<YMM4のインストール先フォルダ>" `
  -ScriptFile "<台本ファイルパス>" `
  -OutputDir "unity_osotati\Assets\Resources\Audio\Voices"
```

### 2. 1セリフだけ単発生成
```powershell
pwsh -NoProfile -File scripts\generate_voices_ymm4.ps1 `
  -Ymm4Directory "<YMM4のインストール先フォルダ>" `
  -Character "妖夢" `
  -Text "はーい、みんな席についてー！" `
  -OutputFile "test_youmu.wav"
```

## 注意事項
- `YMM4 with AI` は MCP ではなく名前付きパイプ通信（`Invoke-Ymm4.ps1`）を使う公式仕様のため、必ず `pwsh` から直接実行する。
- 実行前に自動でスナップショットを保存し、一時配置した `VoiceItem` は書き出し直後に削除するため、編集中のタイムラインを汚さない。
- YMM4 が複数起動している場合は `-ProcessId <PID>` を指定する。
