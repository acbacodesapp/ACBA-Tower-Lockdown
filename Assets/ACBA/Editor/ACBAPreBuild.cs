
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public class ACBAPreBuild : IPreprocessBuildWithReport
{
    public int callbackOrder => -1000;

    public void OnPreprocessBuild(BuildReport report)
    {
        Debug.Log("ACBA: Preparing chapter scenes before build.");

        ACBABuild.PrepareScenes();

        Debug.Log("ACBA: Chapter scenes are ready.");
    }
}
#endif
