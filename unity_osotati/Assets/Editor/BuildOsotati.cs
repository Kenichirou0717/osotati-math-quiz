using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Osotati.EditorTools
{
    public static class BuildOsotati
    {
        public static void BuildWindows64()
        {
            // メインシーンを生成して保存
            string scenesDir = "Assets/Scenes";
            if (!Directory.Exists(scenesDir)) Directory.CreateDirectory(scenesDir);
            string scenePath = Path.Combine(scenesDir, "MainClassroom.unity");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject root = new GameObject("OsotatiGameRoot");
            root.AddComponent<OsotatiGameManager>();
            EditorSceneManager.SaveScene(scene, scenePath);

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(scenePath, true)
            };

            PlayerSettings.companyName = "OsotatiGakuen";
            PlayerSettings.productName = "OsotatiMathQuiz";
            PlayerSettings.bundleVersion = "1.0.3";
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;

            string tempOutDir = Path.Combine(Path.GetTempPath(), "osotati_build_win");
            if (Directory.Exists(tempOutDir)) Directory.Delete(tempOutDir, true);
            Directory.CreateDirectory(tempOutDir);

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            string exePath = Path.Combine(tempOutDir, "OsotatiMathQuiz.exe");
            BuildPlayerOptions opts = new BuildPlayerOptions
            {
                scenes = new[] { scenePath },
                locationPathName = exePath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(opts);
            if (report.summary.result != BuildResult.Succeeded)
            {
                Debug.LogError($"Build failed: {report.summary.result} (errors: {report.summary.totalErrors})");
                EditorApplication.Exit(1);
                return;
            }

            Debug.Log($"Build succeeded: {exePath} ({report.summary.totalSize / (1024 * 1024)} MB)");
            EditorApplication.Exit(0);
        }
    }
}
