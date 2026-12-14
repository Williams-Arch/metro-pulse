#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Appelé par GitHub Actions (GameCI) : crée la scène puis compile l'APK Android.
public static class CIBuild
{
    private const string ScenePath = "Assets/MetroPulse/Scenes/MetroPulse_Prototype.unity";

    public static void BuildAndroid()
    {
        // 1. Crée la scène de démarrage
        MetroPulseSceneBuilder.CreateScene();

        // 2. Réglages Android
        PlayerSettings.companyName = "MetroPulse";
        PlayerSettings.productName = "Metro Pulse World Rush";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.metropulse.worldrush");
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        EditorUserBuildSettings.buildAppBundle = false; // APK, pas AAB

        // 3. Dossier de sortie
        string outputDir = GetArg("-customBuildPath") ?? "build/Android";
        Directory.CreateDirectory(outputDir);
        string apkPath = Path.Combine(outputDir, "MetroPulse.apk");

        // 4. Build
        var options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = apkPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log("Build OK : " + summary.outputPath + " (" + summary.totalSize + " octets)");
            EditorApplication.Exit(0);
        }
        else
        {
            Debug.LogError("Build échoué : " + summary.result);
            EditorApplication.Exit(1);
        }
    }

    private static string GetArg(string name)
    {
        string[] args = Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (args[i] == name) return args[i + 1];
        }
        return null;
    }
}
#endif
