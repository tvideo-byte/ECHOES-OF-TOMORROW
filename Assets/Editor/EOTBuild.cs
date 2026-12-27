using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class EOTBuild
{
    public static void BuildAndroid()
    {
        try
        {
            Directory.CreateDirectory("Assets/Scenes");
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject root = new GameObject("ECHOES OF TOMORROW — Silent Capital");
            root.AddComponent<EOTGame>();
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/SilentCapital.unity");

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/SilentCapital.unity", true)
            };

            PlayerSettings.companyName = "EOT Studio";
            PlayerSettings.productName = "ECHOES OF TOMORROW";
            PlayerSettings.applicationIdentifier = "com.eotstudio.echoesoftomorrow";
            PlayerSettings.bundleVersion = "0.17.0";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.stripEngineCode = true;
            PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.Android, ManagedStrippingLevel.Medium);

            Directory.CreateDirectory("build");
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/SilentCapital.unity" },
                locationPathName = "build/ECHOES_OF_TOMORROW_017.apk",
                target = BuildTarget.Android,
                options = BuildOptions.None
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                Debug.LogError("EOT Android build failed: " + report.summary.result);
                EditorApplication.Exit(1);
                return;
            }
            Debug.Log("EOT APK BUILT: " + options.locationPathName +
                      " bytes=" + new FileInfo(options.locationPathName).Length);
            EditorApplication.Exit(0);
        }
        catch (System.Exception ex)
        {
            Debug.LogException(ex);
            EditorApplication.Exit(1);
        }
    }
}
