using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
// Branch only over legal movement commands. Rebuild each branch's short future using the same pure core.
public static class DanmakuSearch {
 public class Result {public bool success;public float survived,minClearance=999,dangerTime,maxSpeed;public int peak,collisions;public List<Vector2> path=new List<Vector2>();public List<Vector2> commands=new List<Vector2>();}
 static readonly Vector2[] Moves={Vector2.zero,Vector2.left,Vector2.right,Vector2.up,Vector2.down,new Vector2(-1,1).normalized,new Vector2(1,1).normalized,new Vector2(-1,-1).normalized,new Vector2(1,-1).normalized};
 public static Result Run(DanmakuDesign design,DanmakuLevel level,DanmakuRegistry registry,float duration,int seed,Vector2 start,float playerSpeed=1.9f,float hitRadius=.07f,float bossAmplitude=1,float bossFrequency=.5f){
  var w=new DanmakuWorld();w.bossAmplitude=bossAmplitude;w.bossFrequency=bossFrequency;w.Reset(design,level,registry,seed);var result=new Result();Vector2 pos=start;result.path.Add(pos);const float dt=1f/120f;const int commandTicks=24; // 200ms reaction/action dwell, never frame-perfect twitching
  while(w.time<duration){Vector2 bestMove=Vector2.zero;float best=-999;bool found=false;
   foreach(var move in Moves){var sim=Copy(w);Vector2 test=pos;float clearance=999;bool safe=true;for(int t=0;t<commandTicks;t++){var next=Clamp(test+move*playerSpeed*dt);sim.Step(dt,next);clearance=Mathf.Min(clearance,sim.Clearance(test,next,hitRadius+.035f));if(clearance<0){safe=false;break;}test=next;}
    if(!safe)continue;
    // Look ahead at a stationary endpoint, then one additional movement segment. Keeping room avoids edge traps.
    float future=999;for(int t=0;t<48;t++){sim.Step(dt,test);future=Mathf.Min(future,sim.Clearance(test,test,hitRadius+.035f));}
    float score=Mathf.Min(clearance,1.2f)*2+Mathf.Clamp(future,-1,1)*1.4f-Mathf.Abs(test.x)*.025f-Mathf.Abs(test.y+3.1f)*.05f-(move==Vector2.zero?0:.025f);
    if(score>best){best=score;bestMove=move;found=true;}
   }
   if(!found){result.success=false;result.survived=w.time;return result;}
   for(int t=0;t<commandTicks&&w.time<duration;t++){Vector2 next=Clamp(pos+bestMove*playerSpeed*dt);w.Step(dt,next);float c=w.Clearance(pos,next,hitRadius);if(c<result.minClearance){result.minClearance=c;result.dangerTime=w.time;}if(c<0){result.collisions++;result.survived=w.time;return result;}result.maxSpeed=Mathf.Max(result.maxSpeed,(next-pos).magnitude/dt);pos=next;}
   result.path.Add(pos);result.commands.Add(bestMove);result.peak=Mathf.Max(result.peak,w.peak);
  }result.success=true;result.survived=w.time;return result;
 }
 public static Vector2 Clamp(Vector2 p)=>new Vector2(Mathf.Clamp(p.x,-3.85f,3.85f),Mathf.Clamp(p.y,-4.55f,4.5f));
 public static DanmakuWorld Copy(DanmakuWorld w){var s=new DanmakuWorld{sectionIndex=w.sectionIndex,birthBudget=w.birthBudget,birthAreaBudget=w.birthAreaBudget,emitterOffset=w.emitterOffset,emitterAngle=w.emitterAngle,acceleration=w.acceleration,activationDelay=w.activationDelay,secondTurnDelay=w.secondTurnDelay,secondTurnAngle=w.secondTurnAngle,permitFire=w.permitFire,primary=w.primary,secondary=w.secondary,design=w.design,level=w.level,registry=w.registry,seed=w.seed,emitted=w.emitted,time=w.time,nextFire=w.nextFire,lockedAim=w.lockedAim,volley=w.volley,boss=w.boss,currentPlayer=w.currentPlayer,bossAmplitude=w.bossAmplitude,bossFrequency=w.bossFrequency};if(w.layers!=null){s.layers=new List<DanmakuWorld>();foreach(var child in w.layers)s.layers.Add(Copy(child));foreach(var child in s.layers){s.shots.AddRange(child.shots);s.beams.AddRange(child.beams);}return s;}foreach(var b in w.shots)s.shots.Add(new DanmakuShot{pos=b.pos,previous=b.previous,velocity=b.velocity,age=b.age,life=b.life,radius=b.radius,halfLength=b.halfLength,initialSpeed=b.initialSpeed,angle=b.angle,turnDelay=b.turnDelay,turnAngle=b.turnAngle,motion=b.motion,type=b.type,color=b.color,burstCount=b.burstCount,alive=b.alive,burstDone=b.burstDone,turnProgress=b.turnProgress,acceleration=b.acceleration,activationDelay=b.activationDelay,secondTurnDelay=b.secondTurnDelay,secondTurnAngle=b.secondTurnAngle,secondTurnProgress=b.secondTurnProgress});foreach(var b in w.beams)s.beams.Add(new DanmakuBeam{origin=b.origin,dir=b.dir,age=b.age,warning=b.warning,active=b.active,width=b.width});return s;}
}
