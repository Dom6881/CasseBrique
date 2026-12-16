using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Build Windows du joueur CasseBrique vers Builds/CasseBrique.exe.
/// Lancer en batchmode :
/// Unity.exe -batchmode -nographics -quit -projectPath . -executeMethod BuildPlayerScript.Build
/// </summary>
public static class BuildPlayerScript
{
    private const string BuildPath = "Builds/CasseBrique.exe";
    private static readonly string[] Scenes = { "Assets/Scenes/SampleScene.unity" };

    [MenuItem("CasseBrique/Build Windows Player")]
    public static void BuildMenu() => Build();

    public static void Build()
    {
        var options = new BuildPlayerOptions
        {
            scenes = Scenes,
            locationPathName = BuildPath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        Debug.Log("[BuildPlayerScript] Début du build Windows → " + BuildPath);

        var report = BuildPipeline.BuildPlayer(options);

        if (report.summary.result == BuildResult.Succeeded)
        {
            Debug.Log("[BuildPlayerScript] ✅ Build réussi : " + report.summary.totalSize + " octets en " + report.summary.totalTime);
        }
        else
        {
            Debug.LogError("[BuildPlayerScript] ❌ Build échoué : " + report.summary.result);
            EditorApplication.Exit(1);
        }
    }
}
