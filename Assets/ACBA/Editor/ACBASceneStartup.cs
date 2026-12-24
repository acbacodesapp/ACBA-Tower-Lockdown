
#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class ACBASceneStartup
{
    static ACBASceneStartup()
    {
        EditorApplication.delayCall += EnsureScenes;
    }

    static void EnsureScenes()
    {
        string chapter1 =
            "Assets/ACBA/Scenes/ACBA_Chapter1_Blockout.unity";

        string chapter2 =
            "Assets/ACBA/Scenes/ACBA_Chapter2_OfficeComplex_Blockout.unity";

        if (!File.Exists(chapter1) || !File.Exists(chapter2))
        {
            Debug.Log("ACBA: Generating missing chapter scenes.");
            ACBABuild.PrepareScenes();
            return;
        }

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(chapter1, true),
            new EditorBuildSettingsScene(chapter2, true)
        };

        Debug.Log("ACBA: Chapter scenes enabled in Build Settings.");
    }
}
#endif
