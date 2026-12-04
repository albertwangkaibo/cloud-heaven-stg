using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEngine;

// The predictor only proposes inputs. Every accepted step is checked by the gameplay world.
public static class CurtainRouteCheck {
    static readonly Vector2[] moves = {Vector2.zero, Vector2.left, Vector2.right, Vector2.up, Vector2.down,
        new Vector2(-1,1).normalized, new Vector2(1,1).normalized, new Vector2(-1,-1).normalized, new Vector2(1,-1).normalized};
    const float dt = 1f/120;
    static string F(float x) => x.ToString("F4", CultureInfo.InvariantCulture);
    public static void Run() => Run("Verification/Curtains");
    public static void Run(string output, params string[] selectedCases) {
        Directory.CreateDirectory(output);
        var reg = AssetDatabase.LoadAssetAtPath<DanmakuRegistry>("Assets/STG/Data/Danmaku/Registry.asset");
        var lines = new List<string>{"phase,rank,start,seed,status,seconds,peak,lowerHalfPeak,minClearance,dangerTime,maxSpeed"};
        foreach(string id in new[]{"Campus","Bamboo","Lake","Temple","Mountain","Final","Extra"}) {
            var stage = AssetDatabase.LoadAssetAtPath<StageDefinition>("Assets/STG/Data/Stages/"+id+".asset");
            foreach (var phase in stage.phases.Concat(new BulletPattern[]{null})) {
                if(selectedCases.Length>0&&!selectedCases.Contains(phase?phase.name:id+"_road"))continue;
                for(int d=0;d<4;d++) for(int start=0;start<(d<2?3:1);start++) {
                    string row="";
                    for(int strategy=0;strategy<31;strategy++) {
                        bool pass=RunCase(stage,phase,reg,d,start,strategy,output,out row);
                        if(pass) break;
                    }
                    lines.Add(row);
                }
                File.WriteAllLines(output+"/routes.csv", lines);
                Debug.Log("CURTAIN_CHECK "+lines[lines.Count-1]);
            }
        }
    }
    sealed class Checkpoint {
        public DanmakuWorld world;
        public StageWorld road;
        public Vector2 position;
        public int tick,peak,lower,lines;
        public float min,danger,maxSpeed;
    }
    static bool RunCase(StageDefinition stage, BulletPattern phase, DanmakuRegistry reg, int d,int start,int strategy,string output,out string row) {
        var pos=new Vector2(start==0?0:start==1?-2:2,-3.7f);
        var move=Vector2.zero;
        int seed=start==2?7907:2711;
        var world=new DanmakuWorld();
        var road=new StageWorld(stage.timeline,reg,(DanmakuDifficulty)d);
        if(phase) world.Reset(phase.design,phase.design.levels[d],reg,seed);
        var path=new List<string>{"time,x,y,dx,dy"};
        int tick=0,peak=0,lower=0;
        float elapsed=0,min=999,danger=0,maxSpeed=0;
        bool ok=false;
        int dwell=24;
        var history=new List<Checkpoint>();
        var random=new System.Random(seed+start+d);
        int retries=0, alternate=0, alternativeUntil=-1;
        while(elapsed < (phase?phase.duration:stage.timeline.duration+100)) {
            var shots=phase?world.shots:road.shots;
            if(strategy==30 && tick%120==0){
                history.Add(new Checkpoint{world=phase?DanmakuSearch.Copy(world):null,road=phase?null:road.Copy(),
                    position=pos,tick=tick,peak=peak,lower=lower,lines=path.Count,min=min,danger=danger,maxSpeed=maxSpeed});
            }
            if(tick%dwell==0) {
                move=strategy<9?Choose(pos,shots,phase?world.beams:road.beams,phase?null:road.actors,strategy)
                    : strategy<12 ? Forecast(pos,phase?world:null,phase?null:road,strategy-9)
                    : strategy<30 ? CorridorMove(pos,phase?world:null,phase?null:road,strategy-12,elapsed) : Vector2.zero;
                if(strategy==30){
                    if(tick<alternativeUntil) move=moves[alternate];
                    else move=Forecast(pos,phase?world:null,phase?null:road,retries%7);
                }
                path.Add(F(elapsed)+","+F(pos.x)+","+F(pos.y)+","+F(move.x)+","+F(move.y));
                int count=0;
                foreach(var b in shots) if(b.pos.y<0 && Mathf.Abs(b.pos.x)<3.85f && b.pos.y>=-4.55f) count++;
                lower=Math.Max(lower,count);
            }
            var next=DanmakuSearch.Clamp(pos+move*(1.9f*dt));
            if(phase) world.Step(dt,next); else road.Step(dt,next);
            elapsed=phase?world.time:road.totalTime;
            float c=phase?world.Clearance(pos,next,.07f):road.Clearance(pos,next,.07f);
            if(c<min){min=c;danger=elapsed;}
            if(c<.035f){
                if(strategy!=30 || history.Count==0 || ++retries>140) break;
                int i=Math.Max(0,history.Count-2-random.Next(4));
                var h=history[i];
                history.RemoveRange(i,history.Count-i);
                pos=h.position;tick=h.tick;peak=h.peak;lower=h.lower;min=h.min;danger=h.danger;maxSpeed=h.maxSpeed;
                if(phase)world=h.world;else road=h.road;
                elapsed=phase?world.time:road.totalTime;
                path.RemoveRange(h.lines,path.Count-h.lines);
                alternate=random.Next(moves.Length);alternativeUntil=tick+24*random.Next(1,6);
                continue;
            }
            peak=Math.Max(peak,shots.Count);
            maxSpeed=Mathf.Max(maxSpeed,(next-pos).magnitude/dt);
            pos=next;tick++;
            if(phase?elapsed>=phase.duration:road.complete){ok=true;break;}
        }
        string name=phase?phase.name:stage.stageId+"_road";
        row=string.Join(",",name,(DanmakuDifficulty)d,start,seed,ok?"PATH_FOUND":"NEEDS_ADJUSTMENT",F(elapsed),peak,lower,F(min),F(danger),F(maxSpeed));
        if(ok) File.WriteAllLines(output+"/"+name+"_"+(DanmakuDifficulty)d+"_"+start+".csv",path);
        return ok;
    }
    // Plan lateral crossings before the approaching rows reach the player.
    // Nodes are separated by one legal low-speed movement command.
    static Vector2 CorridorMove(Vector2 pos,DanmakuWorld world,StageWorld road,int variant,float elapsed) {
        const int half=10, width=2*half+1;
        int depth=8+variant%3;
        float preferredY=Mathf.Clamp(-3.7f + (variant/3-2)*.38f,-4.45f,-2f);
        if(elapsed<1.2f && Mathf.Abs(pos.y-preferredY)>.19f)
            return pos.y<preferredY?Vector2.up:Vector2.down;
        var sim=world!=null?DanmakuSearch.Copy(world):null;
        var stage=road!=null?road.Copy():null;
        var x=new float[width];
        var room=new float[width];
        var scores=new float[width];
        var first=new int[width];
        for(int j=0;j<width;j++){x[j]=Mathf.Clamp(pos.x+(j-half)*.38f,-3.85f,3.85f);scores[j]=-100;}
        scores[half]=9;
        for(int t=0;t<depth;t++){
            var mid=new float[width];
            for(int j=0;j<width;j++)room[j]=mid[j]=1.3f;
            for(int k=1;k<=24;k++){
                if(sim!=null)sim.Step(dt,pos);else stage.Step(dt,pos);
                if(k%8!=0)continue;
                var shots=sim!=null?sim.shots:stage.shots;
                var beams=sim!=null?sim.beams:stage.beams;
                foreach(var b in shots){
                    float dy=Mathf.Abs(b.pos.y-pos.y);
                    if(!b.alive || b.age<b.activationDelay || dy>1.35f)continue;
                    float pad=b.radius+b.halfLength+.07f;
                    for(int j=0;j<width;j++){
                        float dx=x[j]-b.pos.x;
                        float d=Mathf.Sqrt(dx*dx+dy*dy)-pad;
                        if(k!=24)mid[j]=Mathf.Min(mid[j],d);else room[j]=Mathf.Min(room[j],d);
                    }
                }
                for(int j=0;j<width;j++){
                    var q=new Vector2(x[j],pos.y);
                    float clear=1.3f;
                    foreach(var beam in beams) if(beam.Live)clear=Mathf.Min(clear,CloudHeaven.SegmentDistance(q,beam.origin,beam.origin+beam.dir*14)-beam.width*.5f-.07f);
                    if(stage!=null)foreach(var a in stage.actors)if(a.alive && a.age>=a.definition.entryWarning)clear=Mathf.Min(clear,(a.pos-q).magnitude-.29f);
                    if(k!=24)mid[j]=Mathf.Min(mid[j],clear);else room[j]=Mathf.Min(room[j],clear);
                }
            }
            var next=new float[width];var commands=new int[width];
            for(int j=0;j<width;j++){
                next[j]=-100;
                for(int from=Math.Max(0,j-1);from<=Math.Min(width-1,j+1);from++){
                    if(scores[from]<=-99)continue;
                    float avail=Mathf.Min(room[j],(mid[from]+mid[j])*.5f);
                    float value=Mathf.Min(scores[from],avail+.021f*t)-.001f*Mathf.Abs(j-from)-.0004f*Mathf.Abs(x[j]);
                    if(value>next[j]){next[j]=value;commands[j]=t==0?j-from:first[from];}
                }
            }
            scores=next;first=commands;
        }
        int best=half;
        for(int j=0;j<width;j++)if(scores[j]>scores[best])best=j;
        return Vector2.right*first[best];
    }
    // Snapshot the real emitters, including actors, laser warnings, splits and delayed turns.
    // Replay checks actual, input-dependent aim after choosing the movement.
    static Vector2 Forecast(Vector2 pos,DanmakuWorld world,StageWorld road,int variant) {
        var boss=world!=null?DanmakuSearch.Copy(world):null;
        var stage=road!=null?road.Copy():null;
        float[] immediate=new float[moves.Length], future=new float[moves.Length];
        for(int m=0;m<moves.Length;m++) immediate[m]=future[m]=1.25f;
        int horizon=72+(variant%3)*12;
        for(int i=1;i<=horizon;i++) {
            if(boss!=null)boss.Step(dt,pos);else stage.Step(dt,pos);
            if(i%6!=0)continue;
            var shots=boss!=null?boss.shots:stage.shots;
            var beams=boss!=null?boss.beams:stage.beams;
            for(int m=0;m<moves.Length;m++) {
                Vector2 q=DanmakuSearch.Clamp(pos+moves[m]*(1.9f*dt*Math.Min(24,i)));
                float room=1.25f;
                foreach(var b in shots) {
                    var diff=b.pos-q;
                    if(!b.alive || b.age<b.activationDelay || diff.sqrMagnitude>2.2f)continue;
                    room=Mathf.Min(room,diff.magnitude-b.radius-b.halfLength-.07f);
                }
                foreach(var beam in beams) if(beam.Live) room=Mathf.Min(room,CloudHeaven.SegmentDistance(q,beam.origin,beam.origin+beam.dir*14)-beam.width*.5f-.07f);
                if(stage!=null) foreach(var a in stage.actors) if(a.alive && a.age>=a.definition.entryWarning) room=Mathf.Min(room,(a.pos-q).magnitude-.29f);
                if(i<=24)immediate[m]=Mathf.Min(immediate[m],room);
                else future[m]=Mathf.Min(future[m],room);
            }
        }
        int best=0;float score=float.NegativeInfinity;
        for(int m=0;m<moves.Length;m++) {
            Vector2 q=DanmakuSearch.Clamp(pos+moves[m]*.38f);
            float x=variant==0?0:Mathf.Sin(variant*2)*1.7f;
            float rank=immediate[m]*1.7f+future[m]*1.45f-Mathf.Abs(q.x-x)*.045f-Mathf.Abs(q.y+3.3f)*.055f-(m==0?0:.025f);
            if(immediate[m]<.05f)rank-=2;
            if(rank>score){score=rank;best=m;}
        }
        return moves[best];
    }
    static Vector2 Choose(Vector2 pos,List<DanmakuShot> shots,List<DanmakuBeam> beams,List<StageActor> actors,int strategy) {
        float best=float.NegativeInfinity;
        Vector2 selected=Vector2.zero;
        foreach(var m in moves) {
            float room=1.2f, ahead=1.2f;
            float horizon=.55f + (strategy%3)*.12f;
            Vector2 end=DanmakuSearch.Clamp(pos+m*.38f);
            foreach(var b in shots) {
                Vector2 rel=b.pos-pos;
                if(rel.sqrMagnitude>12) continue;
                Vector2 delta=b.velocity*.2f-(end-pos);
                float pad=b.radius+b.halfLength+.07f;
                room=Mathf.Min(room,Closest(rel,delta)-pad);
                ahead=Mathf.Min(ahead,Closest(rel+delta,b.velocity*(horizon-.2f))-pad);
            }
            foreach(var beam in beams) {
                if(beam.age+horizon<beam.warning)continue;
                ahead=Mathf.Min(ahead,CloudHeaven.SegmentDistance(end,beam.origin,beam.origin+beam.dir*14)-.12f);
            }
            if(actors!=null)foreach(var a in actors)if(a.alive)
                ahead=Mathf.Min(ahead,(a.pos-end).magnitude-.35f);
            float targetX=strategy<3?0:strategy<6?-1.8f:1.8f;
            float score=room*1.55f+ahead*1.8f-Mathf.Abs(end.x-targetX)*.038f-Mathf.Abs(end.y+3.25f)*.07f-(m==Vector2.zero?0:.025f);
            if(room<.06f)score-=2;
            if(score>best){best=score;selected=m;}
        }
        return selected;
    }
    static float Closest(Vector2 a,Vector2 d) {
        float t=Mathf.Clamp01(-Vector2.Dot(a,d)/Mathf.Max(.000001f,d.sqrMagnitude));
        return (a+t*d).magnitude;
    }
}


