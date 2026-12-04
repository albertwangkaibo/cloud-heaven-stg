using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Unity.Profiling;
public class RemakeVisualQA : MonoBehaviour {
 public bool finishOnly;
 public string outputDirectory="Verification/UIRemake";
 readonly List<string> checks=new List<string>();
 readonly List<float> frames=new List<float>();
 CloudHeaven game;
 string Root=>Path.Combine(Directory.GetParent(Application.dataPath).FullName,outputDirectory);
 void Check(string name,bool passed){checks.Add((passed?"PASS ":"FAIL ")+name);}
 IEnumerator Capture(string name){
  yield return new WaitForSecondsRealtime(.3f);
  yield return new WaitForEndOfFrame();
  var snapshot=ScreenCapture.CaptureScreenshotAsTexture();
  File.WriteAllBytes(Path.Combine(Root,name+".png"),snapshot.EncodeToPNG());
  Destroy(snapshot);
  yield return null;
 }
 IEnumerator Start(){
  Directory.CreateDirectory(Root);
  game=FindObjectOfType<CloudHeaven>();
  if(!finishOnly){
  game.ShowTitle();
  yield return new WaitForSecondsRealtime(2);
  yield return Capture("after_title");
  game.Story();
  yield return Capture("after_select");
  for(int d=0;d<4;d++){
   game.SetDifficulty((DanmakuDifficulty)d);
   yield return Capture("difficulty_"+d);
  }
  game.SetDifficulty(DanmakuDifficulty.Normal);
  for(int stage=0;stage<7;stage++){
   game.StagePractice();
   game.campaign.selectedStage=stage;
   game.Begin();
   game.AdvanceDialogueAll();
   game.developerMode=true;
   game.developerInvincible=true;
   game.invincibleUntil=100000;
   game.SetTestInput(Vector2.zero,false,true);
   yield return new WaitForSecondsRealtime(outputDirectory=="Verification/UIRemake"?4:10);
   yield return Capture("stage_"+stage);
   Check("stage "+stage+" loaded local background",game.background.sprite!=null);
   game.StartBoss();
   game.AdvanceDialogueAll();
   for(int phase=0;phase<game.phases.Length;phase++){
    game.StartPhase(phase);
    yield return Capture("stage_"+stage+"_phase_"+phase+"_open");
    yield return new WaitForSecondsRealtime(4);
    yield return Capture("stage_"+stage+"_phase_"+phase+"_middle");
    float end=Time.realtimeSinceStartup+1;
    frames.Clear();
    var mainThread=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"Main Thread");
    var renderThread=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"Render Thread");
    while(Time.realtimeSinceStartup<end){
     frames.Add(Time.unscaledDeltaTime*1000);
     yield return null;
    }
    checks.Add("CPU main_thread_ms="+(mainThread.Valid?mainThread.LastValue/1000000d:-1)+" render_thread_ms="+(renderThread.Valid?renderThread.LastValue/1000000d:-1));
    mainThread.Dispose();renderThread.Dispose();
    frames.Sort();
    float median=frames[frames.Count/2];
    float p95=frames[Mathf.Min(frames.Count-1,Mathf.FloorToInt(frames.Count*.95f))];
    checks.Add("FRAME stage="+stage+" phase="+phase+" samples="+frames.Count+" median_ms="+median+" p95_ms="+p95+" bullets="+game.activeBullets+" managed_bytes="+System.GC.GetTotalMemory(false));
    Check("stage "+stage+" phase "+phase+" active",game.state=="Boss"&&game.phaseHP>0);
   }
   for(int character=0;character<2;character++){
    game.selectedCharacter=character;
    game.StartPhase(1);
    yield return new WaitForSecondsRealtime(2);
    game.bombs=3;
    game.Bomb();
    yield return new WaitForSecondsRealtime(.6f);
    yield return Capture("stage_"+stage+"_bomb_"+character);
    Check("Bomb "+character+" stage "+stage,game.playerSpell.active&&game.bombs==2);
    game.CancelPlayerSpell();
   }
   Check("stage "+stage+" pool bounded",game.poolExhaustions==0);
  }
  }
  game.Story();game.Begin();game.AdvanceDialogueAll();game.StartBoss();game.AdvanceDialogueAll();game.developerMode=true;game.developerInvincible=true;
  game.practice=false;
  game.credits=3;
  game.OpenContinue();
  yield return Capture("after_continue");
  Check("Continue menu active",game.state=="Continue");
  game.AcceptContinue(false);
  yield return Capture("after_revive");
  yield return new WaitForSecondsRealtime(1);
  game.Pause();
  yield return Capture("after_pause");
  game.Pause();
  game.EndRun(true);
  yield return Capture("after_result");
  game.ClearTestInput();
  game.developerMode=game.developerPaused=game.developerInvincible=false;
  game.ShowTitle();
  File.WriteAllLines(Path.Combine(Root,finishOnly?"FinishChecks.txt":"VisualChecks.txt"),checks);
  Debug.Log("REMAKE_VISUAL_QA_COMPLETE");
  Destroy(gameObject);
 }
}
