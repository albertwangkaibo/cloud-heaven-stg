using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
// Instrument the old live implementation, not an estimate of count/interval.
public class DanmakuBaseline:MonoBehaviour {
 public bool legacy=true;
 IEnumerator Start(){yield return null;var g=FindObjectOfType<CloudHeaven>();var rows=new List<string>{"phase,difficulty,kind,count,interval,speed,duration,peak,exhaustions"};
  for(int s=0;s<g.campaign.stages.Length;s++)for(int phase=0;phase<g.campaign.stages[s].phases.Length;phase++)for(int d=0;d<2;d++){
   var original=g.campaign.stages[s].phases[phase];var saved=original.design;bool savedMulti=original.multiEmitter;if(legacy){original.design=null;original.multiEmitter=original.name=="Extra_1";}
   g.StagePractice();g.campaign.selectedStage=s;g.easy=d==0;g.difficulty=DanmakuDifficulty.Normal;g.Begin();g.StartBoss();g.AdvanceDialogueAll();g.bossTime=0;g.ClearBattle();g.StartPhase(phase);g.invincibleUntil=100000;g.SetTestInput(Vector2.zero,false,true);g.peakActive=0;g.poolExhaustions=0;
   var p=g.phases[phase];int ticks=Mathf.CeilToInt((p.duration+1.82f)/Time.fixedDeltaTime);for(int t=0;t<ticks;t++){if(g.state=="Dialogue")g.AdvanceDialogueAll();if(g.phaseIndex!=phase||g.state!="Boss")break;g.Step(Time.fixedDeltaTime);}
   var level=(!legacy&&p.design)?p.design.Level(d==0?DanmakuDifficulty.Easy:DanmakuDifficulty.Normal):null;rows.Add(p.name+","+(d==0?"Easy":"Normal")+","+(level!=null?p.design.mechanism.ToString():p.kind.ToString())+","+(level!=null?level.count:p.count)+","+(level!=null?level.interval:p.interval)+","+(level!=null?level.speed:p.speed)+","+p.duration+","+g.peakActive+","+g.poolExhaustions);original.design=saved;original.multiEmitter=savedMulti;yield return null;
  }
  g.ClearTestInput();g.ShowTitle();File.WriteAllLines(Path.Combine(Directory.GetParent(Application.dataPath).FullName,"Verification/Danmaku_"+(legacy?"Before":"After")+".csv"),rows);Debug.Log("DANMAKU_BASELINE_COMPLETE "+(rows.Count-1));Destroy(gameObject);
 }
}
