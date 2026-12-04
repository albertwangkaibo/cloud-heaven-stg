using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
public class SpellTimelineQA:MonoBehaviour {
 public bool allBosses;readonly List<string> checks=new List<string>();string Root=>Path.Combine(Directory.GetParent(Application.dataPath).FullName,"Verification/SpellTimeline");
 IEnumerator Start(){Directory.CreateDirectory(Root);var g=FindObjectOfType<CloudHeaven>();yield return null;for(int stage=0;stage<(allBosses?g.campaign.stages.Length:1);stage++)for(int p=0;p<g.campaign.stages[stage].phases.Length;p++){string id=g.campaign.stages[stage].stageId;
  g.SpellPractice();g.campaign.selectedStage=stage;g.campaign.selectedSpell=p;g.easy=false;g.difficulty=DanmakuDifficulty.Normal;g.Begin();g.AdvanceDialogueAll();g.developerMode=true;g.developerPaused=true;g.SetTestInput(Vector2.zero,false,true);g.invincibleUntil=10000;var seen=new HashSet<int>();int previous=-1;float hp=g.phaseHP;int capture=g.captures;bool eligible=g.phaseEligible;int photo=0;
  for(int i=0;i<120*18;i++){g.Step(Time.fixedDeltaTime);var w=g.danmakuWorld;if(w==null)break;seen.Add(w.sectionIndex);if(w.sectionIndex!=previous&&w.sectionIndex>=0){previous=w.sectionIndex;yield return new WaitForEndOfFrame();g.Refresh();ScreenCapture.CaptureScreenshot(Path.Combine(Root,id+"_"+p+"_section_"+photo+++".png"));yield return null;}if(i%720==0)yield return null;}
  var world=g.danmakuWorld;var timeline=world.design.timeline;
  checks.Add((seen.Contains(timeline.sections.Length-1)?"PASS ":"FAIL ")+id+" "+p+" all authored internal sections reached early");checks.Add((g.phaseHP==hp&&g.captures==capture&&g.phaseEligible==eligible&&Mathf.Abs(g.phaseTime-(g.phases[p].duration-g.phaseElapsed))<.01f?"PASS ":"FAIL ")+id+" "+p+" internal transition preserves HP/reward/eligibility");checks.Add(((timeline.HasPhrases?world.layers==null:world.layers!=null&&world.layers.Count==timeline.emitters.Length)?"PASS ":"FAIL ")+id+" "+p+" emitter ownership stays bounded");g.StartPhase(p);checks.Add((g.danmakuWorld.layers==null&&g.danmakuWorld.shots.Count==0&&world.shots.Count==0&&world.beams.Count==0?"PASS ":"FAIL ")+"retry cancels child clocks and delayed shots");
 }
 g.ClearTestInput();g.developerMode=g.developerPaused=false;g.ShowTitle();File.WriteAllLines(Path.Combine(Root,"TimelineChecks.txt"),checks);Debug.Log("SPELL_TIMELINE_QA_COMPLETE");Destroy(gameObject);}
}
