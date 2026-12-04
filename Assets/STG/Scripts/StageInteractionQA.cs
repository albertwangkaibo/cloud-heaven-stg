using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
public class StageInteractionQA:MonoBehaviour {
 IEnumerator Start(){yield return null;var g=FindObjectOfType<CloudHeaven>();var rows=new List<string>();g.StagePractice();g.campaign.selectedStage=0;g.difficulty=DanmakuDifficulty.Normal;g.easy=false;g.Begin();g.AdvanceDialogueAll();g.developerMode=true;g.developerPaused=true;g.developerInvincible=true;g.invincibleUntil=100000;g.SetTestInput(Vector2.zero,false,true);var w=g.stageWorld;while(!w.waiting)g.Step(Time.fixedDeltaTime);float clock=w.clock;for(int i=0;i<60;i++)g.Step(Time.fixedDeltaTime);rows.Add((w.clock==clock?"PASS":"FAIL")+" midboss pauses primary timeline");rows.Add("INFO midboss actors="+w.actors.Count+" living="+w.actors.FindAll(a=>a.alive).Count+" hp="+w.actors.Find(a=>a.midboss).hp);var midboss=w.actors.Find(a=>a.midboss);
 var near=new DanmakuShot{pos=g.playerPos+Vector2.right,type=g.danmakuRegistry.Find("Rice")};
 var far=new DanmakuShot{pos=g.playerPos+Vector2.right*2,type=near.type};
 midboss.attack.shots.Add(near);
 midboss.attack.shots.Add(far);
 g.Step(Time.fixedDeltaTime);
 g.lives=2;
 g.deathPendingUntil=g.SimulationClock;
 g.Step(Time.fixedDeltaTime);
 rows.Add((g.lives==1&&!w.shots.Contains(near)&&w.shots.Contains(far)?"PASS":"FAIL")+" Miss removes nearby simulation shots and preserves distant shots");
 int kills=g.enemiesKilled;foreach(var e in g.enemies)if(e.active)g.DamageEnemy(e,99999);int after=g.enemiesKilled;foreach(var e in g.enemies)if(!e.active)g.DamageEnemy(e,99999);rows.Add((g.enemiesKilled==after?"PASS":"FAIL")+" repeated enemy damage does not duplicate drops");g.Step(Time.fixedDeltaTime);rows.Add("INFO waiting="+w.waiting+" awards="+w.earlyAwards+" kills="+g.enemiesKilled+" before="+kills);rows.Add((!w.waiting&&w.earlyAwards==1&&g.enemiesKilled>kills?"PASS":"FAIL")+" early midboss defeat releases timeline once");for(int i=0;i<240;i++)g.Step(Time.fixedDeltaTime);int evt=w.eventIndex;float time=w.clock;g.practice=false;g.campaign.extraRun=false;g.credits=3;g.lives=1;g.deathPendingUntil=g.SimulationClock;g.Step(Time.fixedDeltaTime);g.AcceptContinue(false);yield return new WaitForSecondsRealtime(1);rows.Add((ReferenceEquals(w,g.stageWorld)&&w.eventIndex==evt?"PASS":"FAIL")+" Continue retains stage event cursor");for(int i=0;i<120;i++)g.Step(Time.fixedDeltaTime);rows.Add((w.clock>time&&w.eventIndex>=evt?"PASS":"FAIL")+" spawns and clock resume after Continue");g.practice=true;g.Bomb();for(int i=0;i<480;i++)g.Step(Time.fixedDeltaTime);rows.Add((!g.playerSpell.active&&g.state=="Stage"?"PASS":"FAIL")+" Bomb returns to stage rhythm");g.ClearTestInput();g.developerMode=g.developerPaused=g.developerInvincible=false;g.ShowTitle();File.WriteAllLines(Path.Combine(Directory.GetParent(Application.dataPath).FullName,"Verification/ContinueStage/InteractionChecks.txt"),rows);Debug.Log("STAGE_INTERACTION_QA_COMPLETE");Destroy(gameObject);}
}
