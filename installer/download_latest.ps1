param(
    [Parameter(Mandatory = $true)]
    [string]$InstallDir
)

$ErrorActionPreference = 'Stop'
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

$headers = @{
    'User-Agent' = 'OsotatiMathInstaller'
    'Accept'     = 'application/vnd.github+json'
}

$apiUrl = 'https://api.github.com/repos/Kenichirou0717/osotati-math-quiz/releases?per_page=15'
Write-Host "Checking latest release from GitHub..."
$releases = Invoke-RestMethod -Uri $apiUrl -Headers $headers

# 正式 Release を優先し、まだ無い場合は最新の Pre-Release を取得
$rel = $releases | Where-Object {
    (-not $_.draft) -and (-not $_.prerelease) -and ($_.tag_name -ne 'installer') -and
    ($_.assets | Where-Object { $_.name -eq 'OsotatiMathQuiz-win64.zip' })
} | Select-Object -First 1

if (-not $rel) {
    $rel = $releases | Where-Object {
        (-not $_.draft) -and ($_.tag_name -ne 'installer') -and
        ($_.assets | Where-Object { $_.name -eq 'OsotatiMathQuiz-win64.zip' })
    } | Select-Object -First 1
}

if (-not $rel) {
    throw "No published release with OsotatiMathQuiz-win64.zip was found."
}

$asset = $rel.assets | Where-Object { $_.name -eq 'OsotatiMathQuiz-win64.zip' } | Select-Object -First 1
Write-Host "Downloading $($rel.tag_name) ($($asset.name))..."

$zipPath = Join-Path $env:TEMP 'OsotatiMathQuiz-win64.zip'
if (Test-Path $zipPath) { Remove-Item -Force $zipPath }

Invoke-WebRequest -Uri $asset.browser_download_url -OutFile $zipPath -Headers $headers

Write-Host "Extracting to $InstallDir ..."
if (-not (Test-Path $InstallDir)) { New-Item -ItemType Directory -Force -Path $InstallDir | Out-Null }
Expand-Archive -Path $zipPath -DestinationPath $InstallDir -Force
Remove-Item -Force $zipPath -ErrorAction SilentlyContinue

Write-Host "Installation files ready!"
