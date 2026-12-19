#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Script de compilación para GitHub Actions.
// Se ejecuta con: -executeMethod CIBuild.BuildAndroid
public static class CIBuild
{
    public static void BuildAndroid()
    {
        var scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();

        if (scenes.Length == 0)
        {
            Debug.LogError("[CIBuild] No hay escenas activas en Build Settings.");
            EditorApplication.Exit(1);
            return;
        }

        Directory.CreateDirectory("Builds/Android");

        EditorUserBuildSettings.buildAppBundle = false;   // generar .apk, no .aab
        EditorUserBuildSettings.development = false;
        PlayerSettings.Android.targetArchitectures =
            AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = "Builds/Android/MvL-Touch.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        var report = BuildPipeline.BuildPlayer(options);
        var result = report.summary.result;
        Debug.Log("[CIBuild] Resultado: " + result);

        if (result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            EditorApplication.Exit(1);
    }
}
#endif
