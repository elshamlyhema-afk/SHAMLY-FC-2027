using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ShamlyFC.EditorTools
{
    public static class AndroidBuild
    {
        public static void Build()
        {
            StarterSceneGenerator.Generate();
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            PlayerSettings.companyName = "SHAMLY Studio";
            PlayerSettings.productName = "SHAMLY FC 2027";
            PlayerSettings.applicationIdentifier = "com.shamlyfc.career2027";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.Android.bundleVersionCode = 1;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.stripEngineCode = true;

            string output = Path.GetFullPath("Build/SHAMLY-FC-2027.apk");
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/CareerPrototype.unity" },
                locationPathName = output,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                Debug.LogError("SHAMLY FC Android build failed: " + report.summary.result + " / " + report.summary.totalErrors + " errors");
                EditorApplication.Exit(1);
            }
            else
            {
                Debug.Log("APK created: " + output + " (" + report.summary.totalSize + " bytes)");
                EditorApplication.Exit(0);
            }
        }
    }
}
