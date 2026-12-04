using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
public class DanmakuRuntimeQA:MonoBehaviour {
 string Root=>Path.Combine(Directory.GetParent(Application.dataPath).FullName,"Verification/Danmaku");List<string> checks=new List<string>();CloudHeaven g;
 void Check(string name,bool ok){checks.Add((ok?"PASS ":"FAIL ")+name);}
 IEnumerator Shot(string name){g.Refresh();yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(Path.Combine(Root,name+".png"));yield return null;}
 void StartPhase(int stage,int phase){g.SpellPractice();g.campaign.selectedStage=stage;g.campaign.selectedSpell=phase;g.difficulty=DanmakuDifficulty.Normal;g.easy=false;g.danmakuSeed=2711;g.Begin();g.AdvanceDialogueAll();g.developerMode=true;g.developerPaused=true;g.developerInvincible=false;g.invincibleUntil=-1;g.bombUntil=-1;g.deathPendingUntil=-1;g.SetTestInput(Vector2.zero,false,true);}
 IEnumerator Start(){Directory.CreateDirectory(Root);g=FindObjectOfType<CloudHeaven>();yield return null;Check("1800 live pool slots",g.bullets.Count>=1800);float fixedStep=Time.fixedDeltaTime;Check("Fixed simulation timestep",Mathf.Abs(fixedStep-1f/120)<1e-6f);
  double totalMs=0,maxMs=0;int measured=0;for(int phase=0;phase<g.campaign.stages[0].phases.Length;phase++){
   StartPhase(0,phase);yield return Shot("Campus_"+phase+"_declaration");var rows=File.ReadAllLines(Path.Combine(Root,"Campus_"+phase+"_Normal_2711_0.csv"));var commands=new List<Vector2>();for(int i=1;i<rows.Length-1;i++){var r=rows[i].Split(',');commands.Add(new Vector2(float.Parse(r[3],CultureInfo.InvariantCulture),float.Parse(r[4],CultureInfo.InvariantCulture)));}
   int snap=0;float duration=g.phases[phase].duration;int initialHits=g.playerHits;float min=999;int step=0;int poolStart=g.poolExhaustions;
   // Wait through declaration via the exact fixed simulation, then replay legal input commands.
   while(g.danmakuWorld!=null&&g.danmakuWorld.time<duration-.04f&&g.state=="Boss"&&g.phaseIndex==phase){var w=g.danmakuWorld;int index=Mathf.Min(commands.Count-1,Mathf.FloorToInt(w.time/.2f+.0001f));g.SetTestInput(commands[Mathf.Max(0,index)],false,true);long stamp=System.Diagnostics.Stopwatch.GetTimestamp();g.Step(fixedStep);double elapsed=(System.Diagnostics.Stopwatch.GetTimestamp()-stamp)*1000.0/System.Diagnostics.Stopwatch.Frequency;totalMs+=elapsed;maxMs=System.Math.Max(maxMs,elapsed);measured++;step++;if(g.danmakuWorld==null)break;min=Mathf.Min(min,g.danmakuWorld.Clearance(g.playerPos,g.playerPos,g.HitRadius));
    float target=snap==0?2:snap==1?duration*.33f:snap==2?duration*.66f:duration-.1f;if(snap<4&&w.time>=target){yield return Shot("Campus_"+phase+"_"+snap);snap++;}if(step%1200==0)yield return null;
   }
   Check("Campus "+phase+" replay survives without Bomb/invincibility",g.playerHits==initialHits&&g.bombsUsed==0&&g.misses==0);Check("Campus "+phase+" pool available",g.poolExhaustions==poolStart);Check("Campus "+phase+" render matches simulation",g.DanmakuRenderMatches());
   g.StartPhase((phase+1)%g.phases.Length);Check("Phase switch clears all enemies / beams",g.danmakuWorld.shots.Count==0&&g.danmakuWorld.beams.Count==0&&g.bullets.TrueForAll(b=>!b.active));
  }
  // Exercise laser warning and active state using the actual core.
  StartPhase(3,2);bool warning=false,active=false;for(int i=0;i<120*8;i++){g.SetTestInput(Vector2.left,false,true);g.Step(fixedStep);if(g.danmakuWorld!=null)foreach(var b in g.danmakuWorld.beams){warning|=!b.Live;active|=b.Live;}if(i%240==0)yield return null;}Check("Laser warning observed",warning);Check("Laser live state observed",active);
  g.ClearTestInput();g.developerMode=g.developerPaused=g.developerInvincible=false;g.ShowTitle();checks.Add("INFO CPU simulation/render-sync step meanMs="+(totalMs/System.Math.Max(1,measured)).ToString("F4")+" maxMs="+maxMs.ToString("F4")+" samples="+measured+"; editor accelerated sample, not GPU/frame benchmark");File.WriteAllLines(Path.Combine(Root,"RuntimeChecks.txt"),checks);Debug.Log("DANMAKU_RUNTIME_QA_COMPLETE");Destroy(gameObject);
 }
}
