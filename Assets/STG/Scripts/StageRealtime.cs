using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
public class StageRealtime:MonoBehaviour {
 IEnumerator Start(){yield return null;var g=FindObjectOfType<CloudHeaven>();g.StagePractice();g.campaign.selectedStage=0;g.easy=false;g.difficulty=DanmakuDifficulty.Normal;g.Begin();g.AdvanceDialogueAll();g.developerMode=true;g.developerPaused=true;g.developerInvincible=false;g.invincibleUntil=-1;var w=g.stageWorld;string root=Path.Combine(Directory.GetParent(Application.dataPath).FullName,"Verification/ContinueStage/Realtime");Directory.CreateDirectory(root);var input=File.ReadAllLines(Path.Combine(Directory.GetParent(root).FullName,"Campus_Normal_0.csv"));var commands=new List<Vector2>();for(int i=1;i<input.Length-1;i++){var row=input[i].Split(',');commands.Add(new Vector2(float.Parse(row[3],CultureInfo.InvariantCulture),float.Parse(row[4],CultureInfo.InvariantCulture)));}float accumulator=0,next=0;int frame=0;float start=Time.unscaledTime;
  while(g.state=="Stage"&&w.totalTime<95){accumulator+=Mathf.Min(.1f,Time.unscaledDeltaTime);while(accumulator>=Time.fixedDeltaTime&&g.state=="Stage"){int index=Mathf.Clamp(Mathf.FloorToInt(w.totalTime/.2f+.0001f),0,commands.Count-1);g.SetTestInput(commands[index],false,true);g.Step(Time.fixedDeltaTime);accumulator-=Time.fixedDeltaTime;}g.Refresh();if(w.totalTime>=next){yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(Path.Combine(root,"Journey_"+(frame++).ToString("D3")+".png"));next+=1;}yield return null;}
  var rows=new[]{"Actual stage whole-run sampled once per simulation second; no Bomb/invincibility", "elapsed wall="+(Time.unscaledTime-start)+" simulation="+w.totalTime+" frames="+frame,"hits="+g.playerHits+" misses="+g.misses+" state="+g.state};File.WriteAllLines(Path.Combine(root,"Run.txt"),rows);g.ClearTestInput();g.developerMode=g.developerPaused=false;g.ShowTitle();Debug.Log("STAGE_REALTIME_COMPLETE");Destroy(gameObject);}
}
