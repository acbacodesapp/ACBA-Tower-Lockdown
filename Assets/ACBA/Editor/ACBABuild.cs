
#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class ACBABuild
{
    public static void PrepareScenes()
    {
        ACBABlockoutBuilder.BuildChapter1();
        ACBABlockoutBuilder.BuildChapter2();

        string[] scenes =
        {
            "Assets/ACBA/Scenes/ACBA_Chapter1_Blockout.unity",
            "Assets/ACBA/Scenes/ACBA_Chapter2_OfficeComplex_Blockout.unity"
        };

        foreach (string scene in scenes)
        {
            if (!File.Exists(scene))
                throw new Exception("Missing generated scene: " + scene);
        }

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(scenes[0], true),
            new EditorBuildSettingsScene(scenes[1], true)
        };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("ACBA: Both chapter scenes generated and enabled for building.");
    }

    public static void BuildAndroid()
    {
        PrepareScenes();

        Directory.CreateDirectory("build");

        PlayerSettings.productName = "ACBA Tower Lockdown";
        PlayerSettings.SetApplicationIdentifier(
            BuildTargetGroup.Android,
            "com.acba.towerlockdown"
        );

        BuildReport report = BuildPipeline.BuildPlayer(
            EditorBuildSettings.scenes,
            "build/ACBA-Tower-Lockdown.apk",
            BuildTarget.Android,
            BuildOptions.None
        );

        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception("ACBA Android build failed: " + report.summary.result);
    }
}
#endif
