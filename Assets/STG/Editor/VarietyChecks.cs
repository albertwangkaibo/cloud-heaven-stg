using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class VarietyChecks
{
    public static void Check()
    {
        const string output = "Verification/Variety";
        Directory.CreateDirectory(output);
        var frameAtlas = "Assets/Art/Bosses/Dailing/Animation/DailingBattle.png";
        var imported = AssetDatabase.LoadAllAssetsAtPath(frameAtlas).OfType<Sprite>().ToArray();
        var profile = CharacterProfile.Find("Dailing");
        if (imported.Length != 12 || !profile ||
            profile.idle.Concat(profile.cast).Concat(profile.hit).Distinct().Count() != 12 ||
            profile.idle.Concat(profile.cast).Concat(profile.hit).Any(sprite => !sprite || !imported.Contains(sprite)))
            throw new Exception("Dailing requires 12 distinct registered battle frames.");
        foreach (var state in new[]{"Idle","Cast","Hit","Defeated"})
        {
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>($"Assets/Art/Sprites/Animation/DailingV2{state}.anim");
            if (!clip || !profile.controller.animationClips.Contains(clip) || AnimationUtility.GetObjectReferenceCurveBindings(clip)
                .All(binding => AnimationUtility.GetObjectReferenceCurve(clip,binding).Any(key => !imported.Contains(key.value))))
                throw new Exception("Dailing controller cannot play " + state);
        }
        BossMusicValidation.Validate();
        if (!File.ReadLines("Verification/BossMusicValidation.txt").Contains("Failures=0"))
            throw new Exception("Music import, binding or content check failed.");
        File.Copy("Verification/BossMusicValidation.txt", output+"/MusicChecks.txt", true);
        SpellReworkCheck.Check();
        var cadence = File.ReadAllLines("Verification/SpellRework/cadence.csv");
        if (cadence.Skip(1).Any(row => row.Split(',')[5].Split('|').Length < 2))
            throw new Exception("A formal spell used only one silhouette.");
        File.WriteAllLines(output+"/cadence.csv",cadence);
        File.WriteAllLines(output+"/Assets.txt",new[]{
            "PASS 12 distinct Dailing sprites, Animator resolves Idle/Cast/Hit/Defeated.",
            "PASS Music content and scene binding checks.",
            "PASS Every formal spell emits at least two silhouettes in Normal."
        });
        Debug.Log("VARIETY_CONTENT_COMPLETE");
    }
}

