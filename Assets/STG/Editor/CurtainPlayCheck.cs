using System;
using System.IO;
using System.Linq;
using System.Globalization;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;


[InitializeOnLoad]
public static class CurtainPlayCheck {
    const string key="CloudHeaven.CurtainPlayback";
    static string Output=>SessionState.GetString(key+".output","Verification/Curtains");
    static CloudHeaven game;
    static int index,tick,hits,pool,stepCount;
    static bool begun,matched,captured,failed,capturedWarning,capturedLive;
    static Vector2[] commands;
    static int[] stages, phases;
    static CurtainPlayCheck(){EditorApplication.update+=Update;}
    public static void Run()=>Launch("Verification/Curtains");
    public static void RunSpellRework()=>Launch("Verification/SpellRework");
    public static void RunVariety()=>Launch("Verification/Variety");
    public static void RunCombat()=>Launch("Verification/Combat/routes");
    static bool Detailed=>Output.EndsWith("SpellRework")||Output.EndsWith("Variety")||Output.EndsWith("Combat/routes");
    static void Launch(string folder){
        SessionState.SetString(key+".output",folder);
        Directory.CreateDirectory(folder); File.WriteAllText(folder+"/playback.txt",""); SessionState.SetBool(key,true);
        CloudHeavenPlay.Run();
    }
    static void Update(){
        if(!SessionState.GetBool(key,false)||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
        try {
            if(!game)game=UnityEngine.Object.FindObjectOfType<CloudHeaven>();
            if(!game || !game.player || !game.gameObject.scene.isLoaded)return;
            if(stages==null){
                var roster=game.campaign.stages;
                stages=roster.SelectMany((s,i)=>s.phases.Select(p=>i)).ToArray();
                phases=roster.SelectMany(s=>Enumerable.Range(0,s.phases.Length)).ToArray();
            }
            if(!begun){
                game.SpellPractice();game.campaign.selectedStage=stages[index];game.campaign.selectedSpell=phases[index];
                game.difficulty=DanmakuDifficulty.Normal;game.easy=false;
                game.Begin();game.AdvanceDialogueAll();game.developerMode=true;game.developerPaused=true;
                game.developerInvincible=false;game.invincibleUntil=-1;game.bombUntil=-1;
                string name=game.phases[phases[index]].name;
                string file=Output+"/"+name+"_Normal_0.csv";
                if(!File.Exists(file))throw new Exception("Missing normal trajectory "+name);
                commands=File.ReadLines(file).Skip(1).Select(s=>s.Split(',')).Select(s=>new Vector2(float.Parse(s[3],CultureInfo.InvariantCulture),float.Parse(s[4],CultureInfo.InvariantCulture))).ToArray();
                tick=stepCount=0;captured=capturedWarning=capturedLive=false;matched=true;hits=game.playerHits;pool=game.poolExhaustions;begun=true;
            }
            var world=game.danmakuWorld;
            for(int i=0;i<120 && game.state=="Boss" && game.danmakuWorld==world && world!=null;i++){
                bool declaring=game.cutin.activeSelf;
                var move=declaring?Vector2.zero:commands[Math.Min(commands.Length-1,tick/24)];
                game.SetTestInput(move,false,true);
                float before=world.time;
                game.Step(1f/120);stepCount++;
                if(world.time>before)tick++;
                if(stepCount>15000)throw new Exception("Stalled phase");
                if(tick%120==0 && world.shots.Count>0)matched &= game.DanmakuRenderMatches();
                string spellId=game.phases[phases[index]].name;
                if(Detailed&&(spellId=="Lake_1"||spellId=="Final_2")&&world.beams.Count>0)
                {
                    var beam=world.beams[0];
                    if(!capturedWarning&&!beam.Live)
                    {
                        capturedWarning=true;
                        game.Refresh();
                        ScreenCapture.CaptureScreenshot(Path.GetFullPath(Output+"/"+spellId+"_warning.png"));
                        break;
                    }
                    if(!capturedLive&&beam.Live)
                    {
                        capturedLive=true;
                        game.Refresh();
                        ScreenCapture.CaptureScreenshot(Path.GetFullPath(Output+"/"+spellId+"_live.png"));
                        break;
                    }
                }
                if(!captured && world.time>=(Detailed?6.5f:12f)){
                    game.Refresh();
                    ScreenCapture.CaptureScreenshot(Path.GetFullPath(Output+"/"+game.phases[phases[index]].name+"_screen.png"));
                    var camera=game.battleCamera;
                    var target=camera.targetTexture;
                    var old=RenderTexture.active;
                    camera.Render();
                    RenderTexture.active=target;
                    var img=new Texture2D(target.width,target.height,TextureFormat.RGBA32,false);
                    img.ReadPixels(new Rect(0,0,img.width,img.height),0,0);img.Apply();
                    File.WriteAllBytes(Output+"/"+game.phases[phases[index]].name+".png",img.EncodeToPNG());
                    UnityEngine.Object.DestroyImmediate(img);RenderTexture.active=old;captured=true;
                    if(Detailed)break;
                }
            }
            if(world!=null && game.state=="Boss" && game.danmakuWorld==world)return;
            string label=game.campaign.stages[stages[index]].phases[phases[index]].name;
            bool clean=world==null||world.shots.Count==0&&world.beams.Count==0;
            bool checkedLaser=!Detailed||label!="Lake_1"&&label!="Final_2"||capturedWarning&&capturedLive;
            failed|=game.playerHits!=hits||game.poolExhaustions!=pool||!matched||!captured||!clean||!checkedLaser;
            File.AppendAllText(Output+"/playback.txt",label+" ticks="+tick+" hits="+(game.playerHits-hits)+" poolFailures="+(game.poolExhaustions-pool)+" renderMatches="+matched+" captured="+captured+" cleared="+clean+Environment.NewLine);
            begun=false;index++;
            if(index==stages.Length){
                if(Detailed)failed |= !CheckAttackOutput();
                Debug.Log("SPELL_REWORK_PLAYBACK_COMPLETE cases="+index+" passed="+!failed);
                Finish(failed?1:0);
            }
        } catch(Exception e){Debug.LogException(e);Finish(1);}
    }
    // This is an offensive timing check. It intentionally suppresses damage to the player.
    static bool CheckAttackOutput()
    {
        bool passed=true;
        var rows=new List<string>{"spell,machine,power,lastSection,seconds"};
        for(int machine=0;machine<2;machine++)
        for(int entry=0;entry<stages.Length;entry++)
        {
            var spell=game.campaign.stages[stages[entry]].phases[phases[entry]];
            if(spell.nonSpell)continue;
            game.Select(machine);
            game.SpellPractice();
            game.campaign.selectedStage=stages[entry];
            game.campaign.selectedSpell=phases[entry];
            game.Begin();
            game.AdvanceDialogueAll();
            game.developerMode=game.developerPaused=game.developerInvincible=true;
            game.power=400;
            var world=game.danmakuWorld;
            int maxSection=0,steps=0;
            while(game.state=="Boss"&&game.danmakuWorld==world&&steps++<(spell.duration+3)*120)
            {
                float dx=game.bossPos.x-game.playerPos.x;
                game.SetTestInput(Vector2.right*Mathf.Clamp(dx*8,-1,1),true,true);
                game.Step(1f/120);
                maxSection=Mathf.Max(maxSection,world.sectionIndex);
            }
            passed &= maxSection>=1;
            rows.Add(spell.name+","+machine+",400,"+maxSection+","+world.time.ToString("F3",CultureInfo.InvariantCulture));
        }
        File.WriteAllLines(Output+"/attack_output.csv",rows);
        return passed;
    }

    static void Finish(int code){SessionState.EraseBool(key);EditorApplication.Exit(code);}
}





