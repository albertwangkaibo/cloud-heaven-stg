using System;
using UnityEngine;
using UnityEngine.UI;
[Serializable] public class StoryLine {
 public string id,character,portrait,expression="Neutral",side="left",text,background,bgm,eventName,eventValue;
}
[Serializable] public class StoryScene {public string id;public StoryLine[] lines;}
[Serializable] public class StoryDatabase {public int version;public StoryScene[] scenes;}
// 独立数据驱动剧情播放器。战斗只接收“播放完成”回调，不把对白写进战斗系统。
public class StoryPlayer : MonoBehaviour {
 public TextAsset script;public ArtCatalog art;public GameObject page;public Image leftPortrait,rightPortrait;
 public Image expressionPortrait;public Text speaker,body,progress,instructions;public Image backdrop;public CloudHeaven game;
 public StoryDatabase database;public StoryScene current;public int index;public bool playing,paused;public int missingAssets;public string lastEvent="";
 Action onComplete;float skipAt,openedAt;bool firstFrame;
 public event Action<string,string> StoryEvent;
 public void Load(){if((database==null||database.scenes==null||database.scenes.Length==0)&&script)database=JsonUtility.FromJson<StoryDatabase>(script.text);}
 public bool Play(string id,Action done){Load();current=null;if(database!=null)foreach(var s in database.scenes)if(s.id==id){current=s;break;}
  if(current==null||current.lines==null||current.lines.Length==0){Debug.LogError("Story scene missing: "+id);return false;}
  onComplete=done;index=0;playing=true;paused=false;page.SetActive(true);leftPortrait.enabled=rightPortrait.enabled=false;openedAt=Time.unscaledTime;skipAt=Time.unscaledTime+.2f;firstFrame=true;Show();return true;
 }
 public bool IsRead=>current!=null&&PlayerPrefs.GetInt("CloudHeaven.Read."+current.id+"."+index,0)==1;
 void Update(){if(!playing)return;if(firstFrame){firstFrame=false;return;}if(Input.GetKeyDown(KeyCode.Escape)){paused=!paused;if(game.music)game.music.PauseTimeline(paused);instructions.text=paused?"剧情已暂停 · Esc继续":"Z / Enter继续 · Ctrl快进 · Space已读快进 · Esc暂停";return;}if(paused)return;
  bool any=Input.GetKey(KeyCode.LeftControl)||Input.GetKey(KeyCode.RightControl);bool read=Input.GetKey(KeyCode.Space)&&IsRead;
  if((any||read)&&Time.unscaledTime>=skipAt){Next();skipAt=Time.unscaledTime+.08f;}else if(Input.GetKeyDown(KeyCode.Z)||Input.GetKeyDown(KeyCode.Return))Next();
 }
 public void Next(){if(!playing||paused)return;PlayerPrefs.SetInt("CloudHeaven.Read."+current.id+"."+index,1);index++;if(index>=current.lines.Length){Finish();return;}Show();}
 public void SkipAll(){if(!playing)return;int guard=100;while(playing&&guard-->0)Next();}
 public void Cancel(){playing=false;paused=false;page.SetActive(false);onComplete=null;}
 void Show(){var l=current.lines[index];speaker.text=l.character;body.text=l.text;progress.text=(index+1)+" / "+current.lines.Length+(IsRead?"  已读":"  未读");if(current.id.EndsWith("_ending"))progress.text=(game.usedContinue?"续关归途":"无续归途")+" / "+progress.text;instructions.text="Z / Enter继续 · Ctrl快进 · Space已读快进 · Esc暂停";
  var profile=CharacterProfile.Find(l.portrait);var sprite=profile?profile.Portrait(l.expression):ResolvePortrait(l.portrait,l.expression);bool right=l.side=="right";var active=right?rightPortrait:leftPortrait;var other=right?leftPortrait:rightPortrait;
  active.sprite=sprite;active.enabled=sprite!=null;other.color=new Color(.55f,.56f,.64f,.68f);active.color=Color.white;
  if(profile){var view=active.GetComponent<PortraitPresenter>();if(view)view.Present(profile,l.expression);}
  if(expressionPortrait){expressionPortrait.sprite=profile?profile.Expression(l.expression):null;expressionPortrait.enabled=expressionPortrait.sprite!=null&&profile&&!profile.HasFullExpression(l.expression);expressionPortrait.rectTransform.anchoredPosition=new Vector2(-245,-30);}
  if(string.IsNullOrEmpty(l.portrait)){leftPortrait.enabled=rightPortrait.enabled=false;}
  if(!string.IsNullOrEmpty(l.background)){var bg=art.Get("Backgrounds/"+l.background);if(bg)backdrop.sprite=bg;else{missingAssets++;Debug.LogWarning("Missing story background "+l.background);}}
  if(!string.IsNullOrEmpty(l.bgm))game.StoryMusic(l.bgm);
  if(!string.IsNullOrEmpty(l.eventName)){lastEvent=l.eventName;StoryEvent?.Invoke(l.eventName,l.eventValue);if(l.eventName=="spell_declare")game.StoryBanner(l.eventValue);}
 }
 Sprite ResolvePortrait(string name,string expression){if(string.IsNullOrEmpty(name))return null;var s=art.Get("Portraits/"+name+"_"+expression)??art.Get("Portraits/"+name)??art.Get("Characters/"+name+"Portrait");if(!s){missingAssets++;Debug.LogWarning("Missing portrait "+name);}return s;}
 void Finish(){playing=false;page.SetActive(false);PlayerPrefs.Save();var done=onComplete;onComplete=null;done?.Invoke();}
}
