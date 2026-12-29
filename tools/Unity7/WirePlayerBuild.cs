using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;

public static class WirePlayerBuild
{
    public static void Build()
    {
        bool server = Array.IndexOf(Environment.GetCommandLineArgs(), "-wireServer") >= 0;
        if (server)
        {
            EditorUserBuildSettings.standaloneBuildSubtarget = StandaloneBuildSubtarget.Server;
            PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Server, ScriptingImplementation.IL2CPP);
        }
        const string scenePath = "Assets/Smoke.unity";
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        if (!EditorSceneManager.SaveScene(scene, scenePath)) throw new Exception("Cannot save smoke scene");
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { scenePath },
            target = BuildTarget.StandaloneWindows64,
            subtarget = server ? (int)StandaloneBuildSubtarget.Server : (int)StandaloneBuildSubtarget.Player,
            locationPathName = "Player/SmartPackagerProof.exe",
            options = BuildOptions.None
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception($"Player build failed with {report.summary.totalErrors} errors");
    }
}
