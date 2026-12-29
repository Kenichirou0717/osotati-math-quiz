using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace Osotati
{
    [Serializable]
    public class RemoteVersionInfo
    {
        public string version;
        public string downloadUrl;
        public string releaseNote;
        public bool isPreRelease;
    }

    [Serializable]
    internal class GhAsset
    {
        public string name;
        public string browser_download_url;
    }

    [Serializable]
    internal class GhRelease
    {
        public string tag_name;
        public string body;
        public bool draft;
        public bool prerelease;
        public GhAsset[] assets;
    }

    [Serializable]
    internal class GhReleaseListWrapper
    {
        public GhRelease[] items;
    }

    public class AutoUpdater : MonoBehaviour
    {
        public const string RepoOwner = "Kenichirou0717";
        public const string RepoName = "osotati-math-quiz";
        private const string ReleasesApiUrl = "https://api.github.com/repos/" + RepoOwner + "/" + RepoName + "/releases?per_page=15";
        private const string ReleasesPageUrl = "https://github.com/" + RepoOwner + "/" + RepoName + "/releases";
        private const string AssetFileName = "OsotatiMathQuiz-win64.zip";
        private const string SkippedPrefKey = "skipped_update_version";

        public string CurrentVersion => string.IsNullOrEmpty(Application.version) ? "1.0.0" : Application.version;

        public void CheckForUpdates(Action<RemoteVersionInfo> onUpdateAvailable)
        {
            StartCoroutine(CheckRoutine(onUpdateAvailable));
        }

        private IEnumerator CheckRoutine(Action<RemoteVersionInfo> onUpdateAvailable)
        {
            string url = $"{ReleasesApiUrl}&t={DateTimeOffset.UtcNow.ToUnixTimeSeconds()}";
            using (UnityWebRequest req = UnityWebRequest.Get(url))
            {
                req.timeout = 12;
                req.SetRequestHeader("User-Agent", "OsotatiMathQuiz-Updater");
                req.SetRequestHeader("Accept", "application/vnd.github+json");
                req.SetRequestHeader("Cache-Control", "no-cache");
                yield return req.SendWebRequest();

                if (req.result != UnityWebRequest.Result.Success)
                {
                    yield break;
                }

                GhReleaseListWrapper wrapper = null;
                try
                {
                    string wrapped = "{\"items\":" + req.downloadHandler.text + "}";
                    wrapper = JsonUtility.FromJson<GhReleaseListWrapper>(wrapped);
                }
                catch
                {
                    yield break;
                }

                if (wrapper == null || wrapper.items == null || wrapper.items.Length == 0) yield break;

                // 正式 Release を優先し、正式 Release がまだ無い場合は最新の Pre-Release を対象にする
                GhRelease target = FindBestRelease(wrapper.items, includePrerelease: false)
                                   ?? FindBestRelease(wrapper.items, includePrerelease: true);

                if (target == null) yield break;

                string cleanVer = CleanVersion(target.tag_name);
                if (string.IsNullOrEmpty(cleanVer)) yield break;
                if (!IsNewerVersion(cleanVer, CurrentVersion)) yield break;

                string skippedVer = PlayerPrefs.GetString(SkippedPrefKey, "");
                if (!string.IsNullOrEmpty(skippedVer) && !IsNewerVersion(cleanVer, skippedVer))
                {
                    // スキップ済みのバージョン以下の場合は通知しない
                    yield break;
                }

                string dlUrl = FindAssetUrl(target);
                if (string.IsNullOrEmpty(dlUrl)) yield break;

                RemoteVersionInfo info = new RemoteVersionInfo
                {
                    version = cleanVer,
                    downloadUrl = dlUrl,
                    releaseNote = string.IsNullOrWhiteSpace(target.body) ? "最新のアップデートです。" : target.body.Trim(),
                    isPreRelease = target.prerelease
                };

                onUpdateAvailable?.Invoke(info);
            }
        }

        private static GhRelease FindBestRelease(GhRelease[] releases, bool includePrerelease)
        {
            foreach (var r in releases)
            {
                if (r == null || r.draft) continue;
                if (!includePrerelease && r.prerelease) continue;
                if (string.Equals(r.tag_name, "installer", StringComparison.OrdinalIgnoreCase)) continue;
                if (!string.IsNullOrEmpty(FindAssetUrl(r))) return r;
            }
            return null;
        }

        private static string FindAssetUrl(GhRelease r)
        {
            if (r.assets == null) return null;
            foreach (var a in r.assets)
            {
                if (a != null && string.Equals(a.name, AssetFileName, StringComparison.OrdinalIgnoreCase))
                    return a.browser_download_url;
            }
            return null;
        }

        public void SkipVersion(string version)
        {
            PlayerPrefs.SetString(SkippedPrefKey, CleanVersion(version));
            PlayerPrefs.Save();
        }

        public void StartDownloadAndInstall(RemoteVersionInfo info, Action<string> onProgress, Action<string> onError)
        {
            StartCoroutine(DownloadAndInstallRoutine(info, onProgress, onError));
        }

        private IEnumerator DownloadAndInstallRoutine(RemoteVersionInfo info, Action<string> onProgress, Action<string> onError)
        {
            string workDir = Path.Combine(Path.GetTempPath(), "osotati_updater");
            try
            {
                if (Directory.Exists(workDir)) Directory.Delete(workDir, true);
                Directory.CreateDirectory(workDir);
            }
            catch
            {
                Application.OpenURL(ReleasesPageUrl);
                onError?.Invoke("GitHub のリリースページをブラウザで開きました。");
                yield break;
            }

            string zipPath = Path.Combine(workDir, AssetFileName);

            using (UnityWebRequest req = UnityWebRequest.Get(info.downloadUrl))
            {
                req.downloadHandler = new DownloadHandlerFile(zipPath);
                req.SetRequestHeader("User-Agent", "OsotatiMathQuiz-Updater");
                var op = req.SendWebRequest();
                while (!op.isDone)
                {
                    int pct = Mathf.RoundToInt(req.downloadProgress * 100f);
                    onProgress?.Invoke($"GitHub から最新版をダウンロード中... {pct}%");
                    yield return null;
                }

                if (req.result != UnityWebRequest.Result.Success || !File.Exists(zipPath))
                {
                    Application.OpenURL(ReleasesPageUrl);
                    onError?.Invoke("自動ダウンロードに失敗したため、GitHub ページを開きました。");
                    yield break;
                }
            }

            onProgress?.Invoke("最新版へ更新して再起動します...");

            try
            {
                string installDir = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
                string exePath = Path.Combine(installDir, "OsotatiMathQuiz.exe");
                int pid = Process.GetCurrentProcess().Id;

                string psScript =
                    $"try {{ Wait-Process -Id {pid} -Timeout 15 -ErrorAction SilentlyContinue }} catch {{}}; " +
                    $"Start-Sleep -Milliseconds 600; " +
                    $"Expand-Archive -Path '{zipPath}' -DestinationPath '{installDir}' -Force; " +
                    $"Remove-Item -Path '{workDir}' -Recurse -Force -ErrorAction SilentlyContinue; " +
                    $"if (Test-Path '{exePath}') {{ Start-Process -FilePath '{exePath}' }}";

                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = $"-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -Command \"{psScript}\"",
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                Process.Start(psi);
                Application.Quit();
            }
            catch
            {
                Application.OpenURL(ReleasesPageUrl);
                onError?.Invoke("更新の適用に失敗したため、GitHub ページを開きました。");
            }
        }

        private static string CleanVersion(string tag)
        {
            if (string.IsNullOrWhiteSpace(tag)) return "";
            string t = tag.Trim().TrimStart('v', 'V');
            int dash = t.IndexOf('-');
            if (dash > 0) t = t.Substring(0, dash);
            return t;
        }

        public static bool IsNewerVersion(string candidate, string baseline)
        {
            if (Version.TryParse(NormalizeVer(candidate), out Version vCand) &&
                Version.TryParse(NormalizeVer(baseline), out Version vBase))
            {
                return vCand > vBase;
            }
            return string.CompareOrdinal(candidate, baseline) > 0;
        }

        private static string NormalizeVer(string v)
        {
            v = CleanVersion(v);
            if (string.IsNullOrEmpty(v)) return "0.0.0";
            string[] parts = v.Split('.');
            if (parts.Length == 1) return $"{parts[0]}.0.0";
            if (parts.Length == 2) return $"{parts[0]}.{parts[1]}.0";
            return v;
        }
    }
}
