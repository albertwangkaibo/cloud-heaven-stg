using System;
using System.Collections.Generic;
using UnityEngine;
// The live game and search simulator call precisely the same emitter, kinetics and clearance code.
public class DanmakuShot {
 public Vector2 pos,previous,velocity;public float age,life=10,radius,halfLength,initialSpeed,angle,turnDelay,turnAngle;public DanmakuMotion motion;public DanmakuType type;public Color color;public int burstCount;public bool alive=true,burstDone;public float turnProgress,acceleration,activationDelay,secondTurnDelay,secondTurnAngle,secondTurnProgress;
}
public class DanmakuBeam {
 public Vector2 origin,dir;public float age,warning,active=.4f,width=.10f;public bool Alive=>age<warning+active;public bool Live=>age>=warning&&Alive;
}
public partial class DanmakuWorld {
 public List<DanmakuWorld> layers;public int sectionIndex=-1;public Vector2 emitterOffset;public float emitterAngle,acceleration,activationDelay,secondTurnDelay,secondTurnAngle;public bool permitFire=true;public float permittedUntil=100000;public int birthBudget=100000;public float birthAreaBudget=100000;
 public string SectionName=>design.timeline?design.timeline.sections[Mathf.Max(0,sectionIndex)].name:"单层";
 public float NextSection=>design.timeline&&sectionIndex+1<design.timeline.sections.Length?design.timeline.sections[sectionIndex+1].start:float.PositiveInfinity;
 public string ActiveEmitters {get{if(layers==null)return design.mechanism.ToString();string text="";for(int i=0;i<layers.Count;i++)if(layers[i].permitFire)text+=design.timeline.emitters[i].name+" ";return text;}}
 public void ClearShots(){foreach(var shot in shots)shot.alive=false;shots.Clear();beams.Clear();if(layers!=null)foreach(var child in layers)child.ClearShots();}
 public void ClearNear(Vector2 center,float radius){foreach(var b in shots)if(Vector2.Distance(b.pos,center)<radius+b.radius)b.alive=false;if(layers!=null)foreach(var child in layers)child.ClearNear(center,radius);}
 void StepTimeline(float dt,Vector2 player){var timeline=design.timeline;currentPlayer=player;time+=dt;int index=timeline.Section(time);if(index!=sectionIndex){if(sectionIndex>=0&&timeline.sections[sectionIndex].exitRule==SpellExitRule.Clear)ClearShots();sectionIndex=index;}var section=timeline.sections[index];bossAmplitude=section.moveAmplitude;bossFrequency=section.moveFrequency;boss=BossAt(time);
  if(layers==null){layers=new List<DanmakuWorld>();for(int i=0;i<timeline.emitters.Length;i++){var cue=timeline.emitters[i];var child=new DanmakuWorld();int difficulty=0;float best=999;for(int d=0;d<design.levels.Length;d++){float delta=Mathf.Abs(design.levels[d].speed-level.speed);if(delta<best){best=delta;difficulty=d;}}child.Reset(cue.pattern,cue.pattern.levels[difficulty],registry,seed+i*17);child.emitterOffset=cue.offset;child.emitterAngle=cue.angle;child.acceleration=cue.acceleration;child.activationDelay=cue.activationDelay;child.secondTurnDelay=cue.secondTurnDelay;child.secondTurnAngle=cue.secondTurnAngle;child.nextFire=cue.start+cue.delay+.3f;layers.Add(child);}}
  int activeCount=shots.Count;float area=0;foreach(var b in shots)area+=Mathf.PI*b.radius*b.radius+b.halfLength*4*b.radius;shots.Clear();beams.Clear();
  for(int i=0;i<layers.Count;i++){var cue=timeline.emitters[i];var child=layers[i];bool selected=Array.IndexOf(section.emitters,i)>=0;child.permitFire=selected&&time>=cue.start&&time<cue.stop&&Mathf.Repeat(time-cue.start+cue.phase,cue.period)<cue.onTime&&activeCount<timeline.maxShots&&area<timeline.maxThreatArea&&child.shots.Count<cue.budget&&(cue.secondary?secondary:primary);child.primary=true;child.secondary=secondary;child.bossAmplitude=section.moveAmplitude;child.bossFrequency=section.moveFrequency;int before=child.shots.Count;float beforeArea=ShotArea(child.shots);child.birthBudget=Mathf.Max(0,Mathf.Min(timeline.maxShots-activeCount,cue.budget-before));child.birthAreaBudget=Mathf.Max(0,timeline.maxThreatArea-area);child.Step(dt,player);activeCount+=child.shots.Count-before;area+=ShotArea(child.shots)-beforeArea;shots.AddRange(child.shots);beams.AddRange(child.beams);}
  emitted=0;foreach(var layer in layers)emitted+=layer.emitted;peak=Mathf.Max(peak,shots.Count);
 }
 public readonly List<DanmakuShot> shots=new List<DanmakuShot>();public readonly List<DanmakuBeam> beams=new List<DanmakuBeam>();
 public DanmakuDesign design;public DanmakuLevel level;public DanmakuRegistry registry;public int seed,volley,peak,emitted;public float time,nextFire,lockedAim;public bool primary=true,secondary=true;public Vector2 boss,currentPlayer=new Vector2(0,-3.7f);public float bossAmplitude=1,bossFrequency=.5f;
 public void Reset(DanmakuDesign d,DanmakuLevel l,DanmakuRegistry r,int randomSeed=2711){design=d;level=l.Copy();registry=r;seed=randomSeed;time=0;nextFire=.3f;volley=peak=emitted=0;sectionIndex=-1;layers=null;shots.Clear();beams.Clear();boss=BossAt(0);}
 public Vector2 BossAt(float t){ // Deliberate small movement at the top; gate walls originate above the screen.
  return new Vector2(Mathf.Sin(t*bossFrequency)*bossAmplitude,3.25f+Mathf.Sin(t*.4f)*.2f);
 }
 public static float ShotArea(List<DanmakuShot> list){float area=0;foreach(var b in list)if(b.alive)area+=Mathf.PI*b.radius*b.radius+b.halfLength*4*b.radius;return area;}
 public static Vector2 Dir(float a)=>new Vector2(Mathf.Cos(a*Mathf.Deg2Rad),Mathf.Sin(a*Mathf.Deg2Rad));
 public void Add(Vector2 pos,float angle,float speed,string id,Color color,DanmakuMotion motion=DanmakuMotion.Linear,float delay=1.6f,float turn=0,int burst=0){var type=registry.Find(id);float threat=Mathf.PI*type.hitboxRadius*type.hitboxRadius+type.halfLength*4*type.hitboxRadius;if(birthBudget<=0||threat>birthAreaBudget)return;if(Vector2.Distance(pos,currentPlayer)<.65f+type.hitboxRadius+type.halfLength)return;birthBudget--;birthAreaBudget-=threat;shots.Add(new DanmakuShot{pos=pos,previous=pos,velocity=Dir(angle+emitterAngle)*speed,initialSpeed=speed,angle=angle,radius=type.hitboxRadius,halfLength=type.halfLength,type=type,color=color,motion=motion==DanmakuMotion.Linear?type.movementBehavior:motion,turnDelay=delay,turnAngle=turn,burstCount=burst,acceleration=acceleration,activationDelay=activationDelay,secondTurnDelay=secondTurnDelay,secondTurnAngle=secondTurnAngle});}
 void Shot(Vector2 o,float a,float speed,DanmakuMotion m=DanmakuMotion.Linear,float turn=0,int burst=0){Add(o,a,speed,design.primaryType,design.primaryColor,m,level.burstDelay,turn,burst);}
 public void Step(float dt,Vector2 player){if(design.timeline){if(design.timeline.HasPhrases)StepPhrase(dt,player);else StepTimeline(dt,player);return;}currentPlayer=player;time+=dt;boss=BossAt(time)+emitterOffset;if(time>=nextFire){nextFire=time+Mathf.Max(.12f,level.interval);if(permitFire&&time%design.cycle<design.cycle-design.rest&&primary&&design.primaryEnabled)Emit(player);volley++;}
  AdvanceShots(dt);
 }
 void AdvanceShots(float dt){
  int n=shots.Count;for(int i=0;i<n;i++){var b=shots[i];if(!b.alive)continue;b.previous=b.pos;b.age+=dt;if(b.age<b.activationDelay)continue;if(b.acceleration!=0)b.velocity=b.velocity.normalized*Mathf.Max(.12f,b.velocity.magnitude+b.acceleration*dt);if(b.secondTurnDelay>0&&b.age>=b.secondTurnDelay){float progress=Mathf.Clamp01((b.age-b.secondTurnDelay)/.7f);b.velocity=(Vector2)(Quaternion.Euler(0,0,b.secondTurnAngle*(progress-b.secondTurnProgress))*b.velocity);b.secondTurnProgress=progress;}
   if(b.motion==DanmakuMotion.HoldRelease){float v=b.age<.8f?Mathf.Lerp(b.initialSpeed,.12f,b.age/.8f):b.age<1.65f?.12f:Mathf.Min(b.initialSpeed*1.4f,.12f+(b.age-1.65f)*1.2f);b.velocity=b.velocity.normalized*v;}
   if(b.motion==DanmakuMotion.Curve&&b.age>=b.turnDelay){float progress=Mathf.Clamp01((b.age-b.turnDelay)/.7f);float delta=progress-b.turnProgress;b.velocity=(Vector2)(Quaternion.Euler(0,0,b.turnAngle*delta)*b.velocity);b.turnProgress=progress;}
   if(b.motion==DanmakuMotion.Recall){
    float brake=Mathf.SmoothStep(0,1,(b.age-b.turnDelay+.35f)/.35f);
    float returnSpeed=Mathf.SmoothStep(0,.72f,(b.age-b.turnDelay-.38f)/.44f);
    b.velocity=Dir(b.angle+emitterAngle)*b.initialSpeed*(1-brake-returnSpeed);
   }
   if(b.motion==DanmakuMotion.Drift){
    float offset=b.turnAngle*Mathf.Sin(Mathf.Min(b.age,b.turnDelay*2)*Mathf.PI/b.turnDelay);
    b.velocity=Dir(b.angle+emitterAngle+offset)*b.initialSpeed;
   }
   b.pos+=b.velocity*dt;
   if(b.motion==DanmakuMotion.Burst&&!b.burstDone&&b.age>=b.turnDelay){b.burstDone=true;b.alive=false;if(secondary&&design.secondaryEnabled)for(int j=0;j<b.burstCount;j++)Add(b.pos,b.angle+j*360f/b.burstCount,level.speed*.8f,design.secondaryType,design.secondaryColor);}
   if(b.age>=b.life||Mathf.Abs(b.pos.x)>5.3f||Mathf.Abs(b.pos.y)>6)b.alive=false;
  }
  foreach(var beam in beams)beam.age+=dt;
  // Pruning is bounded by the cycle; no recursive child splitting.
  shots.RemoveAll(b=>!b.alive);beams.RemoveAll(b=>!b.Alive);peak=Mathf.Max(peak,shots.Count);
 }
 // StageWorld owns the midboss firing clock. Use the same authored motif at rehearsal density.
 public void EmitStageMotif(Vector2 origin, Vector2 player, int beat) {
  boss = origin;
  volley = beat;
  Emit(player);
 }
 void Emit(Vector2 player){emitted++;int n=Mathf.Clamp(level.count,2,48);float sp=level.speed,phase=(time*level.angularSpeed+seed%37),aim=Mathf.Atan2(player.y-boss.y,player.x-boss.x)*Mathf.Rad2Deg;
  switch(design.mechanism){
   case DanmakuMechanism.LanternStreet:
   case DanmakuMechanism.BambooPass:
   case DanmakuMechanism.NinePeaks:
    EmitCurtain(n, sp); break;
   case DanmakuMechanism.BambooWeave:
    EmitBambooWeave(n, sp); break;
   case DanmakuMechanism.MoonReflection:
    for (int i = 0; i < n; i++) {
     float t = i / (float)(n - 1);
     float fan = Mathf.Lerp(-48, 48, t);
     if (Mathf.Abs(fan - 9f * Mathf.Sin(time * .55f)) < 6.5f) continue;
     float pulse = .87f + .13f * Mathf.Cos(t * Mathf.PI * 2);
     int bank = volley % 2 == 0 ? -1 : 1;
     Shot(new Vector2(bank * 1.75f, boss.y), -90 + fan - bank * 12, sp * pulse);
    }
    break;
   case DanmakuMechanism.KilnBloom:
    for (int i = 0; i < n; i++) {
     float theta = 360f * i / n;
     float lobe = .78f + .22f * Mathf.Cos(theta * 5 * Mathf.Deg2Rad);
     Shot(boss, theta + 10 * Mathf.Sin(time * .7f), sp * lobe);
    }
    break;
   case DanmakuMechanism.WindRibbons:
    for (int i = 0; i < n; i++) {
     float x = Mathf.Lerp(-4.2f, 4.2f, i / (float)(n - 1));
     float gust = Mathf.Sin(time * .46f);
     if (IsPassage(x, gust * 1.45f, level.gap)) continue;
     Shot(new Vector2(x, 4.7f), -90 + gust * 3, sp, DanmakuMotion.Curve, -gust * 7);
    }
    break;
   case DanmakuMechanism.RiverTide:
    for (int i = 0; i < n; i++) {
     float x = Mathf.Lerp(-4.2f, 4.2f, i / (float)(n - 1));
     float crest = Mathf.Cos(x * 1.45f + 1.35f * Mathf.Sin(time * .52f));
     if (crest < -.37f) continue;
     Shot(new Vector2(x, 4.3f + crest * .48f), -90, sp * (.97f + crest * .03f));
    }
    break;
   case DanmakuMechanism.Aimed:for(int i=0;i<n;i++)Shot(boss,aim+(i-(n-1)*.5f)*10,sp);break;
   case DanmakuMechanism.Stream:if((emitted-1)%4==0)lockedAim=aim;for(int i=0;i<Mathf.Max(1,n/3);i++)Shot(boss,lockedAim+(i-(Mathf.Max(1,n/3)-1)*.5f)*5,sp);break;
   case DanmakuMechanism.Bait:for(int i=0;i<n;i++)Shot(boss,aim,sp+i*.12f);break;
   case DanmakuMechanism.Fan:for(int i=0;i<n;i++)Shot(boss,-90+(i/(float)(n-1)-.5f)*level.spread,sp);break;
   case DanmakuMechanism.Ring:for(int i=0;i<n;i++)Shot(boss,-90+i*360f/n+volley*8,sp);break;
   case DanmakuMechanism.Spiral:case DanmakuMechanism.CounterSpiral:for(int i=0;i<n;i++){Shot(boss,phase+i*360f/n,sp);if(design.mechanism==DanmakuMechanism.CounterSpiral&&secondary&&design.secondaryEnabled)Add(boss,-phase+i*360f/n,sp*.83f,design.secondaryType,design.secondaryColor);}break;
   case DanmakuMechanism.GateWall:{float gapCenter=Mathf.Sin(Mathf.Floor(time/design.cycle)*.7f)*1.4f;for(int i=0;i<n;i++){float x=Mathf.Lerp(-3.9f,3.9f,i/(float)(n-1));if(Mathf.Abs(x-gapCenter)<level.gap*.5f)continue;Shot(new Vector2(x,4.8f),-90,sp);}break;}
   case DanmakuMechanism.Petals:for(int i=0;i<n;i++){float a=i*360f/n;float v=sp*(.7f+.3f*Mathf.Cos(a*3*Mathf.Deg2Rad));Shot(boss,a+volley*11,v);}break;
   case DanmakuMechanism.SpeedLayers:for(int i=0;i<n;i++)Shot(boss,-90+(i/(float)(n-1)-.5f)*level.spread,sp*(i%2==0?1:.67f));break;
   case DanmakuMechanism.HoldRelease:for(int i=0;i<n;i++)Shot(boss,i*360f/n+phase,sp,DanmakuMotion.HoldRelease);break;
   case DanmakuMechanism.DelayedTurn:for(int i=0;i<n;i++)Shot(boss,-90+(i/(float)(n-1)-.5f)*level.spread,sp,DanmakuMotion.Curve,(i%2==0?1:-1)*28);break;
   case DanmakuMechanism.Burst:for(int i=0;i<Mathf.Min(n,3);i++)Shot(boss,-110+i*20,sp,DanmakuMotion.Burst,0,Mathf.Clamp(level.burstCount,3,8));break;
   case DanmakuMechanism.TwinEmitters:for(int e=-1;e<=1;e+=2)for(int i=0;i<n;i++)Shot(new Vector2(e*2.5f,4),-90+e*18+(i/(float)(n-1)-.5f)*level.spread,sp);break;
   case DanmakuMechanism.WarningLaser:{
    int beamsPerVolley=Mathf.Clamp(level.count,1,2);
    for(int i=0;i<beamsPerVolley;i++){
     float angle=aim+(i-(beamsPerVolley-1)*.5f)*24;
     beams.Add(new DanmakuBeam{origin=boss,dir=Dir(angle),warning=level.warning,width=registry.Find("Laser").hitboxRadius*2});
    }
    break;
   }
   case DanmakuMechanism.LargeOrbs:for(int i=0;i<Mathf.Min(n,4);i++)Shot(new Vector2(-3.2f+i*6.4f/(Mathf.Min(n,4)-1),4.6f),-90,sp);break;
   case DanmakuMechanism.Rhythm:if(volley%4==3)break;for(int i=0;i<(volley%4==0?n:Mathf.Max(2,n/2));i++)Shot(boss,-90+(i/(float)Mathf.Max(1,(volley%4==0?n:Mathf.Max(2,n/2))-1)-.5f)*level.spread,sp);break;
  }
 }
 // The opening and its bordering bullets are sampled from the same row.
 static bool IsPassage(float x, float gate, float width) {
  float distance = Mathf.Abs(x - gate);
  return distance < width * .55f || Mathf.Abs(distance - 3.0f) < width * .38f;
 }
 void EmitBambooWeave(int count, float speed) {
  // Both banks open away from the gap. The next row changes the entrance gradually.
  float beat = time * level.angularSpeed * Mathf.Deg2Rad + (seed % 37 - 13) * .015f;
  float gate = 1.35f * Mathf.Sin(beat);
  for (int i = 0; i < count; i++) {
   float x = Mathf.Lerp(-4.15f, 4.15f, i / (float)(count - 1));
   if (IsPassage(x, gate, level.gap)) continue;
   float distance = Mathf.Abs(x - gate);
   float y = 4.72f - .28f * distance - .24f * ((i + emitted) % 2);
   float heading = -90 + Mathf.Sign(x - gate) * level.spread;
   Shot(new Vector2(x, y), heading, speed);
  }
 }
 void EmitCurtain(int count, float speed) {
  bool bamboo = design.mechanism == DanmakuMechanism.BambooPass;
  bool peaks = design.mechanism == DanmakuMechanism.NinePeaks;
  float beat = time * level.angularSpeed * Mathf.Deg2Rad;
  float gate = bamboo ? 2.1f * Mathf.Sin(beat) : 1.55f * Mathf.Sin(beat * .8f);
  for (int i = 0; i < count; i++) {
   float x = Mathf.Lerp(-4.15f, 4.15f, i / (float)(count - 1));
   if (IsPassage(x, gate, level.gap)) continue;
   float y = 4.65f;
   if (peaks) y -= .95f * Mathf.PingPong((x + 4.15f) * .8f + time * .35f, 1);
   if (bamboo) y -= .35f * Mathf.Abs(x - gate);
   if (!bamboo && !peaks) y -= (i % 2) * .34f;
   Shot(new Vector2(x, y), -90, speed);
  }
 }
 public static float Clearance(DanmakuShot b,Vector2 previous,Vector2 current,float radius){if(b.age<b.activationDelay)return 999;Vector2 relativeA=b.previous-previous,relativeB=b.pos-current;float d=CloudHeaven.SegmentDistance(Vector2.zero,relativeA,relativeB);if(b.type.hitboxShape==DanmakuHitShape.Capsule){var axis=(b.motion==DanmakuMotion.Recall?Dir(b.angle):b.velocity.normalized)*b.halfLength;d=Mathf.Min(d,CloudHeaven.SegmentDistance(Vector2.zero,relativeA-axis,relativeA+axis));d=Mathf.Min(d,SegmentSegment(relativeA-axis,relativeB-axis,Vector2.zero,Vector2.zero));d=Mathf.Min(d,SegmentSegment(relativeA+axis,relativeB+axis,Vector2.zero,Vector2.zero)); d=Mathf.Min(d,CloudHeaven.SegmentDistance(Vector2.zero,relativeB-axis,relativeB+axis)); // swept convex hull interior
   if(PointInQuad(Vector2.zero,relativeA-axis,relativeA+axis,relativeB+axis,relativeB-axis))d=0;
  }return d-radius-b.radius;}
 static bool PointInQuad(Vector2 p,Vector2 a,Vector2 b,Vector2 c,Vector2 d){float x=Cross(b-a,p-a),y=Cross(c-b,p-b),z=Cross(d-c,p-c),w=Cross(a-d,p-d);return (x>0&&y>0&&z>0&&w>0)||(x<0&&y<0&&z<0&&w<0);}
 static float Cross(Vector2 a,Vector2 b)=>a.x*b.y-a.y*b.x;
 static float SegmentSegment(Vector2 a,Vector2 b,Vector2 c,Vector2 d){ // Only endpoints needed for degenerate query; general intersection included.
  float x=Cross(b-a,c-a),y=Cross(b-a,d-a),z=Cross(d-c,a-c),w=Cross(d-c,b-c);if(x*y<0&&z*w<0)return 0;return Mathf.Min(Mathf.Min(CloudHeaven.SegmentDistance(a,c,d),CloudHeaven.SegmentDistance(b,c,d)),Mathf.Min(CloudHeaven.SegmentDistance(c,a,b),CloudHeaven.SegmentDistance(d,a,b)));}
 public float Clearance(Vector2 from,Vector2 to,float radius){float min=999;foreach(var b in shots)if(b.alive)min=Mathf.Min(min,Clearance(b,from,to,radius));foreach(var beam in beams)if(beam.Live)min=Mathf.Min(min,SegmentSegment(from,to,beam.origin,beam.origin+beam.dir*14)-radius-beam.width*.5f);return min;}
}

