using System;
using System.Collections.Generic;
using UnityEngine;
// Owned by the combat clock: no coroutine, Invoke or rendering-frame damage.
public class PlayerSpellController {
 public bool active;public int character;public float age,duration,tick;public int cleared,damageTicks;public float damageApplied;
 public readonly Vector2[] orbs=new Vector2[6];public readonly float[] radii=new float[6];public Vector2 beamStart;public float beamWidth;
 readonly List<SpriteRenderer> orbViews=new List<SpriteRenderer>(),sparks=new List<SpriteRenderer>();readonly List<float> sparkAges=new List<float>();LineRenderer beam,beamCore,seal;CloudHeaven g;
 public string State=>!active?"结束":age<.35f?"启动":age<.75f?"展开":age<duration-.4f?"持续":"收束";
 public PlayerSpellController(CloudHeaven game){g=game;}
 SpriteRenderer Sprite(string name,Sprite sprite,int order){var go=new GameObject(name,typeof(SpriteRenderer));go.transform.SetParent(g.transform);var sr=go.GetComponent<SpriteRenderer>();sr.sprite=sprite;sr.sortingOrder=order;return sr;}
 LineRenderer Line(string name,int order){var go=new GameObject(name,typeof(LineRenderer));go.transform.SetParent(g.transform);var lr=go.GetComponent<LineRenderer>();lr.material=new Material(Shader.Find("Sprites/Default"));lr.sortingOrder=order;return lr;}
 public void Begin(int who){Cancel();character=who;duration=who==0?3.1f:3.4f;age=tick=0;cleared=damageTicks=0;damageApplied=0;active=true;
  if(!seal)seal=Line("PlayerSpellSeal",27);seal.positionCount=65;seal.loop=false;seal.startWidth=seal.endWidth=.025f;
  if(!beam){beam=Line("MasterSparkCore",28);beam.positionCount=2;}if(!beamCore){beamCore=Line("MasterSparkInner",29);beamCore.positionCount=2;}beamCore.gameObject.SetActive(who==1);beam.gameObject.SetActive(who==1);seal.gameObject.SetActive(true);
  while(orbViews.Count<6){var sr=Sprite("DreamSealOrb",g.danmakuRegistry.Find("MediumOrb").sprite,28);orbViews.Add(sr);}for(int i=0;i<6;i++){orbViews[i].sprite=g.danmakuRegistry.Find(who==0?"MediumOrb":"Star").sprite;orbViews[i].gameObject.SetActive(true);orbs[i]=g.playerPos;radii[i]=.15f;}
 }
 public void Cancel(){active=false;beamWidth=0;if(beam)beam.gameObject.SetActive(false);if(beamCore)beamCore.gameObject.SetActive(false);if(seal)seal.gameObject.SetActive(false);foreach(var v in orbViews)if(v)v.gameObject.SetActive(false);foreach(var v in sparks)if(v)v.gameObject.SetActive(false);sparkAges.Clear();}
 public void Erase(Vector2 pos){cleared++;int index=sparkAges.Count; // Bounded 72 fragments; visual only, never a hit object.
  if(index>=72)return;if(index>=sparks.Count)sparks.Add(Sprite("SpellEraseFragment",g.danmakuRegistry.Find(character==0?"Amulet":"Star").sprite,26));var sr=sparks[index];sr.gameObject.SetActive(true);sr.transform.position=pos;sr.transform.localScale=Vector3.one*.08f;sr.color=character==0?new Color(1,.6f,.65f,.8f):new Color(1,.9f,.5f,.8f);sparkAges.Add(0);
 }
 public bool Covers(Vector2 p,float extra=0){if(age<.35f)return Vector2.Distance(p,g.playerPos)<1.1f+extra;if(character==0){for(int i=0;i<6;i++)if(Vector2.Distance(p,orbs[i])<radii[i]+extra)return true;return false;}return p.y>=beamStart.y&&Mathf.Abs(p.x-beamStart.x)<beamWidth*.5f+extra;}
 public void Step(float dt){if(!active)return;age+=dt;if(age>1.1f)g.HidePlayerSpellCutin();if(age>=duration){Cancel();return;}float fade=Mathf.Clamp01((duration-age)/.4f);float expand=Mathf.Clamp01((age-.25f)/.5f);
  beamStart=g.playerPos+Vector2.up*.35f;beamWidth=(.25f+1.45f*expand)*fade;
  for(int i=0;i<65;i++){float a=i*360f/64+age*(character==0?45:-65);var p=g.playerPos+DanmakuWorld.Dir(a)*(character==0?.65f:.48f)*(1+.1f*Mathf.Sin(age*10));seal.SetPosition(i,p);}seal.startColor=seal.endColor=character==0?new Color(1,.45f,.5f,.65f*fade):new Color(1,.85f,.35f,.65f*fade);
  if(character==0){for(int i=0;i<6;i++){if(age<.75f)orbs[i]=g.playerPos+DanmakuWorld.Dir(i*60+age*140)*(.15f+age*.9f);else{Vector2 target=g.bossActive?g.bossPos:g.playerPos+Vector2.up*8;foreach(var e in g.enemies)if(e.active){target=e.pos;break;}Vector2 desired=target+DanmakuWorld.Dir(i*60+age*45)*.65f;orbs[i]=Vector2.MoveTowards(orbs[i],desired,5.6f*dt);}radii[i]=(.24f+.25f*expand)*fade;var sr=orbViews[i];sr.transform.position=orbs[i];float diameter=radii[i]*2;sr.transform.localScale=new Vector3(diameter/sr.sprite.bounds.size.x,diameter/sr.sprite.bounds.size.y,1);sr.color=i%2==0?new Color(1,.42f,.5f,.78f*fade):new Color(1,.93f,.8f,.78f*fade);}}
  else {for(int i=0;i<6;i++){var sr=orbViews[i];float y=Mathf.Repeat(age*5+i*1.7f,10);sr.transform.position=beamStart+new Vector2((i%2==0?-1:1)*beamWidth*.42f,y);float size=.15f*fade;sr.transform.localScale=new Vector3(size/sr.sprite.bounds.size.x,size/sr.sprite.bounds.size.y,1);sr.transform.rotation=Quaternion.Euler(0,0,age*95+i*30);sr.color=new Color(1,.85f,.5f,.8f*fade);}beamCore.SetPosition(0,beamStart);beamCore.SetPosition(1,beamStart+Vector2.up*11);beamCore.startWidth=beamCore.endWidth=beamWidth*.28f;beamCore.startColor=beamCore.endColor=new Color(1,1,.94f,.78f*fade);beam.SetPosition(0,beamStart);beam.SetPosition(1,beamStart+Vector2.up*11);beam.startWidth=beam.endWidth=beamWidth;beam.startColor=new Color(1,.92f,.55f,.57f*fade);beam.endColor=new Color(.8f,.78f,1,.38f*fade);}
  for(int i=0;i<sparkAges.Count;i++){sparkAges[i]+=dt;var sr=sparks[i];sr.transform.position+=Vector3.up*dt*.6f;var c=sr.color;c.a=Mathf.Max(0,1-sparkAges[i]/.25f)*.75f;sr.color=c;sr.gameObject.SetActive(sparkAges[i]<.25f);}if(sparkAges.Count>0&&sparkAges.TrueForAll(a=>a>=.25f))sparkAges.Clear();
  g.ErasePlayerSpellBullets(this);tick-=dt;if(tick<=0&&age>=.35f&&age<duration-.25f){tick=.1f;damageTicks++;float damage=character==0?30:38;foreach(var e in g.enemies)if(e.active&&Covers(e.pos,.22f)){g.DamageEnemy(e,damage);damageApplied+=damage;}
   if(g.bossActive&&Covers(g.bossPos,.43f)&&g.PlayerSpellCanDamage){g.DamageBoss(damage);damageApplied+=damage;}
  }
 }
}
