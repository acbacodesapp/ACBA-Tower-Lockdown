#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class ACBABuild
{
    public static void BuildAndroid()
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
                throw new Exception("Missing scene: " + scene);
        }

        Directory.CreateDirectory("build");
        PlayerSettings.productName = "ACBA Tower Lockdown";
        PlayerSettings.SetApplicationIdentifier(
            BuildTargetGroup.Android, "com.acba.towerlockdown");

        BuildReport report = BuildPipeline.BuildPlayer(
            scenes,
            "build/ACBA-Tower-Lockdown.apk",
            BuildTarget.Android,
            BuildOptions.None);

        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception("Android build failed.");
    }
}
#endif
