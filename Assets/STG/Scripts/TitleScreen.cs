using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
[Serializable]public class TitleMenuEntry {public string id;public RectTransform root;public TextMeshProUGUI label;public CanvasGroup group;public Vector2 home;public bool available=true;}
// Title-only canvas; battle UI, collision, stage data and input remain separate.
public class TitleScreen:MonoBehaviour {
 public const string OfficialName="西行停云驿～Cloud Heaven";
 public CloudHeaven game;public RectTransform frame;public Image background;public CanvasGroup logo;
 public TitleMenuEntry[] entries;public RectTransform marker;public TextMeshProUGUI help;
 public GameObject replayPage,recordPage,quitPage;public TextMeshProUGUI recordText;public AudioSource uiAudio;public AudioClip moveSound,confirmSound;
 public int selected;public bool visible;public float shownAt;float repeatAt;Vector2 lastPointer;
 public void Present(){visible=true;gameObject.SetActive(true);if(logo)logo.gameObject.SetActive(false);shownAt=Time.unscaledTime;selected=0;replayPage.SetActive(false);recordPage.SetActive(false);quitPage.SetActive(false);Fit();ApplySelection(false);}
 public void Hide(){visible=false;gameObject.SetActive(false);}
 void OnEnable(){Fit();}
 void Fit(){if(!frame)return;var canvas=GetComponentInParent<Canvas>().GetComponent<RectTransform>();float scale=Mathf.Min(canvas.rect.width/640f,canvas.rect.height/480f);frame.localScale=Vector3.one*scale;}
 bool Modal=>game.settingsPage.activeSelf||game.creditsPage.activeSelf||game.music.roomPage.activeSelf||replayPage.activeSelf||recordPage.activeSelf||quitPage.activeSelf;
 void Update(){if(!visible)return;Fit();float t=Time.unscaledTime-shownAt;logo.alpha=Mathf.SmoothStep(0,1,t/1.7f);for(int i=0;i<entries.Length;i++)entries[i].group.alpha=Mathf.Clamp01((t-.3f-i*.085f)/.45f);
  // Smooth small displacement, no rectangle/highlight plate.
  for(int i=0;i<entries.Length;i++){var e=entries[i];var dest=e.home+new Vector2(i==selected?7:0,0);e.root.anchoredPosition=Vector2.Lerp(e.root.anchoredPosition,dest,1-Mathf.Exp(-Time.unscaledDeltaTime*12));}
  marker.anchoredPosition=new Vector2(entries[selected].home.x-107,Mathf.Lerp(marker.anchoredPosition.y,entries[selected].home.y,1-Mathf.Exp(-Time.unscaledDeltaTime*20)));marker.localRotation=Quaternion.Euler(0,0,-11+Mathf.Sin(Time.unscaledTime*1.6f)*5);
  if(Modal){if(Input.GetKeyDown(KeyCode.X)||Input.GetKeyDown(KeyCode.Escape)||replayPage.activeSelf&&(Input.GetKeyDown(KeyCode.Z)||Input.GetKeyDown(KeyCode.Return)))Back();else if(quitPage.activeSelf&&(Input.GetKeyDown(KeyCode.Z)||Input.GetKeyDown(KeyCode.Return)))Quit();return;}
  if((Input.GetKeyDown(KeyCode.DownArrow)||Input.GetKeyDown(KeyCode.S))){Select((selected+1)%entries.Length,true);repeatAt=Time.unscaledTime+.28f;}
  if((Input.GetKeyDown(KeyCode.UpArrow)||Input.GetKeyDown(KeyCode.W))){Select((selected+entries.Length-1)%entries.Length,true);repeatAt=Time.unscaledTime+.28f;}
  if(Time.unscaledTime>repeatAt&&(Input.GetKey(KeyCode.UpArrow)||Input.GetKey(KeyCode.DownArrow))){Select((selected+(Input.GetKey(KeyCode.DownArrow)?1:entries.Length-1))%entries.Length,true);repeatAt=Time.unscaledTime+.1f;}
  if(Input.GetKeyDown(KeyCode.Z)||Input.GetKeyDown(KeyCode.Return))Activate(selected);
  if(Input.GetKeyDown(KeyCode.X)||Input.GetKeyDown(KeyCode.Escape))Select(entries.Length-1,true);
 }
 public void Select(int i,bool sound){if(i==selected)return;selected=i;ApplySelection(sound);}
 void ApplySelection(bool sound){for(int i=0;i<entries.Length;i++){entries[i].label.color=i==selected?new Color(1,.95f,.78f):entries[i].available?new Color(.88f,.85f,.8f):new Color(.62f,.59f,.64f);entries[i].label.fontStyle=i==selected?FontStyles.Italic|FontStyles.Bold:FontStyles.Italic;}help.text=entries[selected].id=="Replay"?"尚未解锁 · 录像系统开发中":entries[selected].id=="Result"?"最高分与通关记录 · X返回":entries[selected].id=="Practice"?"单关练习 · 选择旅途的起点": "↑↓ 选择  /  Z 确认  /  X 返回";if(sound)Sound(moveSound,.25f);}
 public void Activate(int i){selected=i;ApplySelection(false);Sound(confirmSound,.38f);if(!entries[i].available){replayPage.SetActive(true);return;}switch(entries[i].id){case "Story":game.Story();break;case "Extra":game.campaign.Extra();break;case "Practice":game.StagePractice();break;case "Spell":game.SpellPractice();break;case "Replay":replayPage.SetActive(true);break;case "Result":OpenResult();break;case "Music":game.music.OpenRoom();break;case "Option":game.ToggleSettings();break;case "Quit":quitPage.SetActive(true);break;}}
 public void Back(){if(game.music.roomPage.activeSelf){game.music.CloseRoom();return;}if(game.settingsPage.activeSelf){game.ToggleSettings();return;}if(game.creditsPage.activeSelf){game.Credits();return;}replayPage.SetActive(false);recordPage.SetActive(false);quitPage.SetActive(false);Sound(moveSound,.2f);}
 public void OpenResult(){recordPage.SetActive(true);string text="西行停云驿～Cloud Heaven\n\nHIGH SCORE  "+PlayerPrefs.GetInt("CloudHeaven.Best",0).ToString("N0")+"\n六面主线  "+(PlayerPrefs.GetInt("CloudHeaven.CampaignClear",0)==1?"已通关":"未通关")+"\n\n";foreach(var stage in game.campaign.stages)text+=stage.location+"  "+(PlayerPrefs.GetInt("CloudHeaven.Clear."+stage.stageId,0)==1?"CLEAR":"未记录")+"\n";text+="\n1CC Clear  "+(PlayerPrefs.GetInt("CloudHeaven.OneCreditClear",0)==1?"有记录":"未记录")+"\nContinue Clear  "+(PlayerPrefs.GetInt("CloudHeaven.ContinueClear",0)==1?"有记录":"未记录");recordText.text=text;}
 public void OpenCredits(){recordPage.SetActive(false);game.Credits();}
 public void Quit(){if(Application.isEditor){quitPage.SetActive(false);help.text="编辑器预览 · 游戏构建中此项将退出程序";return;}Application.Quit();}
 void Sound(AudioClip clip,float volume){if(uiAudio&&clip)uiAudio.PlayOneShot(clip,volume);}
}
