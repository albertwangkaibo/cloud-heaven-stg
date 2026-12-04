using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
public class SpellOutputQA:MonoBehaviour {
 IEnumerator Start(){yield return null;var g=FindObjectOfType<CloudHeaven>();var rows=new List<string>{"character,phase,power,lastSection,elapsed,hpRemaining,state"};for(int who=0;who<2;who++)for(int p=1;p<3;p++){g.selectedCharacter=who;g.SpellPractice();g.campaign.selectedStage=0;g.campaign.selectedSpell=p;g.easy=false;g.difficulty=DanmakuDifficulty.Normal;g.Begin();g.AdvanceDialogueAll();g.developerMode=true;g.developerPaused=true;g.power=400;g.invincibleUntil=100000;int seen=0;float time=0;while(g.state=="Boss"&&g.phaseIndex==p&&time<g.phases[p].duration+2){float x=Mathf.Abs(g.bossPos.x-g.playerPos.x)<.05f?0:Mathf.Sign(g.bossPos.x-g.playerPos.x);g.SetTestInput(new Vector2(x,0),true,true);g.Step(Time.fixedDeltaTime);time+=Time.fixedDeltaTime;if(g.danmakuWorld!=null)seen=Mathf.Max(seen,g.danmakuWorld.sectionIndex);if(Mathf.RoundToInt(time*120)%1200==0)yield return null;}rows.Add(who+","+p+",400,"+seen+","+time+","+g.phaseHP+","+g.state);}
 g.ClearTestInput();g.developerMode=g.developerPaused=false;g.ShowTitle();File.WriteAllLines(Path.Combine(Directory.GetParent(Application.dataPath).FullName,"Verification/SpellTimeline/NormalOutput.csv"),rows);Debug.Log("SPELL_OUTPUT_QA_COMPLETE");Destroy(gameObject);}
}
