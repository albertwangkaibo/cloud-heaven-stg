using UnityEngine;
using UnityEngine.UI;
// Owns route progression and presentation; the existing fixed-step battle owns collisions and scoring.
public class StageCampaign:MonoBehaviour { readonly System.Collections.Generic.HashSet<int> rewardedStages=new System.Collections.Generic.HashSet<int>();
 public StageDefinition[] stages;public CloudHeaven game;
 public int selectedStage=1,stageIndex=0,selectedSpell=1,clearedStages;
 [System.NonSerialized]public bool usesPracticeRegister;
 public bool fullRoute,extraRun;public Dropdown stageDropdown,spellDropdown;public Text routeText,clearText;public GameObject clearPage;
 public StageDefinition Current=>stages[Mathf.Clamp(stageIndex,0,stages.Length-1)];
 public string BossName=>CharacterProfile.Find(Current.bossId).displayName;
 public void SelectRoute(){fullRoute=true;extraRun=false;game.challenge=game.practice=false;}
 public void Extra(){fullRoute=false;extraRun=true;selectedStage=6;game.challenge=game.practice=false;game.OpenCharacterSelect();}
 public void Single(){fullRoute=extraRun=false;}
 public void BeginRun(){rewardedStages.Clear();stageIndex=fullRoute?0:extraRun?6:Mathf.Clamp(selectedStage,0,stages.Length-1);clearedStages=0;clearPage.SetActive(false);Configure();}
 public void Configure(){game.phases=game.challenge?new[]{Current.phases[0],Current.phases[1],Current.phases[2]}:Current.phases;game.stageSeconds=Current.stageDuration;}
 public void StageSelected(int index){selectedStage=index;UpdateSelection();}
 public void SpellSelected(int index){selectedSpell=index;}
 public void UpdateSelection(){if(!spellDropdown||stages==null||stages.Length==0)return;spellDropdown.ClearOptions();var opts=new System.Collections.Generic.List<string>();foreach(var p in stages[selectedStage].phases)opts.Add(p.spellName);spellDropdown.AddOptions(opts);selectedSpell=Mathf.Clamp(selectedSpell,0,opts.Count-1);spellDropdown.SetValueWithoutNotify(selectedSpell);stageDropdown.SetValueWithoutNotify(selectedStage);routeText.text=fullRoute?"六面主线 · 天生路 → 九峰之巅":extraRun?"Extra · 金刚碑的百年旧梦":"单关选择 · "+stages[selectedStage].location;}
 public string StoryId(string scene)=>(game.selectedCharacter==0?"reimu_":"marisa_")+Current.storyPrefix+"_"+scene;
 public void AfterBoss(){if(!rewardedStages.Add(stageIndex))return;clearedStages++;if(!game.challenge&&!game.practice&&!game.developerMode){PlayerPrefs.SetInt((game.usedContinue?"CloudHeaven.ContinueStageClear.":"CloudHeaven.Clear.")+Current.stageId,1);PlayerPrefs.Save();}
  if(fullRoute&&stageIndex<5){game.state="StageClear";game.ClearBattle();clearPage.SetActive(true);clearText.text=Current.location+" · 调查完成\n\n"+BossName+"让出了山路\n下一站："+stages[stageIndex+1].location+"\n\n残机 +1 / Bomb +1\n分数、Power与擦弹继续累计\n\nZ / Enter 继续旅程";game.lives=Mathf.Min(8,game.lives+1);game.bombs=Mathf.Min(8,game.bombs+1);}
  else game.PlayStageStory("ending",()=>game.EndRun(true));
 }
 public void Continue(){if(game.state!="StageClear")return;clearPage.SetActive(false);stageIndex++;Configure();game.EnterStage();}
 void Update(){if(game.state=="StageClear"&&(Input.GetKeyDown(KeyCode.Z)||Input.GetKeyDown(KeyCode.Return)))Continue();if(stageDropdown&&game.state=="Select"){stageDropdown.gameObject.SetActive(!fullRoute&&!extraRun&&!usesPracticeRegister);spellDropdown.gameObject.SetActive(game.IsSpellPractice&&!usesPracticeRegister);}}
 public void Hide(){if(clearPage)clearPage.SetActive(false);}
}
