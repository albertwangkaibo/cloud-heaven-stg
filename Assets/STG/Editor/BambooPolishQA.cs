using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BambooPolishQA
{
    const string Scene = "Assets/STG/Scenes/CloudHeaven.unity";
    const string SessionKey = "CloudHeaven.BambooPolishQA";

    public static void CheckContent()
    {
        var registry = AssetDatabase.LoadAssetAtPath<DanmakuRegistry>("Assets/STG/Data/Danmaku/Registry.asset");
        var design = AssetDatabase.LoadAssetAtPath<DanmakuDesign>("Assets/STG/Data/SpellTimelines/Bamboo_1_A.asset");
        var leaf = registry.Find(design.primaryType);
        if (leaf.id != "BambooLeaf" || !leaf.sprite || leaf.hitboxShape != DanmakuHitShape.Capsule)
            throw new Exception("The bamboo theme must reference a registered leaf with a capsule core.");
        var world = new DanmakuWorld();
        world.Reset(design, design.Level(DanmakuDifficulty.Normal), registry);
        for (int tick = 0; tick < 37; tick++)
            world.Step(1f / 120, new Vector2(0, -3.7f));
        if (!world.shots.Exists(s => s.velocity.x < -.05f) || !world.shots.Exists(s => s.velocity.x > .05f))
            throw new Exception("The two banks must fan outward as soon as the shot is visible.");
        foreach (string cue in new[] { "ReimuShot", "MarisaShot", "Graze", "Pickup", "EnemyDown",
            "Miss", "Declaration", "Capture", "ReimuBomb", "MarisaBomb" })
        {
            var clip = Resources.Load<AudioClip>("STG/Audio/Combat/" + cue);
            if (!clip || clip.samples <= 0 || clip.channels != 1)
                throw new Exception("Missing or invalid mono combat cue " + cue);
        }
        Debug.Log("BAMBOO_CONTENT_QA_COMPLETE");
    }

    public static void RunCombatSearches() => CurtainRouteCheck.Run("Verification/Combat/routes");

    public static void RunSearches() => CurtainRouteCheck.Run("Verification/BambooPolish");

    public static void RunPlayback()
    {
        CheckContent();
        EditorSceneManager.OpenScene(Scene);
        EditorApplication.ExecuteMenuItem("Window/General/Game");
        SessionState.SetBool(SessionKey, true);
        EditorApplication.isPlaying = true;
    }

    [InitializeOnLoadMethod]
    static void Register() => EditorApplication.playModeStateChanged += OnPlayModeChanged;

    static void OnPlayModeChanged(PlayModeStateChange change)
    {
        if (change != PlayModeStateChange.EnteredPlayMode) return;
        if (!SessionState.GetBool(SessionKey, false)) return;
        SessionState.EraseBool(SessionKey);
        var host = new GameObject("BambooPolishQA");
        host.AddComponent<BambooPolishPlayback>();
    }
}
