using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

public class BambooPolishPlayback : MonoBehaviour
{
    CloudHeaven game;
    readonly List<string> checks = new List<string>();
    string Project => Directory.GetParent(Application.dataPath).FullName;
    string Output => Path.Combine(Project, "Verification/BambooPolish");
    const float Tick = 1f / 120;

    IEnumerator Start()
    {
        Directory.CreateDirectory(Output);
        game = FindObjectOfType<CloudHeaven>();
        yield return CheckLoadout();
        yield return CheckPlayer(0);
        yield return CheckPlayer(1);
        yield return ReplayBoss();
        game.ShowTitle();
        var stageOutput = Path.Combine(Project, "Verification/ContinueStage");
        Directory.CreateDirectory(stageOutput);
        foreach (var route in game.campaign.stages)
        {
            string path = Path.Combine(Output, route.stageId + "_road_Normal_0.csv");
            if (File.Exists(path))
                File.Copy(path, Path.Combine(stageOutput, route.stageId + "_Normal_0.csv"), true);
        }
        var stage = new GameObject("StageRuntimeQA").AddComponent<StageRuntimeQA>();
        stage.allStages = true;
        while (stage) yield return null;
        var cont = new GameObject("ContinueQA").AddComponent<ContinueQA>();
        while (cont) yield return null;
        var economy=new GameObject("CombatEconomyQA").AddComponent<StageResourceQA>();
        economy.allStages=true;
        while(economy)yield return null;
        File.WriteAllLines(Path.Combine(Output, "PlaybackChecks.txt"), checks);
        Debug.Log("BAMBOO_POLISH_QA_COMPLETE");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.Exit(checks.Exists(x => x.StartsWith("FAIL")) ? 1 : 0);
#endif
    }

    void StartBamboo(bool boss, int player)
    {
        game.StagePractice();
        game.campaign.selectedStage = System.Array.FindIndex(game.campaign.stages, x => x.stageId == "Bamboo");
        game.Select(player);
        game.difficulty = DanmakuDifficulty.Normal;
        game.easy = false;
        game.Begin();
        game.AdvanceDialogueAll();
        game.developerMode = game.developerPaused = true;
        game.developerInvincible = false;
        game.SetTestInput(Vector2.zero, false, true);
        if (boss)
        {
            game.StartBoss();
            game.AdvanceDialogueAll();
        }
        game.invincibleUntil = -1;
    }

    IEnumerator CheckLoadout()
    {
        foreach (int strength in new[] {100, 300, 400})
        foreach (bool focus in new[] {false, true})
        {
            StartBamboo(false, 0);
            game.power = strength;
            game.SetTestInput(Vector2.zero, true, focus);
            while (!game.bullets.Exists(b => b.active && b.friendly)) game.Step(Tick);
            var central = game.bullets.FindAll(b => b.active && b.friendly && !b.homing);
            var sides = game.bullets.FindAll(b => b.active && b.homing);
            float widest = 0;
            foreach (var shot in central) widest = Mathf.Max(widest, Mathf.Abs(shot.velocity.x));
            Check("central fan and paired homing origins " + strength + "/" + focus,
                central.Count == (strength < 300 ? 3 : 5) && sides.Count == 2 &&
                sides.Exists(b => b.previous.x < game.playerPos.x-.25f) &&
                sides.Exists(b => b.previous.x > game.playerPos.x+.25f) &&
                central.Exists(b => b.velocity.x < 0) && central.Exists(b => b.velocity.x > 0) &&
                (focus ? widest < 1.6f : widest > 1.8f));
        }
        StartBamboo(false, 0);
        bool growth = game.power == 100;
        for (int count = 1; count <= 80; count++)
        {
            game.SpawnItem(game.playerPos, 0);
            game.Step(Tick);
            growth &= game.power == Mathf.Min(400,100+count*4);
        }
        Check("75 pickups to cap and no overflow", growth);
        game.deathPendingUntil=game.SimulationClock;
        game.Step(Tick);
        Check("miss removes 42 power", game.power==358);
        foreach (string id in new[] {"CourierCrane","MistJelly","HearthWisp"})
        {
            var profile = CharacterProfile.Find(id);
            Check(id+" four frame import", profile && profile.idle.Length==4 &&
                System.Array.TrueForAll(profile.idle, sprite => sprite != null));
        }
        foreach (string cue in new[] {"PowerUp","HeavyDown","TimeWarning"})
        {
            var clip = Resources.Load<AudioClip>("STG/Audio/Combat/"+cue);
            Check(cue+" audio import", clip && clip.samples>0 && clip.channels==1);
        }
        StartBamboo(false, 0);
        game.SetTestInput(Vector2.zero, true, false);
        yield return null;
        yield return new WaitForSecondsRealtime(.35f);
        for(int i=0;i<120*5;i++)game.Step(Tick);
        yield return null;
        yield return Capture("reimu_courier_volley");
    }

    IEnumerator CheckPlayer(int player)
    {
        StartBamboo(false, player);
        var visual = game.player.GetComponent<CharacterVisual>();
        game.SetTestInput(Vector2.left, true, false);
        game.Step(Tick);
        Check(player + " left pose", visual.currentState == "MoveLeft");
        yield return Capture("player_" + player + "_left");
        Vector2 released = game.playerPos;
        game.SetTestInput(Vector2.zero, false, true);
        game.Step(Tick);
        Check(player + " braking pose does not move player", visual.currentState == "BrakeLeft" && game.playerPos == released);
        var sprite = game.player.GetComponent<SpriteRenderer>().sprite;
        game.Pause();
        game.Step(Tick);
        yield return null;
        Check(player + " pause freezes pose", visual.currentState == "BrakeLeft" && game.player.GetComponent<SpriteRenderer>().sprite == sprite);
        game.Pause();
        for (int i = 0; i < 24; i++) game.Step(Tick);
        Check(player + " settles to focus at real hit point", visual.currentState == "Focus" &&
            game.hitPoint.activeSelf && (Vector2)game.hitPoint.transform.position == game.playerPos);
        yield return Capture("player_" + player + "_focus");
        game.SetTestInput(Vector2.right, false, false);
        game.Step(Tick);
        Check(player + " right pose", visual.currentState == "MoveRight");
        game.Bomb();
        game.Step(Tick);
        Check(player + " bomb takes priority", visual.currentState == "Cast");
        yield return Capture("player_" + player + "_bomb");
    }

    IEnumerator ReplayBoss()
    {
        StartBamboo(true, 1);
        int initialHits = game.playerHits;
        int initialExhaustion = game.poolExhaustions;
        for (int phase = 0; phase < game.phases.Length; phase++)
        {
            var world = game.danmakuWorld;
            var pattern = game.phases[phase];
            var rows = File.ReadAllLines(Path.Combine(Output, pattern.name + "_Normal_0.csv"));
            var commands = new List<Vector2>();
            for (int row = 1; row < rows.Length; row++)
            {
                var cells = rows[row].Split(',');
                commands.Add(new Vector2(float.Parse(cells[3], CultureInfo.InvariantCulture),
                    float.Parse(cells[4], CultureInfo.InvariantCulture)));
            }
            Vector2 spawn = new Vector2(0, -3.7f);
            float declarationEnd = game.SimulationClock + 1.8f;
            // Start each route at the search position using regular input during the declaration.
            while (game.SimulationClock + Tick < declarationEnd)
            {
                game.SetTestInput(Vector2.ClampMagnitude((spawn - game.playerPos) / (game.marisaSpeed * Tick), 1),
                    false, false);
                game.Step(Tick);
            }
            Check(pattern.name + " search start reached by movement", Vector2.Distance(game.playerPos, spawn) < .001f);
            int ticks = 0;
            int liveTicks = 0;
            bool imageTaken = false;
            while (game.danmakuWorld == world && game.state == "Boss" && ticks++ < (pattern.duration + 3) * 120)
            {
                int command = Mathf.Min(liveTicks / 24, commands.Count - 1);
                game.SetTestInput(commands[command], false, true);
                float previousTime = world.time;
                game.Step(Tick);
                if (world.time > previousTime) liveTicks++;
                if (!imageTaken && world.time >= (phase == 1 ? 3.1f : 4f))
                {
                    imageTaken = true;
                    Check(pattern.name + " rendered position and sprite match", game.DanmakuRenderMatches());
                    yield return Capture(pattern.name);
                }
                if (phase == 1 && world.time >= 6.2f && world.time < 6.2f + Tick)
                    yield return Capture("Bamboo_1_answer");
                if (ticks % 1200 == 0) yield return null;
            }
            Check(pattern.name + " committed phase exits and old world is empty",
                game.danmakuWorld != world && world.shots.Count == 0 && world.beams.Count == 0);
        }
        Check("Bamboo full Boss replay without hits/Bomb/invulnerability",
            game.playerHits == initialHits && game.bombsUsed == 0 && game.misses == 0);
        Check("Bamboo full Boss replay without pool exhaustion", game.poolExhaustions == initialExhaustion);
    }

    IEnumerator Capture(string name)
    {
        game.Refresh();
        yield return new WaitForEndOfFrame();
        var image = ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes(Path.Combine(Output, name + ".png"), image.EncodeToPNG());
        Destroy(image);
        yield return null;
    }

    void Check(string name, bool pass) => checks.Add((pass ? "PASS " : "FAIL ") + name);
}
