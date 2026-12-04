using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class CurtainDensityCheck {
    public static void Run() {
        const string root="Assets/STG/Data/";
        var registry=AssetDatabase.LoadAssetAtPath<DanmakuRegistry>(root+"Danmaku/Registry.asset");
        var rows=new List<string>{"phase,samples,meanInField,meanLowerHalf,peakLowerHalf,lowerUnder5Pct"};
        var player=new Vector2(0,-3.7f);
        foreach(string id in new[]{"Campus","Bamboo","Lake","Temple","Mountain","Final","Extra"}){
            var stage=AssetDatabase.LoadAssetAtPath<StageDefinition>(root+"Stages/"+id+".asset");
            for(int index=-1;index<stage.phases.Length;index++){
                var phase=index>=0?stage.phases[index]:null;
                var world=new DanmakuWorld();
                var road=new StageWorld(stage.timeline,registry,DanmakuDifficulty.Normal);
                if(phase)world.Reset(phase.design,phase.design.Level(DanmakuDifficulty.Normal),registry);
                int ticks=0,frames=0,all=0,low=0,peak=0,quiet=0;
                while(phase?world.time<phase.duration:!road.complete){
                    if(phase)world.Step(1f/120,player);else road.Step(1f/120,player);
                    if(++ticks%12!=0)continue;
                    int lower=0;
                    foreach(var b in phase?world.shots:road.shots){
                        if(Mathf.Abs(b.pos.x)>3.85f||b.pos.y>4.5f||b.pos.y< -4.55f)continue;
                        all++;if(b.pos.y<0)lower++;
                    }
                    frames++;low+=lower;peak=Mathf.Max(peak,lower);if(lower<5)quiet++;
                }
                rows.Add(string.Format(CultureInfo.InvariantCulture,"{0},{1},{2:F2},{3:F2},{4},{5:F2}",phase?phase.name:id+"_road",frames,(float)all/frames,(float)low/frames,peak,100f*quiet/frames));
            }
        }
        Directory.CreateDirectory("Verification/Curtains");
        File.WriteAllLines("Verification/Curtains/density.csv",rows);
    }
}
