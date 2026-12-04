using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
[Serializable] public class MusicCue {public float time;public string eventName,value;public bool repeatOnLoop;}
[Serializable] public class MusicTrack {
 public string id,title,original,arranger,circle,resource,license,source;
 public float loopStart,loopEnd,fadeSeconds=.8f;public bool loop=true,approved=true;public MusicCue[] cues;
}
[Serializable]public class MusicDatabase {public int version;public MusicTrack[] tracks;}
// DSP时间轴只发送演出消息，不改碰撞、敌机HP、弹速、符卡时限或胜负。
public class MusicDirector : MonoBehaviour {
 public TextAsset configuration;public MusicDatabase database;public AudioSource[] sources;public Text nowPlaying,roomText;
 public GameObject roomPage;public CloudHeaven game;public Image backdrop;public ArtCatalog art;
 [Range(0,1)]public float volume=.5f;public MusicTrack current;public string currentId="";public int timelineEvents,loopCount;
 public double dspStart,dspPauseOffset;public bool timelinePaused;int active=-1,roomIndex;float fadeStart,fadeDuration;int fadingOut=-1;float oldVolume;bool roomOpen;string restoreTrack;
 readonly HashSet<int> fired=new HashSet<int>();public event Action<string,string> Cue;
 double pausedAt;
 public double TimelineTime=>current==null?0:Math.Max(0,(timelinePaused?pausedAt:AudioSettings.dspTime)-dspStart-dspPauseOffset);
 public void Initialize(){if((database==null||database.tracks==null||database.tracks.Length==0)&&configuration)database=JsonUtility.FromJson<MusicDatabase>(configuration.text);if(sources==null||sources.Length!=2){sources=new AudioSource[2];for(int i=0;i<2;i++){sources[i]=gameObject.AddComponent<AudioSource>();sources[i].playOnAwake=false;sources[i].loop=false;sources[i].volume=0;}}volume=PlayerPrefs.GetFloat("CloudHeaven.Music",.5f);}
 void Awake(){Initialize();}
 public MusicTrack Find(string id){Initialize();if(database?.tracks!=null)foreach(var t in database.tracks)if(t.id==id)return t;return null;}
 public bool Play(string id){Initialize();var next=Find(id);if(next==null||!next.approved||string.IsNullOrEmpty(next.resource)){Debug.LogWarning("Music not licensed/configured: "+id);return false;}if(currentId==id&&active>=0&&sources[active].isPlaying)return true;var clip=Resources.Load<AudioClip>(next.resource);if(!clip){Debug.LogError("Missing music "+next.resource);return false;}
  int old=active;active=active==0?1:0;var s=sources[active];s.Stop();s.clip=clip;s.volume=0;s.loop=false;s.timeSamples=0;dspStart=AudioSettings.dspTime+.06;dspPauseOffset=0;timelinePaused=false;s.PlayScheduled(dspStart);fadingOut=old;oldVolume=old>=0?sources[old].volume:0;fadeStart=Time.unscaledTime;fadeDuration=Mathf.Max(.05f,next.fadeSeconds);current=next;currentId=id;fired.Clear();loopCount=0;UpdateCredit();return true;}
 public void SetVolume(float v){volume=Mathf.Clamp01(v);PlayerPrefs.SetFloat("CloudHeaven.Music",volume);if(active>=0)sources[active].volume=volume;}
 void Update(){if(current==null||active<0)return;float t=Mathf.Clamp01((Time.unscaledTime-fadeStart)/fadeDuration);sources[active].volume=volume*t;if(fadingOut>=0){sources[fadingOut].volume=Mathf.Lerp(oldVolume,0,t);if(t>=1){sources[fadingOut].Stop();fadingOut=-1;}}
  if(timelinePaused)return;var s=sources[active];if(AudioSettings.dspTime<dspStart)return;
  float loopEnd=current.loopEnd>0?Mathf.Min(current.loopEnd,s.clip.length):s.clip.length;
  if(current.loop&&(s.time>=loopEnd-.015f||(!s.isPlaying&&TimelineTime>.15))){s.timeSamples=Mathf.Clamp(Mathf.RoundToInt(current.loopStart*s.clip.frequency),0,s.clip.samples-1);if(!s.isPlaying)s.Play();loopCount++;if(current.cues!=null)for(int i=0;i<current.cues.Length;i++)if(current.cues[i].repeatOnLoop)fired.Remove(i);}
  if(current.cues!=null)for(int i=0;i<current.cues.Length;i++){var cue=current.cues[i];double clock=cue.repeatOnLoop?s.time:TimelineTime;if(!fired.Contains(i)&&clock>=cue.time){fired.Add(i);Dispatch(cue.eventName,cue.value);}}
  if(roomOpen)UpdateRoom();
 }
 public void Dispatch(string name,string value){timelineEvents++;Cue?.Invoke(name,value);if(game){if(name=="boss_intro"&&game.campaign)value=game.campaign.BossName+" · "+game.campaign.Current.location;if(name=="banner"||name=="spell_declare"||name=="boss_intro")game.StoryBanner(value);else if(name=="background"){var sprite=art.Get("Backgrounds/"+value);if(sprite)backdrop.sprite=sprite;}else if(name=="portrait"&&game.cutinPortrait){var sprite=art.Get("Portraits/"+value)??art.Get("Characters/"+value+"Portrait");if(sprite)game.cutinPortrait.sprite=sprite;}}Debug.Log("MUSIC_CUE "+name+" "+value);}
 public void PauseTimeline(bool pause){if(pause==timelinePaused)return;if(pause){pausedAt=AudioSettings.dspTime;if(active>=0)sources[active].Pause();if(fadingOut>=0)sources[fadingOut].Pause();timelinePaused=true;}else{double duration=AudioSettings.dspTime-pausedAt;dspPauseOffset+=duration;if(active>=0)sources[active].UnPause();if(fadingOut>=0)sources[fadingOut].UnPause();timelinePaused=false;}}

 void UpdateCredit(){if(nowPlaying&&current!=null)nowPlaying.text="♪ "+current.title+" / "+current.arranger+" · "+current.circle;}
 public void OpenRoom(){roomOpen=true;restoreTrack=currentId;roomPage.SetActive(true);roomIndex=0;UpdateRoom();}
 public void CloseRoom(){roomOpen=false;roomPage.SetActive(false);if(!string.IsNullOrEmpty(restoreTrack))Play(restoreTrack);}
 public void RoomNext(){roomIndex=(roomIndex+1)%database.tracks.Length;UpdateRoom();}
 public void RoomPrevious(){roomIndex=(roomIndex+database.tracks.Length-1)%database.tracks.Length;UpdateRoom();}
 public void RoomPlay(){var t=database.tracks[roomIndex];Play(t.id);UpdateRoom();}
 void UpdateRoom(){if(database?.tracks==null||roomText==null)return;var t=database.tracks[roomIndex];roomText.text=(roomIndex+1)+" / "+database.tracks.Length+"\n\n"+t.title+"\n原曲："+t.original+"\n编曲："+t.arranger+"\n社团："+t.circle+"\n\n"+(t.approved?"已配置可播放":"候选 · 未导入音频 / 不可播放")+"\n"+t.license+"\n\n循环："+t.loopStart.ToString("F2")+" → "+(t.loopEnd>0?t.loopEnd.ToString("F2"):"曲尾")+"秒\nDSP 时间："+TimelineTime.ToString("F2")+"秒";}
}
