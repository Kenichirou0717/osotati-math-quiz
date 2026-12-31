<#
.SYNOPSIS
    YMM4 with AI (Invoke-Ymm4.ps1) を使って、スクリプトから音声(WAV)を自動生成するツール。
    台本ファイル（@キャラ:セリフ）からの連番一括生成と、単発セリフ生成の両方に対応します。

.EXAMPLE
    # 台本ファイルから連番(1.wav, 2.wav, ...)で一括生成
    pwsh -File scripts\generate_voices_ymm4.ps1 -Ymm4Directory "C:\Apps\YukkuriMovieMaker4" -ScriptFile "dialogues.txt" -OutputDir "unity_osotati\Assets\Resources\Audio\Voices"

.EXAMPLE
    # 1セリフだけ単発生成
    pwsh -File scripts\generate_voices_ymm4.ps1 -Ymm4Directory "C:\Apps\YukkuriMovieMaker4" -Character "妖夢" -Text "はーい、みんな席についてー！" -OutputFile "test.wav"
#>
param(
    [string]$Ymm4Directory = 'C:\Users\kenis\Downloads\YukkuriMovieMaker_v4',

    [int]$ProcessId = 0,

    # 一括生成用（@キャラ:セリフ 形式）
    [string]$ScriptFile = "",
    [string]$OutputDir = "",
    [int]$StartIndex = 1,

    # 単発生成用
    [string]$Character = "",
    [string]$Text = "",
    [string]$OutputFile = "",

    # 音声出力設定
    [int]$SampleRate = 44100,
    [int]$Channels = 1,
    [int]$WorkLayer = 99,
    [ValidateSet('wav', 'mp3')]
    [string]$Format = 'wav'
)

$ErrorActionPreference = 'Stop'

$invokeScript = Join-Path $Ymm4Directory 'user\plugin\Ymm4WithAI\Invoke-Ymm4.ps1'
if (-not (Test-Path -LiteralPath $invokeScript)) {
    throw "Invoke-Ymm4.ps1 が見つかりません: $invokeScript`nYMM4 に YMM4-with-AI プラグインが導入されているか確認してください。"
}

$ymmArgs = @{ Ymm4Directory = $Ymm4Directory }
if ($ProcessId -gt 0) {
    $ymmArgs['ProcessId'] = $ProcessId
}

function Invoke-Ymm4Json {
    param(
        [string]$Command,
        [hashtable]$Extra = @{}
    )
    $allArgs = @{}
    foreach ($k in $ymmArgs.Keys) { $allArgs[$k] = $ymmArgs[$k] }
    foreach ($k in $Extra.Keys) { $allArgs[$k] = $Extra[$k] }

    $raw = & $invokeScript $Command @allArgs
    $parsed = $raw | ConvertFrom-Json
    if (-not $parsed.ok) {
        throw "YMM4 with AI コマンド '$Command' が失敗しました: $($parsed | ConvertTo-Json -Depth 5 -Compress)"
    }
    return $parsed.result
}

# 1. 接続・ウィンドウ状態チェック
Write-Host "YMM4 with AI へ接続確認中..." -ForegroundColor Cyan
$status = Invoke-Ymm4Json -Command 'status'
if (-not $status.editorWindowVisible) {
    Write-Warning "YMM4 の編集ウィンドウが最小化または非表示の可能性があります。画面に表示した状態で実行してください。"
}

# 2. YMM4 登録済み話者一覧を取得
$charResult = Invoke-Ymm4Json -Command 'characters'
$availableChars = @()
if ($charResult -is [System.Array]) {
    $availableChars = $charResult | ForEach-Object { if ($_.name) { $_.name } else { [string]$_ } }
} elseif ($charResult.characters) {
    $availableChars = $charResult.characters | ForEach-Object { if ($_.name) { $_.name } else { [string]$_ } }
}

if ($availableChars.Count -eq 0) {
    throw "YMM4 に登録されているキャラクターを取得できませんでした。'ツール → with AI 設定' で閲覧権限が許可されているか確認してください。"
}
Write-Host "登録キャラクター: $($availableChars -join ', ')" -ForegroundColor DarkGray

function Resolve-CharacterName {
    param([string]$Alias)
    $trimmed = $Alias.Trim()
    # 完全一致
    $exact = $availableChars | Where-Object { $_ -ceq $trimmed } | Select-Object -First 1
    if ($exact) { return $exact }

    # よくある省略名・表記ゆれの部分一致
    $candidates = @($trimmed)
    switch ($trimmed) {
        '霊夢' { $candidates += @('ゆっくり霊夢', '博麗霊夢', 'れいむ') }
        '魔理沙' { $candidates += @('ゆっくり魔理沙', '霧雨魔理沙', 'まりさ') }
        '妖夢' { $candidates += @('ゆっくり妖夢', '魂魄妖夢', 'ようむ') }
        'ナレーション' { $candidates += @('ナレーター', 'ゆっくり霊夢', 'ずんだもん', '四国めたん') }
    }
    foreach ($c in $candidates) {
        $hit = $availableChars | Where-Object { $_ -like "*$c*" } | Select-Object -First 1
        if ($hit) { return $hit }
    }
    throw "キャラ名 '$trimmed' に一致する話者が YMM4 に登録されていません。登録済み一覧: $($availableChars -join ', ')"
}

function Generate-OneVoice {
    param(
        [string]$SpeakerAlias,
        [string]$Serif,
        [string]$DestPath
    )
    $charName = Resolve-CharacterName -Alias $SpeakerAlias
    $added = Invoke-Ymm4Json -Command 'add-voice' -Extra @{
        CharacterName = $charName
        Frame         = 0
        Layer         = $WorkLayer
        Text          = $Serif
    }
    $itemId = if ($added.itemId) { $added.itemId } elseif ($added.id) { $added.id } else { $added.item.id }
    if (-not $itemId) {
        throw "add-voice の応答から itemId を取得できませんでした: $($added | ConvertTo-Json -Compress)"
    }

    try {
        $exported = Invoke-Ymm4Json -Command 'export-audio' -Extra @{
            ItemId     = $itemId
            SampleRate = $SampleRate
            Channels   = $Channels
        }
        $wavPath = $exported.filePath
        if (-not $wavPath -or -not (Test-Path -LiteralPath $wavPath)) {
            throw "export-audio で WAV ファイルが生成されませんでした。'ツール → with AI 設定' で音声書き出しが許可されているか確認してください。"
        }

        $destParent = Split-Path -Parent $DestPath
        if ($destParent -and -not (Test-Path -LiteralPath $destParent)) {
            New-Item -ItemType Directory -Force -Path $destParent | Out-Null
        }

        if ($Format -eq 'mp3' -or $DestPath.ToLowerInvariant().EndsWith('.mp3')) {
            $ff = Join-Path $Ymm4Directory 'Resources\bin\x64\ffmpeg\ffmpeg.exe'
            if (-not (Test-Path -LiteralPath $ff)) {
                $ffCmd = Get-Command ffmpeg -ErrorAction SilentlyContinue
                $ff = if ($ffCmd) { $ffCmd.Source } else { $null }
            }
            if (-not $ff) { throw "MP3 変換に必要な ffmpeg.exe が見つかりませんでした。" }
            & $ff -y -loglevel error -i $wavPath -codec:a libmp3lame -qscale:a 2 $DestPath
            if ($LASTEXITCODE -ne 0 -or -not (Test-Path -LiteralPath $DestPath)) {
                throw "ffmpeg による MP3 変換に失敗しました。"
            }
        } else {
            Copy-Item -LiteralPath $wavPath -Destination $DestPath -Force
        }
    }
    finally {
        # タイムラインを汚さないよう一時アイテムを削除
        try {
            Invoke-Ymm4Json -Command 'delete' -Extra @{ ItemId = $itemId } | Out-Null
        } catch {
            Write-Warning "一時アイテム ($itemId) の削除に失敗しました: $_"
        }
    }
}

# 作業前スナップショットを保存
try {
    Invoke-Ymm4Json -Command 'snapshot' -Extra @{ Text = 'Before generate_voices_ymm4.ps1' } | Out-Null
} catch {
    Write-Warning "スナップショット保存をスキップしました: $_"
}

# 単発モード
if (-not [string]::IsNullOrWhiteSpace($Text)) {
    if ([string]::IsNullOrWhiteSpace($Character)) { throw "-Character を指定してください。" }
    if ([string]::IsNullOrWhiteSpace($OutputFile)) { $OutputFile = "voice_out.wav" }
    Write-Host "単発生成: [$Character] $Text -> $OutputFile" -ForegroundColor Green
    Generate-OneVoice -SpeakerAlias $Character -Serif $Text -DestPath $OutputFile
    Write-Host "完了: $OutputFile" -ForegroundColor Cyan
    exit 0
}

# 台本ファイル一括モード
if ([string]::IsNullOrWhiteSpace($ScriptFile)) {
    throw "-ScriptFile または -Text を指定してください。"
}
if (-not (Test-Path -LiteralPath $ScriptFile)) {
    throw "台本ファイルが見つかりません: $ScriptFile"
}
if ([string]::IsNullOrWhiteSpace($OutputDir)) {
    $OutputDir = "out_voices"
}
New-Item -ItemType Directory -Force -Path $OutputDir | Out-Null

$lines = Get-Content -LiteralPath $ScriptFile -Encoding UTF8 | Where-Object { $_.Trim() -ne '' }
$index = $StartIndex
$count = 0

foreach ($rawLine in $lines) {
    if ($rawLine -match '^@([^:：]+)[:：](.+)$') {
        $charAlias = $Matches[1].Trim()
        $serif = $Matches[2].Trim()
        $ext = if ($Format -eq 'mp3') { 'mp3' } else { 'wav' }
        $dest = Join-Path $OutputDir "$index.$ext"
        Write-Host "[$index] @$charAlias : $serif" -ForegroundColor Green
        Generate-OneVoice -SpeakerAlias $charAlias -Serif $serif -DestPath $dest
        $index++
        $count++
    } else {
        Write-Warning "スキップ（@キャラ:セリフ 形式ではない行）: $rawLine"
    }
}

Write-Host "完了！合計 $count 件の音声を $OutputDir へ生成しました。" -ForegroundColor Cyan
