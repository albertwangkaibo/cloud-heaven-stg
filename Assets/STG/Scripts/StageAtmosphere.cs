using UnityEngine;
using UnityEngine.UI;
public class StageAtmosphere:MonoBehaviour {
 CloudHeaven g;RawImage far,near;Sprite cached;float visualClock; Sprite moonRoad;Sprite[] landscapes;
 Sprite bambooSpark, bambooFoliage;
 const int DefeatPoolCapacity = 32;
 sealed class DefeatMote {
  public SpriteRenderer View;
  public float Age, Lifetime, Scale;
 }
 readonly System.Collections.Generic.List<DefeatMote> motes = new System.Collections.Generic.List<DefeatMote>(DefeatPoolCapacity);
 void Awake(){g=GetComponent<CloudHeaven>();moonRoad=Resources.Load<Sprite>("STG/Remake/MoonRoad");landscapes=Resources.LoadAll<Sprite>("STG/Remake/SixJourneys");bambooSpark=Resources.Load<Sprite>("STG/Remake/BambooSpark");bambooFoliage=Resources.Load<Sprite>("STG/Remake/BambooFoliage");}
 RawImage Layer(string name,float alpha){var go=new GameObject(name,typeof(RectTransform),typeof(RawImage));go.transform.SetParent(g.background.transform,false);var r=go.GetComponent<RectTransform>();r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;var image=go.GetComponent<RawImage>();image.color=new Color(.75f,.8f,.9f,alpha);image.raycastTarget=false;return image;}
 void LateUpdate(){if(!g||!g.background)return;if(!far){far=Layer("DistantJourneyScroll",.12f);near=Layer("NearJourneyScroll",.09f);}if(g.state!="Title"&&g.state!="Select"){Sprite art=moonRoad;if(g.campaign.Current.stageId!="Campus"){foreach(var scene in landscapes)if(scene.name==g.campaign.Current.stageId){art=scene;break;}}if(art)g.background.sprite=art;}bool stage=g.state=="Stage"||g.state=="Boss"||g.state=="Continue"||g.state=="Reviving"||g.state=="Paused";far.enabled=near.enabled=stage;if(g.state=="Stage"||g.state=="Boss")TickDefeats();if(!stage)return;if(g.background.sprite!=cached){cached=g.background.sprite;far.texture=near.texture=cached?cached.texture:null;visualClock=0;}if(g.state=="Stage")visualClock+=Time.deltaTime;Rect bounds=cached?cached.textureRect:new Rect(0,0,1,1);
  Vector2 textureSize=cached?new Vector2(cached.texture.width,cached.texture.height):Vector2.one;
  float offset=Mathf.Repeat(visualClock*.004f,.06f);
  far.uvRect=new Rect((bounds.x+bounds.width*.03f)/textureSize.x,(bounds.y+bounds.height*offset)/textureSize.y,bounds.width*.94f/textureSize.x,bounds.height*.94f/textureSize.y);
  near.uvRect=new Rect((bounds.x+bounds.width*(.02f+Mathf.Sin(visualClock*.06f)*.01f))/textureSize.x,(bounds.y+bounds.height*Mathf.Repeat(visualClock*.009f,.08f))/textureSize.y,bounds.width*.92f/textureSize.x,bounds.height*.92f/textureSize.y);
 }

 void TickDefeats() {
  foreach (var mote in motes) {
   if (!mote.View.gameObject.activeSelf) continue;
   mote.Age += Time.deltaTime;
   float progress = Mathf.Clamp01(mote.Age / mote.Lifetime);
   mote.View.color = new Color(1, .9f, .65f, (1 - progress) * .65f);
   mote.View.transform.localScale = Vector3.one * mote.Scale * (1 + progress);
   if (progress >= 1) mote.View.gameObject.SetActive(false);
  }
 }

 public void Defeat(Vector2 position, StageRole role, bool midboss) {
  var mote = motes.Find(candidate => !candidate.View.gameObject.activeSelf);
  if (mote == null && motes.Count < DefeatPoolCapacity) {
   var go = new GameObject("FairyDefeatMote", typeof(SpriteRenderer));
   go.transform.SetParent(transform, false);
   var view = go.GetComponent<SpriteRenderer>();
   view.sortingOrder = 24;
   mote = new DefeatMote { View = view };
   motes.Add(mote);
  }
  if (mote == null) {
   mote = motes[0];
   foreach (var candidate in motes)
    if (candidate.Lifetime - candidate.Age < mote.Lifetime - mote.Age) mote = candidate;
  }

  bool elite = midboss || role == StageRole.Elite;
  bool heavy = role == StageRole.Heavy || role == StageRole.Mother;
  var bamboo = g.campaign.Current.stageId == "Bamboo" ? (elite || heavy ? bambooFoliage : bambooSpark) : null;
  mote.View.sprite = bamboo ? bamboo : g.danmakuRegistry.Find("Star").sprite;
  mote.Age = 0;
  mote.Lifetime = elite ? .78f : heavy ? .5f : .27f;
  mote.Scale = elite ? .24f : heavy ? .17f : .13f;
  if (bamboo) mote.Scale *= 1.8f / Mathf.Max(bamboo.bounds.size.x, bamboo.bounds.size.y);
  mote.View.transform.position = position;
  mote.View.transform.localScale = Vector3.one * mote.Scale;
  mote.View.color = new Color(1, .9f, .65f, .65f);
  mote.View.gameObject.SetActive(true);
 }
 public void ClearDefeats() {
  foreach (var mote in motes) mote.View.gameObject.SetActive(false);
 }
}
