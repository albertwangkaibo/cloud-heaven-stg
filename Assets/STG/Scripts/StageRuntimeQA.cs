using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
public class StageRuntimeQA:MonoBehaviour {
 public bool allStages;CloudHeaven g;List<string> rows=new List<string>();string Root=>Path.Combine(Directory.GetParent(Application.dataPath).FullName,"Verification/ContinueStage");
 void Check(string n,bool ok){rows.Add((ok?"PASS ":"FAIL ")+n);}
 IEnumerator Shot(string n){g.Refresh();yield return new WaitForSecondsRealtime(.4f);yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(Path.Combine(Root,n+".png"));yield return null;}
 IEnumerator Start(){yield return null;g=FindObjectOfType<CloudHeaven>();Directory.CreateDirectory(Root);
  for(int s=0;s<(allStages?7:1);s++){g.StagePractice();g.campaign.selectedStage=s;g.difficulty=DanmakuDifficulty.Normal;g.easy=false;g.Begin();g.AdvanceDialogueAll();g.developerMode=true;g.developerPaused=true;g.developerInvincible=false;g.invincibleUntil=-1;g.playerHits=0;g.poolExhaustions=0;g.SetTestInput(Vector2.zero,false,true);string id=g.campaign.Current.stageId;var text=File.ReadAllLines(Path.Combine(Root,id+"_Normal_0.csv"));var moves=new List<Vector2>();for(int i=1;i<text.Length-1;i++){var x=text[i].Split(',');moves.Add(new Vector2(float.Parse(x[3],CultureInfo.InvariantCulture),float.Parse(x[4],CultureInfo.InvariantCulture)));}var world=g.stageWorld;int steps=0,shots=0;float next=4;int photo=0;while(g.state=="Stage"&&steps<120*160){int j=Mathf.Clamp(Mathf.FloorToInt(world.totalTime/.2f+.0001f),0,moves.Count-1);g.SetTestInput(moves[j],false,true);g.Step(Time.fixedDeltaTime);steps++;shots=Mathf.Max(shots,world.peakShots);if(world.totalTime>=next){yield return Shot(id+"_stage_"+photo++);next+=10;}if(steps%1200==0)yield return null;}
   Check(id+" full stage reaches Boss",g.state=="Boss"||g.state=="Dialogue");Check(id+" input replay without Bomb/invulnerability",g.playerHits==0&&g.bombsUsed==0&&g.misses==0);Check(id+" midboss time-out exits once",world.midbosses==1&&!world.waiting);Check(id+" no pool exhaustion",g.poolExhaustions==0);rows.Add("INFO "+id+" spawn="+world.spawned+" peak="+shots+" duration="+world.totalTime);
  }
  g.ClearTestInput();g.developerMode=g.developerPaused=false;g.ShowTitle();File.WriteAllLines(Path.Combine(Root,allStages?"AllStageRuntimeChecks.txt":"CampusRuntimeChecks.txt"),rows);Debug.Log("STAGE_RUNTIME_QA_COMPLETE");Destroy(gameObject);}
}
