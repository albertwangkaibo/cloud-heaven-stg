using System.Collections.Generic;
using UnityEngine;
public class StageActor {
 public int id,eventId,volley,completedVolleys;public StageEnemyDefinition definition;public StageLevel level;public Vector2 origin,pos;public float age,hp,nextFire;public bool alive=true,midboss,rewarded;public DanmakuWorld attack;
 public string State=>age<definition.entryWarning?"Entry":!midboss&&age>definition.lifetime-2?"Leaving":"Attack";
 public StageActor Copy(){var a=(StageActor)MemberwiseClone();a.attack=DanmakuSearch.Copy(attack);return a;}
}
// Shared deterministic full-stage model: includes spawn order, overlap, timed midboss and legal early-clear waits.
public class StageWorld {
 public StageTimeline timeline;public DanmakuRegistry registry;public DanmakuDifficulty difficulty;public float clock,totalTime,waitTime;public int eventIndex,nextId,spawned,peakEnemies,peakShots,midbosses,earlyAwards;public bool waiting,complete;public int waitEvent=-1;float exitTime,calmTime;
 public readonly List<StageActor> actors=new List<StageActor>();public readonly List<DanmakuShot> shots=new List<DanmakuShot>();public readonly List<DanmakuBeam> beams=new List<DanmakuBeam>();
 public StageWorld(StageTimeline stage,DanmakuRegistry r,DanmakuDifficulty d){timeline=stage;registry=r;difficulty=d;}
 static DanmakuDesign inert;public static DanmakuDesign Inert {get{if(!inert){inert=ScriptableObject.CreateInstance<DanmakuDesign>();inert.cycle=1000;inert.rest=0;}return inert;}}
 public StageWorld Copy(){var w=new StageWorld(timeline,registry,difficulty){clock=clock,totalTime=totalTime,waitTime=waitTime,exitTime=exitTime,calmTime=calmTime,eventIndex=eventIndex,nextId=nextId,spawned=spawned,waiting=waiting,waitEvent=waitEvent,complete=complete,peakEnemies=peakEnemies,peakShots=peakShots,midbosses=midbosses,earlyAwards=earlyAwards};foreach(var a in actors)w.actors.Add(a.Copy());w.Aggregate();return w;}
 public void ClearShots(){foreach(var a in actors)a.attack.ClearShots();shots.Clear();beams.Clear();}
 public void Kill(int id){var actor=actors.Find(a=>a.id==id);if(actor!=null)Kill(actor);}
 public void Kill(StageActor actor){
  actor.alive=false;
  foreach(var beam in actor.attack.beams)beam.age=beam.warning+beam.active;
 }
 public void Step(float dt,Vector2 player){totalTime+=dt;
  if(waiting){waitTime+=dt;bool living=actors.Exists(a=>a.alive&&a.eventId==waitEvent);if(!living||waitTime>=timeline.events[waitEvent].waitTimeout){if(living){foreach(var a in actors)if(a.eventId==waitEvent){a.alive=false;a.attack.ClearShots();}}else if(waitTime<timeline.events[waitEvent].waitTimeout)earlyAwards++;waiting=false;waitTime=0;}}
  else clock+=dt;
  while(!waiting&&eventIndex<timeline.events.Length&&clock>=timeline.events[eventIndex].at){int i=eventIndex++;var ev=timeline.events[i];if(ev.enemy)Spawn(ev,i,player);if(ev.waitForClear||ev.midboss){waiting=true;waitEvent=i;waitTime=0;}}
  int active=0;int shotTotal=shots.Count;float area=DanmakuWorld.ShotArea(shots);foreach(var a in actors){if(a.alive){a.age+=dt;active++;a.pos=Position(a);if(a.age>=a.definition.lifetime&&!a.midboss)a.alive=false;}
   a.attack.permitFire=false;a.attack.currentPlayer=player;int oldCount=a.attack.shots.Count;float oldArea=DanmakuWorld.ShotArea(a.attack.shots);a.attack.birthBudget=Mathf.Max(0,timeline.maxBullets-shotTotal);a.attack.birthAreaBudget=Mathf.Max(0,timeline.threatArea-area);if(!a.alive){a.attack.secondary=false;foreach(var beam in a.attack.beams)beam.age=beam.warning+beam.active;}
   a.attack.Step(dt,player);
   if(a.alive&&a.age>=a.nextFire&&a.age>=a.definition.entryWarning&&a.State!="Leaving"){a.nextFire=a.age+a.level.shotInterval;
    int shotCount=a.attack.shots.Count,beamCount=a.attack.beams.Count;
    Emit(a,player,shotTotal);
    a.volley++;
    if(a.attack.shots.Count>shotCount||a.attack.beams.Count>beamCount)a.completedVolleys++;}
   shotTotal+=a.attack.shots.Count-oldCount;area+=DanmakuWorld.ShotArea(a.attack.shots)-oldArea;
  }
  Aggregate();
  peakEnemies=Mathf.Max(peakEnemies,active);
  peakShots=Mathf.Max(peakShots,shots.Count);
  bool hasEnemies=actors.Exists(actor=>actor.alive);
  if(eventIndex==timeline.events.Length&&!waiting&&!hasEnemies)exitTime+=dt;else exitTime=0;
  if(eventIndex>0&&eventIndex<timeline.events.Length&&!waiting&&!hasEnemies&&shots.Count==0&&beams.Count==0){
   calmTime+=dt;
   // The schedule is the latest start. A cleared field gets a short recovery beat before the next cue.
   float recovery=timeline.events[eventIndex-1].reward?2.4f:1.65f;
   if(calmTime>=recovery)clock=Mathf.Max(clock,timeline.events[eventIndex].at);
  }else calmTime=0;
  complete=!waiting&&(clock>=timeline.duration||exitTime>=timeline.exitRecovery);
  actors.RemoveAll(a=>!a.alive&&a.attack.shots.Count==0&&a.attack.beams.Count==0);
 }
 public void Spawn(StageEvent ev,int index,Vector2 player){var l=ev.enemy.levels[(int)difficulty];int n=ev.midboss?1:l.count;for(int i=0;i<n&&actors.FindAll(a=>a.alive).Count<timeline.maxEnemies;i++){float centered=i-(n-1)*.5f;Vector2 pos=ev.origin+new Vector2(centered*ev.spacing,0);if(ev.formation==StageFormation.V)pos.y+=Mathf.Abs(centered)*.5f;if(ev.formation==StageFormation.Mirror)pos=new Vector2(i%2==0?-3.7f:3.7f,4.2f-i*.4f);if(ev.formation==StageFormation.SemiCircle)pos=ev.origin+DanmakuWorld.Dir(15+i*150f/Mathf.Max(1,n-1))*2;if(ev.formation==StageFormation.Cross)pos=new Vector2(i%2==0?-3.9f:3.9f,4.7f-i*.35f);if(Vector2.Distance(pos,player)<1.2f)continue;var a=new StageActor{id=nextId++,eventId=index,definition=ev.enemy,level=l,origin=pos,pos=pos,hp=l.hp,midboss=ev.midboss,nextFire=ev.enemy.entryWarning+i*.19f};a.attack=new DanmakuWorld();a.attack.Reset(Inert,new DanmakuLevel{interval=1000,speed=l.bulletSpeed},registry,2711+a.id);if(ev.midboss && ev.enemy.signature){
    var signature=ev.enemy.signature;
    var level=signature.Level(difficulty).Copy();
    level.count=Mathf.Clamp(Mathf.RoundToInt(level.count*.65f),6,18);
    level.speed=l.bulletSpeed;
    a.attack.Reset(signature,level,registry,2711+a.id);
   }
   a.attack.permitFire=false;actors.Add(a);spawned++;}if(ev.midboss)midbosses++;}
 public static Vector2 Position(StageActor a){
  float t=a.age*a.level.moveSpeed;
  if(a.midboss)return a.origin+new Vector2(Mathf.Sin(t*.7f)*.45f,-Mathf.Min(t,2.1f));
  float sign=a.origin.x>0?-1:1;switch(a.definition.path){case StagePath.Down:return a.origin+new Vector2(0,-t);case StagePath.Across:return a.origin+new Vector2(sign*t*1.8f,-t*.3f);case StagePath.Diagonal:return a.origin+new Vector2(sign*t*.8f,-t);case StagePath.Sine:return a.origin+new Vector2(Mathf.Sin(t*1.5f)*.75f,-t*.8f);case StagePath.SCurve:return a.origin+new Vector2(Mathf.Sin(t)*1.6f,-t*.65f);case StagePath.Bezier:{float u=Mathf.Clamp01(a.age/a.definition.lifetime);Vector2 b=new Vector2(-a.origin.x,1),c=new Vector2(sign*2,-5.8f);return (1-u)*(1-u)*a.origin+2*(1-u)*u*b+u*u*c;}case StagePath.SwitchLane:
    float turn=Mathf.SmoothStep(0,1,(t-1.25f)/2.3f);
    return a.origin+new Vector2(sign*(turn*2.35f+Mathf.Max(0,t-3.5f)*.45f),-t*.59f);
   case StagePath.BankHover:
    return a.origin+new Vector2(sign*.62f*Mathf.Sin(t*.72f),-Mathf.Min(t*.76f,1.36f)-Mathf.Max(0,t-4.8f)*.92f);
   case StagePath.Arc:return a.origin+new Vector2(sign*Mathf.Sin(t*.5f)*2,-t*.7f);default:return a.origin+new Vector2(Mathf.Sin(t*.7f)*.35f,-Mathf.Min(t,2.1f)-Mathf.Max(0,t-6)*1.5f);}}
 void Emit(StageActor a,Vector2 player,int shotTotal){var w=a.attack;var l=a.level;int n=l.shotCount;float aim=Mathf.Atan2(player.y-a.pos.y,player.x-a.pos.x)*Mathf.Rad2Deg;string type=a.definition.bullet;float speed=l.bulletSpeed;w.birthBudget=Mathf.Min(14,Mathf.Max(0,timeline.maxBullets-shotTotal));w.birthAreaBudget=Mathf.Min(.6f,w.birthAreaBudget);
  if(a.midboss && a.definition.signature && a.volley%3!=2){
   w.birthBudget=Mathf.Min(18,Mathf.Max(0,timeline.maxBullets-shotTotal));
   w.EmitStageMotif(a.pos,player,a.volley);
   return;
  }
  switch(a.definition.role){
   case StageRole.Courier:
    if(a.volley>=2)break;
    w.Add(a.pos,aim,speed,"JadeArrow",Color.white);
    if(a.volley==0&&difficulty>=DanmakuDifficulty.Normal)
     w.Add(a.pos,aim+(a.origin.x>0?15:-15),speed*.72f,type,Color.white);
    break;
   case StageRole.CrossPair:
    if(a.volley%3==2)break;
    int crossSide=a.origin.x>0?-1:1;
    for(int arm=-1;arm<=1;arm+=2)
     w.Add(a.pos+Vector2.right*arm*.25f,-90+crossSide*19+arm*14,speed*(arm>0?1:.82f),
      arm>0?type:"DewDrop",Color.white,DanmakuMotion.Drift,crossSide*arm*17,1.4f);
    break;
   case StageRole.WakeKeeper:
    if(a.volley%2==0){
     w.Add(a.pos,-107,speed*.74f,type,Color.white,DanmakuMotion.HoldRelease);
     w.Add(a.pos,-73,speed*.74f,type,Color.white,DanmakuMotion.HoldRelease);
    }else{
     w.Add(a.pos,aim,speed*1.08f,"JadeArrow",Color.white);
    }
    break;
   case StageRole.Flyby:
    float lean = a.id % 2 == 0 ? 12 : -12;
    for (int i = 0; i < Mathf.Max(1,n-1); i++)
     w.Add(a.pos, -90 + lean + (i-(n-2)*.5f)*9, speed, type, Color.white);
    w.Add(a.pos,-90,speed*.72f,type,Color.white);
    break;
   case StageRole.Sniper:
    w.Add(a.pos,aim,speed,type,Color.white);
    w.Add(a.pos,aim,speed*.72f,"Needle",Color.white);
    if(difficulty>=DanmakuDifficulty.Normal&&a.volley%2==1)w.Add(a.pos,aim+11,speed*.94f,type,Color.white);
    break;
   case StageRole.Fixed:
   case StageRole.Formation:
    float skew=a.definition.role==StageRole.Formation?(a.id%2==0?-10:10):a.volley%2==0?-10:10;
    for(int i=0;i<n;i++)w.Add(a.pos,-90+(i-(n-1)*.5f)*20+skew,speed*(i%2==0?1:.77f),type,Color.white);
    break;
   case StageRole.SideRush:
    for(int i=0;i<n;i++)w.Add(a.pos,-90+(i-(n-1)*.5f)*17,speed*(i%2==0?1:.8f),type,Color.white,DanmakuMotion.Curve,1.2f,a.origin.x>0?-22:22);
    break;
   case StageRole.Heavy:
   case StageRole.Elite:
    if(a.volley%3==1){
     int spokes=Mathf.Clamp(n+5,6,12);
     for(int i=0;i<spokes;i++)w.Add(a.pos,-90+i*360f/spokes+a.volley*13,speed*.77f,type,Color.white);
    }else{
     w.Add(a.pos,aim,speed,"Rice",Color.white);
     w.Add(a.pos,aim-17,speed*.72f,type,Color.white);
     w.Add(a.pos,aim+17,speed*.72f,type,Color.white);
    }
    break;
   case StageRole.Summoner:
    for(int side=-1;side<=1;side+=2){
     Vector2 origin=a.pos+Vector2.right*side*.65f;
     w.Add(origin,-90+side*20,speed,type,Color.white,DanmakuMotion.HoldRelease);
     w.Add(origin,-90+side*34,speed*.82f,type,Color.white);
    }
    break;
   case StageRole.Mother:
    int burst=difficulty==DanmakuDifficulty.Lunatic?7:6;
    w.Add(a.pos,a.volley%2==0?-76:-104,speed,type,Color.white,DanmakuMotion.Burst,1.5f,0,burst);
    w.Add(a.pos,-90,speed*1.1f,"Needle",Color.white);
    break;
   case StageRole.Laser:
    if(Vector2.Distance(a.pos,player)>1.3f)
     w.beams.Add(new DanmakuBeam{origin=a.pos,dir=DanmakuWorld.Dir(aim),warning=1.65f,width=.09f});
    break;
   case StageRole.Control:
    for(int i=0;i<3;i++)w.Add(a.pos,-120+i*30,speed*.65f,type,Color.white,DanmakuMotion.HoldRelease);
    w.Add(a.pos,-90+Mathf.Sin(a.volley*1.1f)*24,speed,"Scale",Color.white);
    break;
  }
 }
 public void Aggregate(){shots.Clear();beams.Clear();foreach(var a in actors){shots.AddRange(a.attack.shots);beams.AddRange(a.attack.beams);}}
 public float Clearance(Vector2 from,Vector2 to,float radius){float min=999;foreach(var a in actors){min=Mathf.Min(min,a.attack.Clearance(from,to,radius));if(a.alive&&a.age>=a.definition.entryWarning)min=Mathf.Min(min,CloudHeaven.SegmentDistance(a.pos,from,to)-.22f-radius);}return min;}
}
