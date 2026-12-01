using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class FinalEditorChecks
{
    static FinalEditorChecks()
    {
        if (Application.isBatchMode)
            EditorApplication.update += () =>
            {
                if (EditorApplication.isPlaying) EditorApplication.QueuePlayerLoopUpdate();
            };
        if (SessionState.GetBool("HW3Tests.Waiting", false))
            EditorApplication.update += WaitForImport;
        EditorApplication.playModeStateChanged += state =>
        {
            if (state != PlayModeStateChange.EnteredPlayMode) return;
            string checkpoint = SessionState.GetString("HW3Tests.Checkpoint", "");
            if (checkpoint.Length == 0) return;
            SessionState.EraseString("HW3Tests.Checkpoint");
            AssetDatabase.DisallowAutoRefresh();
            EditorApplication.LockReloadAssemblies();
            FinalPlayChecks.Launch(checkpoint);
        };
    }

    public static void Run()
    {
        var scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).ToArray();
        Require(scenes.Select(s => Path.GetFileNameWithoutExtension(s.path)).SequenceEqual(new[] { "MainMenu", "Level1", "Level2", "Level3" }), "Build scene order");
        for (int stage = 0; stage < scenes.Length; stage++)
        {
            var scene = EditorSceneManager.OpenScene(scenes[stage].path);
            foreach (var root in scene.GetRootGameObjects())
                foreach (var node in root.GetComponentsInChildren<Transform>(true))
                    Require(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(node.gameObject) == 0, "Missing component " + node.name);
            Require(UnityEngine.Object.FindAnyObjectByType<CampaignUI>() != null, "Scene UI");
            if (stage == 0) continue;
            var flow = UnityEngine.Object.FindAnyObjectByType<SceneFlow>();
            var level = new SerializedObject(flow).FindProperty("level").objectReferenceValue as LevelDataSO;
            Require(level != null && level.Waves.Length == new[] { 5, 7, 10 }[stage - 1], "Round configuration");
            Require(level.BossPrefab.GetComponent<StageBoss>() != null && level.BackgroundMusic != null, "Boss and music references");
            Require(level.Waves.All(w => w != null && (w.Type == WaveType.Chicken ? w.EnemyPrefab : w.AsteroidPrefab) != null), "Wave references");
            Require(UnityEngine.Object.FindAnyObjectByType<WaveController>().FoodPrefab.GetComponent<FoodPickup>() != null, "Pooled food reference");
            var presentation = new SerializedObject(UnityEngine.Object.FindAnyObjectByType<GamePresentation>());
            foreach (var field in new[] { "panorama", "farStars", "nearStars", "shot", "bomb", "cluck", "pickup" })
                Require(presentation.FindProperty(field).objectReferenceValue != null, "Presentation " + field);
        }

        Debug.Log("HW3_EDIT_PASS");
        EditorSceneManager.OpenScene(scenes[0].path);
        var checkpoint = Path.Combine(Path.GetFullPath("Library"), "HW3-tests", Guid.NewGuid().ToString(), "checkpoint.json");
        SessionState.SetString("HW3Tests.Checkpoint", checkpoint);
        SessionState.SetBool("HW3Tests.Waiting", true);
        nextStart = EditorApplication.timeSinceStartup + 12;
        EditorApplication.update -= WaitForImport;
        EditorApplication.update += WaitForImport;
    }

    private static double nextStart;

    private static void WaitForImport()
    {
        if (nextStart == 0) nextStart = EditorApplication.timeSinceStartup + 4;
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.timeSinceStartup < nextStart) return;
        EditorApplication.update -= WaitForImport;
        SessionState.EraseBool("HW3Tests.Waiting");
        EditorApplication.EnterPlaymode();
    }

    private static void Require(bool condition, string text)
    {
        if (!condition) throw new InvalidOperationException("HW3_EDIT_FAIL " + text);
    }
}
