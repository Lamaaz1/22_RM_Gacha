using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class GachaPhoneApkBuild
{
    [MenuItem("Tools/Gacha Nox/Build APK For Phone")]
    public static void Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new Exception("Stop Play Mode first.");
        EditorSceneManager.SaveOpenScenes();
        Directory.CreateDirectory("Builds/Android");
        bool bundle = EditorUserBuildSettings.buildAppBundle;
        try
        {
            EditorUserBuildSettings.buildAppBundle = false;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = "Builds/Android/GachaNox.apk",
                target = BuildTarget.Android,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new Exception("PHONE_APK_BUILD_FAILED: " + report.summary.result);
            Debug.Log("PHONE_APK_BUILD_SUCCEEDED: Builds/Android/GachaNox.apk (" + report.summary.totalSize + " bytes)");
        }
        finally { EditorUserBuildSettings.buildAppBundle = bundle; }
    }
}
