using System.Collections.Generic;
using UnityEngine;
public partial class CloudHeaven {
 public DanmakuRegistry danmakuRegistry;public DanmakuDifficulty difficulty=DanmakuDifficulty.Normal;
 public DanmakuDifficulty EffectiveDifficulty=>difficulty>=DanmakuDifficulty.Hard?difficulty:easy?DanmakuDifficulty.Easy:DanmakuDifficulty.Normal;
 public DanmakuWorld danmakuWorld;public bool developerMode,developerPaused,developerInvincible,showDanmakuHitboxes;public int danmakuSeed=2711,danmakuContacts;public float developerSpeed=1;public bool danmakuPrimary=true,danmakuSecondary=true;
 readonly Dictionary<DanmakuShot,STGBullet> danmakuViews=new Dictionary<DanmakuShot,STGBullet>();readonly List<DanmakuShot> staleViews=new List<DanmakuShot>();
 readonly List<LineRenderer> danmakuBeamViews=new List<LineRenderer>();Vector2 danmakuPreviousPlayer;
 public void ResetDanmaku(BulletPattern p){if(!p.design||!danmakuRegistry){danmakuWorld=null;return;}danmakuWorld=new DanmakuWorld();danmakuWorld.bossAmplitude=campaign.Current.bossMoveAmplitude;danmakuWorld.bossFrequency=campaign.Current.bossMoveSpeed;danmakuWorld.Reset(p.design,p.design.Level(EffectiveDifficulty),danmakuRegistry,danmakuSeed);danmakuPreviousPlayer=playerPos;}
 public void ClearDanmakuShots(){if(danmakuWorld!=null){danmakuWorld.ClearShots();}foreach(var view in danmakuViews.Values)view.Hide();danmakuViews.Clear();foreach(var lr in danmakuBeamViews)lr.gameObject.SetActive(false);}
 public void ClearDanmaku(){ClearDanmakuShots();danmakuWorld=null;}
 public bool DanmakuRenderMatches(){if(danmakuWorld==null)return false;foreach(var b in danmakuWorld.shots){STGBullet v;if(!danmakuViews.TryGetValue(b,out v)||!v.active||Vector2.Distance(v.go.transform.position,b.pos)>.0001f||v.renderer.sprite!=b.type.sprite)return false;}return true;}
 void StepDanmaku(float dt){if(danmakuWorld==null||!bossActive||phaseTransition||state!="Boss")return;var w=danmakuWorld;w.primary=danmakuPrimary;w.secondary=danmakuSecondary;int emission=w.emitted;w.Step(dt,playerPos);if(w.emitted>emission)boss.GetComponent<CharacterVisual>().Cast(.18f);bossPos=w.boss;boss.transform.position=bossPos;
  staleViews.Clear();foreach(var pair in danmakuViews)if(!pair.Key.alive){pair.Value.Hide();staleViews.Add(pair.Key);}foreach(var key in staleViews)danmakuViews.Remove(key);
  bool contact=w.Clearance(danmakuPreviousPlayer,playerPos,HitRadius)<0;
  if(contact){if(deathPendingUntil<0&&simulationTime>=invincibleUntil&&simulationTime>=bombUntil){danmakuContacts++;if(!(developerMode&&developerInvincible)){playerHits++;deathPendingUntil=simulationTime+deathbombWindow;Banner("决死窗口 · X",.2f);}}}
  foreach(var b in w.shots){STGBullet view;if(!danmakuViews.TryGetValue(b,out view)){view=SpawnBullet(b.pos,Vector2.zero,false,0,b.radius);if(view==null)continue;view.external=true;danmakuViews[b]=view;}
   RenderDanmakuShot(view,b);
  }
  bool phraseBeam=w.design.timeline&&w.design.timeline.HasPhrases;
  for(int i=0;i<w.beams.Count;i++){if(i>=danmakuBeamViews.Count){var go=new GameObject("PooledDanmakuLaser",typeof(LineRenderer));go.transform.SetParent(transform);var lr=go.GetComponent<LineRenderer>();lr.material=new Material(Shader.Find("Sprites/Default"));lr.positionCount=2;lr.sortingOrder=23;lr.textureMode=LineTextureMode.Tile;var type=danmakuRegistry.Find("Laser");if(type.sprite)lr.material.mainTexture=type.sprite.texture;danmakuBeamViews.Add(lr);}var beam=w.beams[i];var line=danmakuBeamViews[i];line.gameObject.SetActive(true);
   var laser=danmakuRegistry.Find("Laser").sprite;
   var texture=phraseBeam||!laser?Texture2D.whiteTexture:laser.texture;
   if(line.material.mainTexture!=texture)line.material.mainTexture=texture;
   line.startWidth=line.endWidth=beam.Live?beam.width:phraseBeam?.031f:.025f;
   line.startColor=line.endColor=phraseBeam
    ?(beam.Live?new Color(.95f,.98f,1):new Color(.61f,.86f,1,.82f))
    :(beam.Live?new Color(1,.8f,.6f):new Color(1,.4f,.35f,.55f));line.SetPosition(0,beam.origin);line.SetPosition(1,beam.origin+beam.dir*14);}
  for(int i=w.beams.Count;i<danmakuBeamViews.Count;i++)danmakuBeamViews[i].gameObject.SetActive(false);danmakuPreviousPlayer=playerPos;
 }
 static void RenderDanmakuShot(STGBullet view, DanmakuShot shot){
  view.pos=shot.pos;
  view.previous=shot.previous;
  view.radius=shot.radius;
  view.go.transform.position=shot.pos;
  var type=shot.type;
  var sprite=type.animation!=null&&type.animation.Length>0
   ? type.animation[(int)(shot.age*type.animationFPS)%type.animation.Length]
   : type.sprite;
  view.renderer.sprite=sprite;
  view.renderer.color=shot.motion==DanmakuMotion.Curve&&shot.age>shot.turnDelay-.35f&&shot.age<shot.turnDelay
   ? Color.Lerp(shot.color,new Color(1,.8f,.45f),.55f)
   : shot.color;
  if(shot.motion==DanmakuMotion.Recall&&shot.age>=shot.turnDelay-.35f&&shot.age<shot.turnDelay+.38f)
   view.renderer.color=Color.Lerp(shot.color,new Color(.63f,.95f,1),.72f);
  if(sprite){
   Vector2 size=sprite.bounds.size;
   view.go.transform.localScale=new Vector3(type.visualSize.x/size.x,type.visualSize.y/size.y,1);
  }
  float angle=0;
  switch(type.rotationMode){
   case DanmakuRotation.Spin: angle=shot.age*50; break;
   case DanmakuRotation.Fixed: break;
   default: angle=(shot.motion==DanmakuMotion.Recall&&shot.velocity.sqrMagnitude<.0001f?shot.angle:Mathf.Atan2(shot.velocity.y,shot.velocity.x)*Mathf.Rad2Deg)-90; break;
  }
  view.go.transform.rotation=Quaternion.Euler(0,0,angle);
 }
 void OnDrawGizmos(){if(!(developerMode&&showDanmakuHitboxes)||danmakuWorld==null)return;Gizmos.color=Color.green;Gizmos.DrawWireSphere(playerPos,HitRadius);foreach(var b in danmakuWorld.shots){Gizmos.color=Color.red;var axis=b.velocity.normalized*b.halfLength;Gizmos.DrawWireSphere(b.pos-axis,b.radius);if(b.halfLength>0){Gizmos.DrawWireSphere(b.pos+axis,b.radius);Gizmos.DrawLine(b.pos-axis,b.pos+axis);}}}
}

