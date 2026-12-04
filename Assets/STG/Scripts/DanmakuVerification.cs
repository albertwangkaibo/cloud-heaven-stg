using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public class DanmakuVerification:MonoBehaviour {
 public bool streamOnly,timelineOnly;
  string Root=>Path.Combine(Directory.GetParent(Application.dataPath).FullName,"Verification/Danmaku");
 static string F(float n)=>n.ToString("F5",CultureInfo.InvariantCulture);
 IEnumerator Start(){Directory.CreateDirectory(Root);var g=FindObjectOfType<CloudHeaven>();var rows=new List<string>{"phase,difficulty,seed,start,status,duration,survived,peak,minClearance,dangerTime,maxSpeed,collisions"};var checks=new List<string>();
  checks.Add((g.danmakuRegistry&&g.danmakuRegistry.types.Length>=12?"PASS":"FAIL")+" 12 registered types");
  var needle=g.danmakuRegistry.Find("Needle");var test=new DanmakuShot{type=needle,pos=Vector2.zero,previous=Vector2.zero,velocity=Vector2.up,radius=needle.hitboxRadius,halfLength=needle.halfLength};checks.Add((DanmakuWorld.Clearance(test,new Vector2(0,.07f),new Vector2(0,.07f),.07f)<0?"PASS":"FAIL")+" capsule end collision");
  var stages=g.campaign.stages;for(int s=0;s<stages.Length;s++)foreach(var p in stages[s].phases){if(!p.design||(timelineOnly&&!p.design.timeline)||(streamOnly&&p.name!="Bamboo_0"))continue;for(int difficulty=0;difficulty<4;difficulty++){int attempts=difficulty<2?3:1;for(int i=0;i<attempts;i++){int seed=i==2?7907:2711;var start=new Vector2(i==0?0:i==1?-2:2,-3.7f);var r=DanmakuSearch.Run(p.design,p.design.Level((DanmakuDifficulty)difficulty),g.danmakuRegistry,p.duration,seed,start,1.9f,.07f,stages[s].bossMoveAmplitude,stages[s].bossMoveSpeed);rows.Add(p.name+","+(DanmakuDifficulty)difficulty+","+seed+","+i+","+(r.success?"PATH_FOUND":"NEEDS_ADJUSTMENT")+","+F(p.duration)+","+F(r.survived)+","+r.peak+","+F(r.minClearance)+","+F(r.dangerTime)+","+F(r.maxSpeed)+","+r.collisions);
    if(r.success){var trajectory=new List<string>{"time,x,y,dx,dy"};for(int j=0;j<r.path.Count;j++){Vector2 command=j<r.commands.Count?r.commands[j]:Vector2.zero;trajectory.Add(F(j*.2f)+","+F(r.path[j].x)+","+F(r.path[j].y)+","+F(command.x)+","+F(command.y));}File.WriteAllLines(Path.Combine(Root,p.name+"_"+(DanmakuDifficulty)difficulty+"_"+seed+"_"+i+".csv"),trajectory);}
    File.WriteAllLines(Path.Combine(Root,(streamOnly?"StreamSearchResults.csv":timelineOnly?"TimelineSearchResults.csv":"SearchResults.csv")),rows);Debug.Log("DANMAKU_SEARCH "+rows[rows.Count-1]);yield return null;
   }}}
  checks.Add("INFO search result failures are explicitly NEEDS_ADJUSTMENT, never pass by screenshot");File.WriteAllLines(Path.Combine(Root,"CoreChecks.txt"),checks);Debug.Log("DANMAKU_VERIFY_COMPLETE cases="+(rows.Count-1));Destroy(gameObject);
 }
}
