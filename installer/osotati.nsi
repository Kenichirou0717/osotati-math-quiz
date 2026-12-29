!include "MUI2.nsh"

Unicode True
SetCompressor /SOLID lzma

; オンラインインストーラー（常に GitHub Releases から最新のゲーム本体を取得）
; インストール元が変わらない限り、このインストーラー自体を作り直す必要はありません。
Name "遅達学園のふしぎな算数教室"
OutFile "OsotatiMathSetup.exe"
InstallDir "$LOCALAPPDATA\OsotatiMathQuiz"
RequestExecutionLevel user

!define MUI_ABORTWARNING
!define MUI_FINISHPAGE_RUN "$INSTDIR\OsotatiMathQuiz.exe"
!define MUI_FINISHPAGE_RUN_TEXT "いますぐゲームを起動する"

!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH

!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES

!insertmacro MUI_LANGUAGE "Japanese"

Section "最新版のダウンロードとインストール" SecMain
  InitPluginsDir
  SetOutPath "$PLUGINSDIR"
  File "download_latest.ps1"

  SetOutPath "$INSTDIR"
  DetailPrint "GitHub から最新バージョンをダウンロードしています..."
  nsExec::ExecToLog 'powershell.exe -NoProfile -ExecutionPolicy Bypass -File "$PLUGINSDIR\download_latest.ps1" -InstallDir "$INSTDIR"'
  Pop $0
  IntCmp $0 0 install_ok
    MessageBox MB_ICONSTOP|MB_OK "GitHub からの最新版のダウンロードに失敗しました。インターネット接続をご確認のうえ、もう一度お試しください。"
    Abort

  install_ok:
  CreateDirectory "$SMPROGRAMS\遅達学園のふしぎな算数教室"
  CreateShortCut "$SMPROGRAMS\遅達学園のふしぎな算数教室\遅達学園のふしぎな算数教室.lnk" "$INSTDIR\OsotatiMathQuiz.exe"
  CreateShortCut "$SMPROGRAMS\遅達学園のふしぎな算数教室\アンインストール.lnk" "$INSTDIR\Uninstall.exe"
  CreateShortCut "$DESKTOP\遅達学園のふしぎな算数教室.lnk" "$INSTDIR\OsotatiMathQuiz.exe"

  WriteUninstaller "$INSTDIR\Uninstall.exe"
SectionEnd

Section "Uninstall"
  Delete "$DESKTOP\遅達学園のふしぎな算数教室.lnk"
  RMDir /r "$SMPROGRAMS\遅達学園のふしぎな算数教室"
  RMDir /r "$INSTDIR"
SectionEnd
