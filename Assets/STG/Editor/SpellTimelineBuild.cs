using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
public static class SpellTimelineBuild { public static bool sampleOnly=false;
 [MenuItem("Cloud Heaven/安装符卡内部编排")]
 public static void Apply(){if(EditorApplication.isPlaying)throw new Exception("Stop Play first");string root="Assets/STG/Data/SpellTimelines/";Directory.CreateDirectory(root);AssetDatabase.Refresh();var docs=new List<string>{"# 符卡内部编排","","子阶段按符卡已运行时间，HP/倒计时/奖励不重置。所有层已知机制先单独介绍，再以错峰组合；内部阶段默认旧弹自然消失，外部换符全部清理。",""};
  string[] names={"Campus","Bamboo","Lake","Temple","Mountain","Final","Extra"};
  for(int s=0;s<names.Length;s++){if(sampleOnly&&s>0)continue;var stage=AssetDatabase.LoadAssetAtPath<StageDefinition>("Assets/STG/Data/Stages/"+names[s]+".asset");for(int p=0;p<stage.phases.Length;p++){var spell=stage.phases[p];var d=spell.design;string id=spell.name;var tl=AssetDatabase.LoadAssetAtPath<SpellTimeline>(root+id+".asset");if(tl&&tl.HasPhrases)continue;if(!tl){tl=ScriptableObject.CreateInstance<SpellTimeline>();AssetDatabase.CreateAsset(tl,root+id+".asset");}
   var a=Layer(d,root+id+"_A.asset");var b=Layer(d,root+id+"_B.asset");a.timeline=b.timeline=null;
   // Character-specific counterpoint; it is never an unbounded duplicate of the principal emitter.
   DanmakuMechanism[] counter={DanmakuMechanism.Aimed,DanmakuMechanism.Stream,DanmakuMechanism.HoldRelease,DanmakuMechanism.WarningLaser,DanmakuMechanism.SpeedLayers,DanmakuMechanism.Bait,DanmakuMechanism.DelayedTurn};
   b.mechanism=counter[s];if(b.mechanism==a.mechanism)b.mechanism=DanmakuMechanism.Ring;
   b.primaryType=s==0?"Amulet":s==1?"Rice":s==2?"Ice":s==3?"Laser":s==4?"Needle":s==5?"Star":"Butterfly";b.primaryColor=new Color(1,.82f,.85f);b.cycle=5.7f;b.rest=0;
   a.cycle=6.7f;a.rest=0;
   for(int l=0;l<4;l++){a.levels[l]=d.levels[l].Copy();b.levels[l]=d.levels[l].Copy();a.levels[l].count=Mathf.Clamp(Mathf.RoundToInt(a.levels[l].count*.65f),2,10);a.levels[l].interval=Mathf.Max(.7f,a.levels[l].interval*1.15f);b.levels[l].count=b.mechanism==DanmakuMechanism.Ring?7:b.mechanism==DanmakuMechanism.WarningLaser?1:3;b.levels[l].interval=b.mechanism==DanmakuMechanism.WarningLaser?3.8f:1.8f;b.levels[l].speed=Mathf.Min(1.65f,d.levels[l].speed*.85f);b.levels[l].spread=54;b.levels[l].gap=2;}
   if(a.mechanism==DanmakuMechanism.GateWall)for(int l=0;l<4;l++){a.levels[l].count=11;a.levels[l].gap=2.1f;a.levels[l].interval=1.5f;}
   float[] entrances={2.5f,3.2f,2.7f,3.6f,2.2f,2.8f,3.4f};float[] answers={3.1f,2.7f,4.2f,3.8f,3.4f,2.5f,3.7f};float entry=entrances[s]+(p%2)*.35f,answer=entry+answers[s]+(p%3)*.4f,climax=answer+3.6f+(s%2)*.7f;
   float period=5.4f+(p%3)*.6f;tl.emitters=new[]{new SpellEmitterCue{name="主题 / "+a.mechanism,pattern=a,start=0,period=period,onTime=2.7f,offset=Vector2.zero,budget=70},new SpellEmitterCue{name="应答 / "+b.mechanism,pattern=b,start=entry,period=period,phase=0,onTime=1.35f,secondary=true,budget=24,offset=s==4?new Vector2(1.2f,0):Vector2.zero}};
   // A -> B -> A+B for some; A -> A+B -> B -> A+B for others. Both layers take turns even at climax.
   bool exchange=(s+p)%2==0;tl.sections=new[]{new SpellSection{name="起 · "+d.image,start=0,emitters=new[]{0},moveAmplitude=.65f,moveFrequency=.3f,dodge=d.dodge},new SpellSection{name="承 · 应答显形",start=entry,emitters=exchange?new[]{1}:new[]{0,1},moveAmplitude=.85f,moveFrequency=.35f,dodge="在主题间歇引开应答；不要一次穿越两层"},new SpellSection{name="转 · 让路与移位",start=answer,emitters=exchange?new[]{0,1}:new[]{1},moveAmplitude=.45f,moveFrequency=.4f,dodge="利用攻击层轮替的停顿回到宽缝"},new SpellSection{name="合 · "+stage.location,start=climax,emitters=new[]{0,1},moveAmplitude=.8f,moveFrequency=.3f,dodge="两层错峰复现；先读主题结构再引导应答"}};
   tl.maxShots=s<2?85:110;tl.maxThreatArea=2.6f;d.timeline=tl;EditorUtility.SetDirty(a);EditorUtility.SetDirty(b);EditorUtility.SetDirty(d);EditorUtility.SetDirty(tl);
   docs.Add("## "+stage.bossId+" / "+spell.spellName);docs.Add("角色/意象："+d.theme+" / "+d.image+"。主题 "+a.mechanism+"（"+a.primaryType+"）与应答 "+b.mechanism+"（"+b.primaryType+"）。原有四难度分别降密；总量预算 "+tl.maxShots+"，实体面积预算 "+tl.maxThreatArea+"。");foreach(var sec in tl.sections)docs.Add("- "+sec.start.ToString("F2")+"s "+sec.name+"；层 "+string.Join(",",sec.emitters)+"；"+sec.dodge+"。旧弹自然退出，Boss摆幅 "+sec.moveAmplitude+"。");docs.Add("发射周期 "+period+"s；主题开窗2.7s，应答错峰开窗1.35s。高潮复用已展示机制，不叠满强度。末段按原HP/时限结束。");docs.Add("");
  }}AssetDatabase.SaveAssets();File.WriteAllLines(Path.Combine(Directory.GetParent(Application.dataPath).FullName,"SPELL_TIMELINES.md"),docs);Debug.Log("SPELL_TIMELINE_BUILD_COMPLETE");}
 static DanmakuDesign Layer(DanmakuDesign source,string path){var d=AssetDatabase.LoadAssetAtPath<DanmakuDesign>(path);if(!d){d=UnityEngine.Object.Instantiate(source);AssetDatabase.CreateAsset(d,path);}return d;}
}
