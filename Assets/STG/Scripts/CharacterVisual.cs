using UnityEngine;
[RequireComponent(typeof(SpriteRenderer))]
public class CharacterVisual : MonoBehaviour {
 public CharacterProfile profile;public string currentState="";
 Animator animator;SpriteRenderer rendererComponent,glow,circle;float hitUntil,castUntil,appearAt;bool defeated;
 float flightAge;
 int flightSide, flightFrame, brakeSide, brakeFrame;
 bool fixedFlight;
 public void Bind(CharacterProfile value){profile=value;hitUntil=0;rendererComponent=GetComponent<SpriteRenderer>();animator=GetComponent<Animator>();if(!animator)animator=gameObject.AddComponent<Animator>();animator.enabled=value.controller&&!fixedFlight;animator.runtimeAnimatorController=value.controller;animator.updateMode=AnimatorUpdateMode.Normal;animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;rendererComponent.sprite=value.idle[0];currentState="";Play("Idle");}
 void Awake(){if(profile)Bind(profile);}
 void OnEnable(){defeated=false;hitUntil=castUntil=0;appearAt=Time.time;if(profile&&animator){currentState="";Play("Idle");}}
 void Update(){if(!profile||profile.characterId=="Reimu"||profile.characterId=="Marisa"||defeated)return;
  if(!profile.controller){int frame=Mathf.FloorToInt((Time.time-appearAt)*9f);rendererComponent.sprite=profile.idle[frame%profile.idle.Length];return;}
  Play(Time.time<hitUntil?"Hit":Time.time<castUntil?"Cast":"Idle");}
 public void Cast(float seconds=.38f){castUntil=Time.time+seconds;Play("Cast");}
 public void Hit(){
  if(!profile||profile.disableHitReaction)return;
  hitUntil=Time.time+.075f;
  Play("Hit");
 }
 public void Defeat(){defeated=true;Play("Defeated");}
 public void ResetFlight() {
  fixedFlight=true;
  if(animator)animator.enabled=false;
  flightAge=0;
  flightSide=flightFrame=brakeSide=brakeFrame=0;
  currentState="";
  StepFlight(0,0,false,false,false);
 }
 public void StepFlight(float dt,float horizontal,bool focus,bool casting,bool hit) {
  if(!fixedFlight||!profile)return;
  int side=horizontal<-.1f?-1:horizontal>.1f?1:0;
  if(side==0&&flightSide!=0&&!casting&&!hit){
   brakeSide=flightSide;
   // Finish from the last displayed phase, then wind back toward neutral.
   brakeFrame=Mathf.Min(2,flightFrame);
  }
  if(side!=0||casting||hit)brakeSide=0;
  flightSide=side;
  bool braking=brakeSide!=0;
  string next=hit?"Hit":casting?"Cast":side<0?"MoveLeft":side>0?"MoveRight":
   braking?(brakeSide<0?"BrakeLeft":"BrakeRight"):focus?"Focus":"Idle";
  float age=next==currentState?flightAge+dt:0;
  if(braking&&age>=.14f){
   brakeSide=0;
   braking=false;
   next=focus?"Focus":"Idle";
   age=0;
  }
  currentState=next;
  flightAge=age;
  int lean=braking?brakeSide:side;
  var frames=hit?profile.hit:casting?profile.cast:lean<0?profile.moveLeft:lean>0?profile.moveRight:profile.idle;
  if(frames==null||frames.Length==0)frames=profile.idle;
  if(frames==null||frames.Length==0)return;
  float rate=hit?28:casting?12:focus?7:lean!=0?15:9;
  int index=braking?Mathf.RoundToInt(Mathf.Lerp(brakeFrame,0,age/.14f)):(int)(age*rate);
  flightFrame=hit||casting||braking?Mathf.Min(index,frames.Length-1):index%frames.Length;
  rendererComponent.sprite=frames[flightFrame];
 }
 void LateUpdate(){if(!profile||!rendererComponent||profile.characterId=="Reimu"||profile.characterId=="Marisa"||defeated)return;
  float alpha=Mathf.Clamp01((Time.time-appearAt)/.35f);rendererComponent.color=Time.time<hitUntil&&Mathf.Repeat(Time.time*30,1)<.5f?new Color(1,.38f,.52f,alpha):new Color(1,1,1,alpha);
  if(!glow){var child=new GameObject("CastGlow",typeof(SpriteRenderer));child.transform.SetParent(transform,false);child.transform.localScale=Vector3.one*1.17f;glow=child.GetComponent<SpriteRenderer>();}
  glow.sprite=rendererComponent.sprite;glow.sortingOrder=rendererComponent.sortingOrder-1;glow.enabled=Time.time<castUntil;var tint=profile.spellColor;tint.a=.22f+.08f*Mathf.Sin(Time.time*15);glow.color=tint;
  if(!circle){var child=new GameObject("SpellMagicCircle",typeof(SpriteRenderer));child.transform.SetParent(transform,false);circle=child.GetComponent<SpriteRenderer>();var catalog=Resources.Load<ArtCatalog>("STG/ArtCatalog");circle.sprite=catalog?catalog.Get("Effects/MagicCircle"):null;circle.sortingOrder=rendererComponent.sortingOrder-2;}
  circle.enabled=circle.sprite&&Time.time<castUntil;circle.transform.localRotation=Quaternion.Euler(0,0,Time.time*32);circle.transform.localScale=Vector3.one*1.8f;tint.a=.32f;circle.color=tint;
 }
 public void Play(string state){if(fixedFlight)return;if(!profile||!gameObject.activeInHierarchy){currentState="";return;}if(currentState==state)return;currentState=state;if(animator&&animator.runtimeAnimatorController)animator.Play(state,0,0);}
}
