using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
// Presentation adapter: existing pages, callbacks, actors and battle coordinates remain authoritative.
public class JourneyPresentation:MonoBehaviour {
 public CloudHeaven game;public Font bodyFont,brushFont,numberFont;public Sprite moonArt,inkArt;
 public static readonly Color Muted=new Color(.68f,.62f,.68f), Amber=new Color(.93f,.73f,.4f);
 public static readonly Color Ink=new Color(.055f,.045f,.095f,.97f),Paper=new Color(.94f,.9f,.81f),Gold=new Color(.70f,.56f,.36f),Red=new Color(.76f,.25f,.28f);
 RectTransform frame;Text nameText,shotText,weaponText,focusText,bombText,routeText,difficultyText,scoreValue,recordValue,powerValue,grazeValue,pointValue,stageText,spellTitle,timer,resultScore,resultContext,resultHeading;
 readonly Image[] powerSegments=new Image[4];
 Text[] lifeMarks,bombMarks,resultValues,difficultyChoices;
 GameObject spellRegister,shortTrialButton;
 Text[] practiceStages,practiceSpells;
 Text practiceTitle,practiceNavigation,practiceSpellHeading;
 Image practiceColumnRule;
 bool? practiceRegisterSpellMode;
 Image[] difficultySeals; Image characterSeal,pauseSeal;Text reimu,marisa,clearHeading,clearRoute,clearBonus;Image character;CanvasGroup characterGroup;Vector2 portraitHome;int lastCharacter=-1,lastPhase=-99;float changedAt,phaseAt,resultAt;string lastState="";bool built;List<Button> pauseButtons;int pauseIndex;
 void Start(){Build();}
 public void Build(){if(built||!game||!bodyFont)return;built=true;frame=game.hud.transform.parent as RectTransform;
  foreach(var t in frame.GetComponentsInChildren<Text>(true)){t.font=bodyFont;t.color=Paper;t.raycastTarget=false;}
  // Remove the old stretched software panels, keeping supplied artwork for portraits and world backgrounds.
  foreach(var p in new[]{game.selectPage,game.pausePage,game.resultPage,game.settingsPage,game.creditsPage,game.music.roomPage,game.campaign.clearPage})StylePage(p);
  var oldLink=game.GetComponent<TitleChallengeLink>();if(oldLink)oldLink.enabled=false;
  BuildSelect();BuildHUD();BuildDialogue();BuildSpell();BuildResult();BuildPause();BuildTitle();BuildClear();
  StyleAuxiliary();
  var gallery=game.GetComponent<CharacterGallery>();if(gallery&&gallery.page)StylePage(gallery.page);
 }
 static RectTransform Rect(Transform parent,string name,float x,float y,float w,float h){var go=new GameObject(name,typeof(RectTransform));go.transform.SetParent(parent,false);var rt=(RectTransform)go.transform;Place(rt,x,y,w,h);return rt;}
 static void Place(RectTransform rt,float x,float y,float w,float h){rt.anchorMin=rt.anchorMax=rt.pivot=new Vector2(.5f,.5f);rt.anchoredPosition=new Vector2(x,y);rt.sizeDelta=new Vector2(w,h);}
 Image Image(Transform parent,string name,Sprite sprite,float x,float y,float w,float h,Color color){var r=Rect(parent,name,x,y,w,h);var im=r.gameObject.AddComponent<Image>();im.sprite=sprite;im.color=color;im.raycastTarget=false;return im;}
 Text Text(Transform parent,string name,string value,int size,float x,float y,float w,float h,Font font=null,TextAnchor align=TextAnchor.MiddleLeft){var r=Rect(parent,name,x,y,w,h);var t=r.gameObject.AddComponent<Text>();t.font=font?font:bodyFont;t.text=value;t.fontSize=size;t.color=Paper;t.alignment=align;t.raycastTarget=false;t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=font==numberFont?VerticalWrapMode.Overflow:VerticalWrapMode.Truncate;if(font==numberFont)t.horizontalOverflow=HorizontalWrapMode.Overflow;return t;}
 void Rule(Transform p,float x,float y,float w,Color color){Image(p,"InkRule",null,x,y,w,.6f,color);}
 void Frame(Transform p,float w,float h){foreach(int s in new[]{-1,1}){Rule(p,0,s*(h*.5f-8),w-16,Gold);Image(p,"SideRule",null,s*(w*.5f-8),0,.6f,h-16,Gold);foreach(int q in new[]{-1,1}){Rule(p,s*(w*.5f-15),q*(h*.5f-13),12,Paper);Image(p,"CornerRule",null,s*(w*.5f-13),q*(h*.5f-15),.6f,12,Paper);}}}
 void StylePage(GameObject p){if(!p)return;var rect=p.GetComponent<RectTransform>();var bg=p.GetComponent<Image>();if(bg){bg.sprite=null;bg.color=Ink;bg.type=UnityEngine.UI.Image.Type.Simple;}foreach(var b in p.GetComponentsInChildren<Button>(true))StyleButton(b);Frame(p.transform,rect.sizeDelta.x,rect.sizeDelta.y);var fade=p.AddComponent<JourneyPageFade>();fade.duration=.18f;}
 void StyleButton(Button b){var im=b.GetComponent<Image>();if(im){im.sprite=null;im.type=UnityEngine.UI.Image.Type.Simple;im.color=new Color(1,1,1,0);}var c=b.colors;c.normalColor=new Color(1,1,1,0);c.highlightedColor=new Color(.7f,.4f,.3f,.16f);c.selectedColor=c.highlightedColor;c.pressedColor=new Color(.8f,.5f,.3f,.3f);b.colors=c;foreach(var t in b.GetComponentsInChildren<Text>(true)){t.font=bodyFont;t.fontSize=13;t.color=Paper;}if(!b.GetComponent<JourneyMenuFeedback>())b.gameObject.AddComponent<JourneyMenuFeedback>().game=game;}
 Button Button(Transform p,string label,float x,float y,float w,UnityEngine.Events.UnityAction callback){var r=Rect(p,label,x,y,w,26);var im=r.gameObject.AddComponent<Image>();var b=r.gameObject.AddComponent<Button>();b.targetGraphic=im;b.onClick.AddListener(callback);Text(r,"Label",label,13,0,0,w-8,26,null,TextAnchor.MiddleCenter);StyleButton(b);return b;}
 void BuildSelect(){var backdrop=Resources.Load<Sprite>("STG/Remake/MoonRoad");if(backdrop)moonArt=backdrop;
  var page=game.selectPage.transform;
  Place((RectTransform)page,0,0,640,480);
  foreach(Transform child in page)child.gameObject.SetActive(false);
  Image(page,"MountainAtDusk",moonArt,0,0,640,480,new Color(.39f,.35f,.47f));
  Image(page,"InkWash",inkArt,0,0,640,480,new Color(1,1,1,.42f));
  character=game.playerPortrait;
  character.transform.SetParent(page,false);
  character.gameObject.SetActive(true);
  character.enabled=true;character.transform.SetAsLastSibling();
  character.preserveAspect=true;
  character.raycastTarget=false;
  Place(character.rectTransform,148,-4,320,372);
  portraitHome=character.rectTransform.anchoredPosition;
  characterGroup=character.gameObject.AddComponent<CanvasGroup>();
  Image(page,"TravelRegister",null,-153,1,292,411,new Color(.065f,.048f,.09f,.93f));
  Image(page,"TravelRegisterSpine",null,-299,1,1,409,Gold);
  Text(page,"PageTitle","出立之刻",30,-157,176,253,44,brushFont);
  Rule(page,-155,149,258,Gold);
  characterSeal=Image(page,"ShotSeal",null,-281,115,9,25,Red);
  nameText=Text(page,"SelectedName","",29,-147,115,245,43,brushFont);
  shotText=Text(page,"ShotType","",12,-153,81,258,28);
  weaponText=Text(page,"Weapon","",11,-153,53,258,22);
  focusText=Text(page,"FocusedShot","",11,-153,31,258,22);
  bombText=Text(page,"Bomb","",11,-153,9,258,22);
  reimu=Button(page,"灵梦 A",-219,-22,130,game.Reimu).GetComponentInChildren<Text>();
  marisa=Button(page,"魔理沙 B",-87,-22,130,game.Marisa).GetComponentInChildren<Text>();
  Rule(page,-155,-39,258,Gold);
  difficultyChoices=new Text[4];
  difficultySeals=new Image[4];
  for(int i=0;i<difficultyChoices.Length;i++){
   var level=(DanmakuDifficulty)i;
   float y=-57-i*27;
   var choice=Button(page,level.ToString(),-152,y,248,()=>game.SetDifficulty(level));
   var label=choice.GetComponentInChildren<Text>();
   Place(label.rectTransform,-58,0,105,25);
   label.alignment=TextAnchor.MiddleLeft;
   label.font=numberFont;
   label.fontSize=17;
   difficultyChoices[i]=label;
   difficultySeals[i]=Image(page,"DifficultySeal",null,-282,y,4,16,Red);
  }
  difficultyText=Text(page,"DifficultyReading","",11,-153,-163,258,21);
  routeText=Text(page,"JourneyRoute","",10,145,210,307,22,null,TextAnchor.MiddleRight);
  Image(page,"CommandRail",null,0,-219,620,28,Ink);
  Rule(page,0,-203,604,Gold);
  var stage=game.campaign.stageDropdown;
  stage.transform.SetParent(page,false);
  Place(stage.GetComponent<RectTransform>(),148,-145,282,24);
  StyleDropdown(stage);
  var spell=game.campaign.spellDropdown;
  spell.transform.SetParent(page,false);
  Place(spell.GetComponent<RectTransform>(),148,-174,282,24);
  StyleDropdown(spell);
  BuildSpellRegister(page);
  Button(page,"返回 / X",-245,-219,105,game.ShowTitle);
  Text(page,"SelectKeys","← → 自机　 ↑ ↓ 难度",10,-103,-219,175,24,null,TextAnchor.MiddleCenter);
  shortTrialButton=Button(page,"短程试炼",106,-219,110,game.Challenge).gameObject;
  Button(page,"出发 / Z",239,-219,125,game.Begin);
  Frame(page,640,480);
 }

 void BuildSpellRegister(Transform page){
  spellRegister=Rect(page,"SpellPracticeRegister",152,-2,301,407).gameObject;
  Transform register=spellRegister.transform;
  Image(register,"RegisterPaper",null,0,0,301,407,Ink);
  Frame(register,301,407);
  practiceTitle=Text(register,"RegisterTitle","符卡练习",24,0,170,265,32,brushFont);
  Rule(register,0,144,265,Gold);
  Text(register,"StageHeading","关卡",12,-79,124,104,22);
  practiceSpellHeading=Text(register,"SpellHeading","符卡与非符",12,56,124,156,22);
  practiceColumnRule=Image(register,"ColumnRule",null,-21,2,.6f,235,Gold);
  var stages=game.campaign.stages;
  practiceStages=new Text[stages.Length];
  int mostPhases=0;
  for(int i=0;i<stages.Length;i++){
   int stage=i;
   mostPhases=Mathf.Max(mostPhases,stages[i].phases.Length);
   var button=Button(register,stages[i].location,-79,93-i*30,112,()=>game.campaign.StageSelected(stage));
   practiceStages[i]=button.GetComponentInChildren<Text>();
   practiceStages[i].fontSize=10;
  }
  practiceSpells=new Text[mostPhases];
  for(int i=0;i<practiceSpells.Length;i++){
   int phase=i;
   var button=Button(register,"Phase "+(i+1),59,86-i*43,151,()=>game.campaign.SpellSelected(phase));
   Place(button.GetComponent<RectTransform>(),59,86-i*43,151,39);
   var label=button.GetComponentInChildren<Text>();
   Place(label.rectTransform,0,0,141,39);
   label.fontSize=11;
   practiceSpells[i]=label;
  }
  Rule(register,0,-132,265,Gold);
  practiceNavigation=Text(register,"PracticeNavigation","PgUp / PgDn 切关　　[ / ] 选符",10,0,-156,265,23,null,TextAnchor.MiddleCenter);
  spellRegister.SetActive(false);
  game.campaign.usesPracticeRegister=true;
 }
 void RefreshPracticeRegister(){
  var campaign=game.campaign;
  bool spellMode=game.IsSpellPractice;
  bool showRegister=!campaign.fullRoute&&!campaign.extraRun;
  shortTrialButton.SetActive(!spellMode);
  routeText.enabled=!showRegister;
  if(spellRegister.activeSelf!=showRegister)spellRegister.SetActive(showRegister);
  character.enabled=!showRegister;
  if(!showRegister)return;

  practiceTitle.text=spellMode?"符卡练习":game.challenge?"短程试炼":"关卡练习";
  if(practiceRegisterSpellMode!=spellMode){
   practiceRegisterSpellMode=spellMode;
   practiceSpellHeading.enabled=spellMode;
   practiceColumnRule.enabled=spellMode;
   practiceNavigation.text=spellMode?"PgUp / PgDn 切关　　[ / ] 选符":"PgUp / PgDn 切关";
   for(int i=0;i<practiceStages.Length;i++){
    var label=practiceStages[i];
    float width=spellMode?112:256;
    Place((RectTransform)label.transform.parent,spellMode?-79:0,93-i*30,width,26);
    Place(label.rectTransform,0,0,width-8,26);
    label.fontSize=spellMode?10:13;
   }
  }
  int stageMove=(Input.GetKeyDown(KeyCode.PageDown)?1:0)-(Input.GetKeyDown(KeyCode.PageUp)?1:0);
  if(stageMove!=0)campaign.StageSelected((campaign.selectedStage+stageMove+practiceStages.Length)%practiceStages.Length);
  var phases=campaign.stages[campaign.selectedStage].phases;
  int spellMove=(Input.GetKeyDown(KeyCode.RightBracket)?1:0)-(Input.GetKeyDown(KeyCode.LeftBracket)?1:0);
  if(spellMode&&spellMove!=0)campaign.SpellSelected((campaign.selectedSpell+spellMove+phases.Length)%phases.Length);
  if(stageMove!=0||(spellMode&&spellMove!=0))PlayMenuMove();
  for(int i=0;i<practiceStages.Length;i++){
   bool selected=i==campaign.selectedStage;
   practiceStages[i].color=selected?Amber:Paper;
   practiceStages[i].text=(selected?"◆ ":"")+campaign.stages[i].location;
  }
  for(int i=0;i<practiceSpells.Length;i++){
   Text label=practiceSpells[i];
   bool visible=spellMode&&i<phases.Length;
   label.transform.parent.gameObject.SetActive(visible);
   if(!visible)continue;
   bool selected=i==campaign.selectedSpell;
   label.color=selected?Amber:Paper;
   label.text=(selected?"◆ ":"")+phases[i].spellName;
  }
 }
 void StyleDropdown(Dropdown d){foreach(var im in d.GetComponentsInChildren<Image>(true)){if(im.gameObject.name=="Check")im.color=Red;else{im.sprite=null;im.color=new Color(.12f,.09f,.18f,.98f);}}foreach(var t in d.GetComponentsInChildren<Text>(true)){t.font=bodyFont;t.fontSize=10;t.color=Paper;}d.captionText.alignment=TextAnchor.MiddleLeft;}
 void BuildHUD(){var p=game.hud.transform;foreach(var t in new[]{game.hudScore,game.hudStats,game.hudStage,game.hudHelp})t.enabled=false;
  var old=game.hudScore.transform.parent;foreach(var t in old.GetComponentsInChildren<Text>(true))t.enabled=false;var oldImage=old.GetComponent<Image>();if(oldImage){oldImage.sprite=null;oldImage.color=Ink;}
  foreach(var b in old.GetComponentsInChildren<Button>(true))b.gameObject.SetActive(false);
  // Respect the RenderTexture's original aspect and world-to-screen mapping.
  var field=game.playfieldView.rectTransform;float half=field.sizeDelta.x*.5f;float center=field.anchoredPosition.x;Image(p,"FieldLeftBorder",null,center-half-1,0,2,480,Gold);Image(p,"FieldRightBorder",null,center+half+1,0,2,480,Gold);Rule(p,center,238,field.sizeDelta.x,Gold);Rule(p,center,-238,field.sizeDelta.x,Gold);
  var panel=Rect(p,"JourneyScoreboard",215,0,198,480);Image(panel,"ScorePaper",inkArt,0,0,188,474,new Color(.36f,.25f,.32f,.28f));Frame(panel,192,480);
  Text(panel,"GameSeal","停云驿",28,0,201,178,44,brushFont,TextAnchor.MiddleCenter);Text(panel,"Subtitle","C L O U D   H E A V E N",12,0,175,180,22,numberFont,TextAnchor.MiddleCenter);Rule(panel,0,158,172,Gold);
  Text(panel,"HighLabel","最高得点　 HI SCORE",11,0,140,170,18);recordValue=Text(panel,"HighValue","",24,0,117,170,28,numberFont,TextAnchor.MiddleRight);
  Text(panel,"ScoreLabel","现有得点　 SCORE",11,0,91,170,18);scoreValue=Text(panel,"ScoreValue","",27,0,67,170,31,numberFont,TextAnchor.MiddleRight);Rule(panel,0,45,172,Gold);
  Text(panel,"LifeLabel","P L A Y E R",13,-37,25,94,22,numberFont);Text(panel,"BombLabel","B O M B",13,-37,-8,94,22,numberFont);lifeMarks=Marks(panel,"Life",17);bombMarks=Marks(panel,"Bomb",-16);
  powerValue=Stat(panel,"P O W E R",-52);
  for(int i=0;i<powerSegments.Length;i++){
   float x=-63+i*42;
   Image(panel,"PowerTrack"+i,null,x,-68,39,3,new Color(.29f,.21f,.26f));
   var bar=Image(panel,"PowerTier"+i,null,x,-68,39,3,i==3?Amber:Red);
   bar.rectTransform.pivot=new Vector2(0,.5f);
   bar.rectTransform.anchoredPosition=new Vector2(x-19.5f,-68);
   powerSegments[i]=bar;
  }
  grazeValue=Stat(panel,"G R A Z E",-88);pointValue=Stat(panel,"P O I N T",-120);Rule(panel,0,-141,172,Gold);stageText=Text(panel,"Stage","",11,0,-169,177,48,null,TextAnchor.MiddleCenter);
  Text(panel,"Controls","Z 射击　X 符卡\nShift 低速　Esc 暂停",9,0,-218,180,35,null,TextAnchor.MiddleCenter);
  Place(game.musicText.rectTransform,center,-227,field.sizeDelta.x-15,17);game.musicText.fontSize=8;game.musicText.color=new Color(.85f,.81f,.74f,.9f);
  Place(game.bannerText.rectTransform,center,106,field.sizeDelta.x-25,93);game.bannerText.font=brushFont;game.bannerText.fontSize=23;game.bannerText.alignment=TextAnchor.MiddleCenter;
  Place(game.bossBar.GetComponent<RectTransform>(),center,211,field.sizeDelta.x-18,44);Place(game.bossHPFill.rectTransform,0,10,field.sizeDelta.x-30,4);game.bossHPFill.color=Paper;game.bossLabel.fontSize=10;Place(game.bossLabel.rectTransform,0,-8,field.sizeDelta.x-30,29);game.bossLabel.alignment=TextAnchor.UpperLeft;
  foreach(var im in game.bossBar.GetComponentsInChildren<Image>())if(im!=game.bossHPFill){im.sprite=null;im.color=new Color(.24f,.12f,.22f,.7f);Place(im.rectTransform,0,10,field.sizeDelta.x-28,6);}
  timer=Text(game.bossBar.transform,"BossTimer","",25,field.sizeDelta.x*.5f-39,-6,45,28,numberFont,TextAnchor.MiddleRight);
  Place(game.bossLabel.rectTransform,-24,-8,field.sizeDelta.x-78,29);
 }
 Text Stat(Transform p,string label,float y){Text(p,label,label,12,-30,y,110,23,numberFont);return Text(p,label+"Value","",22,56,y,65,26,numberFont,TextAnchor.MiddleRight);}
 Text[] Marks(Transform p,string n,float y){var a=new Text[8];for(int i=0;i<a.Length;i++){a[i]=Text(p,n+i,n=="Life"?"◆":"✦",13,-79+i*21,y-7,20,20,null,TextAnchor.MiddleCenter);a[i].color=n=="Life"?new Color(.94f,.52f,.59f):new Color(.67f,.8f,.73f);}return a;}
 void BuildDialogue(){var p=game.dialoguePage.transform;var bg=p.GetComponent<Image>();if(bg)bg.color=Color.clear;Place((RectTransform)p,0,0,640,480);
  var strip=Image(p,"DialogueInk",null,0,-155,618,143,Ink);strip.transform.SetAsLastSibling();game.dialogueName.transform.SetAsLastSibling();game.dialogueText.transform.SetAsLastSibling();game.story.progress.transform.SetAsLastSibling();game.story.instructions.transform.SetAsLastSibling();Image(p,"SpeakerSeal",null,-286,-105,5,21,Red);Rule(p,0,-85,608,Gold);Rule(p,0,-224,608,Gold);Place(game.story.leftPortrait.rectTransform,-183,40,250,325);Place(game.story.rightPortrait.rectTransform,183,40,250,325);game.story.leftPortrait.preserveAspect=game.story.rightPortrait.preserveAspect=true;
  Place(game.dialogueName.rectTransform,-33,-104,510,35);game.dialogueName.font=brushFont;game.dialogueName.fontSize=25;game.dialogueName.color=Gold;Place(game.dialogueText.rectTransform,0,-155,553,65);game.dialogueText.fontSize=15;game.dialogueText.lineSpacing=1.2f;
  Place(game.story.progress.rectTransform,-213,-210,150,17);game.story.progress.fontSize=8;Place(game.story.instructions.rectTransform,42,-210,410,17);game.story.instructions.fontSize=8;foreach(var b in p.GetComponentsInChildren<Button>(true)){b.transform.SetAsLastSibling();Place(b.GetComponent<RectTransform>(),258,-200,80,25);StyleButton(b);b.GetComponentInChildren<Text>().text="继续 / Z";}
 }
 void BuildSpell(){var p=game.cutin.transform;var bg=p.GetComponent<Image>();if(bg){bg.sprite=null;bg.color=new Color(.09f,.05f,.14f,.82f);}foreach(var t in p.GetComponentsInChildren<Text>(true)){t.enabled=false;}
  game.cutinPortrait.preserveAspect=true;Place(game.cutinPortrait.rectTransform,85,20,245,280);Rule(p,0,-137,370,Gold);Image(p,"DeclarationNameGround",null,0,-113,366,42,Ink);spellTitle=Text(p,"SpellName","",19,0,-113,354,42,brushFont,TextAnchor.MiddleCenter);
 }
 void BuildPause(){
  var page=game.pausePage.transform;
  pauseButtons=new List<Button>(game.pausePage.GetComponentsInChildren<Button>(true));
  var title=game.pausePage.GetComponentInChildren<Text>();
  title.font=brushFont;
  title.fontSize=30;
  title.text="风声未歇";
  Place(title.rectTransform,0,91,380,54);
  title.alignment=TextAnchor.MiddleCenter;
  Rule(page,0,56,248,Gold);
  for(int i=0;i<pauseButtons.Count;i++){
   Place(pauseButtons[i].GetComponent<RectTransform>(),0,30-i*30,220,26);
   pauseButtons[i].GetComponentInChildren<Text>().alignment=TextAnchor.MiddleCenter;
  }
  pauseSeal=Image(page,"PauseSeal",null,-84,30,6,15,Red);
  Text(page,"PauseHint","↑↓ 选择　Z 确认　Esc 继续",10,0,-124,400,23,null,TextAnchor.MiddleCenter);
 }
 void BuildTitle(){
  var title=game.titlePresentation;
  if(!title)return;
  // The serialized painting already includes the official title lettering.
  title.background.color=Color.white;
  title.background.preserveAspect=true;
  var atmosphere=title.GetComponentInChildren<TitleAtmosphere>(true);
  if(atmosphere){
   foreach(var drift in atmosphere.drifts){
    if(drift.rect.name.StartsWith("Rain")||drift.rect.name.StartsWith("DriftingAmulet"))drift.rect.gameObject.SetActive(false);
   }
  }
  for(int i=0;i<title.entries.Length;i++){
   var entry=title.entries[i];
   entry.home=new Vector2(-177,48-i*25);
   entry.root.anchoredPosition=entry.home;
   entry.label.fontSize=23;
  }
  var footer=Image(title.frame,"TitleInformationGround",null,0,-219,640,44,new Color(.035f,.035f,.065f,.31f));
  footer.transform.SetSiblingIndex(3);
  Place(title.help.rectTransform,-151,-201,290,18);
  var r=Rect(title.frame,"BuildEdition",210,-201,190,18);
  var version=r.gameObject.AddComponent<TMPro.TextMeshProUGUI>();
  version.font=title.help.font;
  version.text="ver. "+Application.version+" · 西行停云驿";
  version.fontSize=8;
  version.color=Paper;
  version.alignment=TMPro.TextAlignmentOptions.Right;
  version.raycastTarget=false;
  foreach(var page in new[]{title.replayPage,title.recordPage,title.quitPage}){
   var image=page.GetComponent<Image>();
   if(image){image.sprite=null;image.color=Ink;}
   Frame(page.transform,520,340);
  }
 }
 void BuildClear(){var p=game.campaign.clearPage.transform;game.campaign.clearText.enabled=false;clearHeading=Text(p,"ChapterEnd","",32,0,140,530,55,brushFont,TextAnchor.MiddleCenter);Text(p,"ChapterEnglish","C H A P T E R   F I N I S H",14,0,98,510,25,numberFont,TextAnchor.MiddleCenter);Rule(p,0,70,510,Gold);clearRoute=Text(p,"NextLandscape","",18,0,10,520,70,null,TextAnchor.MiddleCenter);Rule(p,0,-40,510,Gold);clearBonus=Text(p,"JourneyContinues","",14,0,-90,510,60,null,TextAnchor.MiddleCenter);}
 void BuildResult(){
  var page=game.resultPage.transform;
  game.resultText.enabled=false;
  resultHeading=Text(page,"JourneyEnd","",35,0,148,500,60,brushFont,TextAnchor.MiddleCenter);
  resultContext=Text(page,"JourneyContext","",11,0,105,500,32,null,TextAnchor.MiddleCenter);
  Rule(page,0,80,480,Gold);
  Image(page,"FinalScoreSeal",null,-228,53,5,22,Red);
  Text(page,"ScoreLabel","FINAL SCORE",17,-116,52,207,28,numberFont);
  resultScore=Text(page,"Score","",39,106,49,250,51,numberFont,TextAnchor.MiddleRight);
  Rule(page,0,24,480,Gold);
  var labels=new[]{"擦弹","分数道具","取得符卡","Miss","Bomb 使用","Continue"};
  resultValues=new Text[labels.Length];
  for(int i=0;i<labels.Length;i++){
   float x=i<3?-119:119;
   float y=4-(i%3)*32;
   Text(page,"RecordLabel"+i,labels[i],13,x-42,y,130,26);
   resultValues[i]=Text(page,"RecordValue"+i,"",22,x+62,y,64,28,numberFont,TextAnchor.MiddleRight);
   Rule(page,x,y-15,210,new Color(Gold.r,Gold.g,Gold.b,.38f));
  }
  Rule(page,0,-101,480,Gold);
 }
 void StyleAuxiliary(){foreach(var p in new[]{game.settingsPage,game.creditsPage,game.music.roomPage,game.campaign.clearPage}){foreach(var t in p.GetComponentsInChildren<Text>(true)){t.font=bodyFont;t.color=Paper;if(t.fontSize>21){t.font=brushFont;t.fontSize=27;}}}
  game.settingsText.fontSize=13;game.music.roomText.fontSize=12;game.music.roomText.lineSpacing=1.08f;
  // Empty identity labels from earlier iterations must not appear above every page.
  foreach(var p in new[]{game.pausePage,game.resultPage,game.creditsPage,game.music.roomPage}){var old=p.transform.Find("OfficialGameName");if(old)old.gameObject.SetActive(false);}
  game.campaign.clearText.fontSize=15;game.campaign.clearText.lineSpacing=1.25f;
  var credits=game.creditsText;credits.fontSize=11;credits.text="西行停云驿～Cloud Heaven\n\n东方Project非官方二次创作\n原作　ZUN / 上海爱丽丝幻乐团\n\n人物与地方幻想：用户提供插画及本项目设定\n弹幕素材：Ryann Thierry / Void dancer\n音乐：Dark PHOENiX / CROW'SCLAW / xi-on\nDemetori / IOSYS(minami) / 3L / Foxtail-Grass Studio\n豚乙女 / Senya（九首用户授权录音）\n字体：Noto / Ma Shan Zheng / Cormorant Garamond（OFL）\n\n完整作者、来源及许可见随项目资源清单。";
 }
 static readonly string[] DifficultyReadings={"薄雾初行 · 从容识路","山路渐深 · 循隙而行","风起重峦 · 先读其势","月隐九峰 · 顺势穿行"};
 void PlayMenuMove(){if(game.sfx&&game.titlePresentation&&game.titlePresentation.moveSound)game.sfx.PlayOneShot(game.titlePresentation.moveSound,.22f);}
 void LateUpdate(){if(!built)return;var g=game;float dt=Time.unscaledDeltaTime;
  if(g.state!=lastState){lastState=g.state;if(g.state=="Result")resultAt=Time.unscaledTime;if(g.state=="Paused")pauseIndex=0;}
  if(g.state=="Select"){
   RefreshPracticeRegister();
   int delta=(Input.GetKeyDown(KeyCode.DownArrow)?1:0)-(Input.GetKeyDown(KeyCode.UpArrow)?1:0);
   if(delta!=0){g.SetDifficulty((DanmakuDifficulty)(((int)g.EffectiveDifficulty+delta+4)%4));PlayMenuMove();}
   if(lastCharacter!=g.selectedCharacter){lastCharacter=g.selectedCharacter;changedAt=Time.unscaledTime;PlayMenuMove();}
   bool r=g.selectedCharacter==0;float t=Mathf.Clamp01((Time.unscaledTime-changedAt)/.22f);character.rectTransform.anchoredPosition=portraitHome+Vector2.right*(1-t)*18;characterGroup.alpha=.4f+.6f*t;
   nameText.text=r?"博丽 灵梦":"雾雨 魔理沙";nameText.color=r?new Color(1,.72f,.69f):new Color(.94f,.82f,.5f);shotText.text=r?"乐园的巫女 · 霊符／追踪御札":"普通的魔法使 · 魔符／贯穿激光";weaponText.text=r?"高速　中央散弹，两翼御札追踪":"高速　星弹齐射，迅速换位";focusText.text=r?"低速　中央散弹收束，两翼继续追踪":"低速　集中正面火力，贯穿敌阵";bombText.text=r?"符卡　梦想封印　／　清弹与追击":"符卡　Master Spark　／　清弹与贯穿";
   reimu.color=r?Paper:new Color(.58f,.52f,.6f);marisa.color=r?new Color(.58f,.52f,.6f):Paper;reimu.text=r?"◆ 灵梦 A":"灵梦 A";marisa.text=r?"魔理沙 B":"◆ 魔理沙 B";characterSeal.color=r?Red:Amber;
   int level=(int)g.EffectiveDifficulty;
   for(int i=0;i<difficultyChoices.Length;i++){
    difficultyChoices[i].color=i==level?Paper:Muted;
    difficultySeals[i].enabled=i==level;
   }
   difficultyText.text=DifficultyReadings[level];
   difficultyText.color=Gold;
   routeText.text=g.campaign.fullRoute?"六面主线　／　天生路 → 九峰之巅":g.campaign.extraRun?"Extra　／　金刚碑的百年旧梦":g.IsSpellPractice?"符卡练习　／　重访一场决斗":g.challenge?"短程试炼　／　一段归途":"关卡练习　／　择一处山水";
  }
  scoreValue.text=g.score.ToString("D9");recordValue.text=g.highScore.ToString("D9");powerValue.text=(g.power/100f).ToString("F2");for(int tier=0;tier<powerSegments.Length;tier++){
   powerSegments[tier].rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,39*Mathf.Clamp01(g.power/100f-tier));
  }
  grazeValue.text=g.graze.ToString();pointValue.text=g.points.ToString();for(int i=0;i<8;i++){lifeMarks[i].color=new Color(.94f,.52f,.59f,i<g.lives?1:.12f);bombMarks[i].color=new Color(.67f,.8f,.73f,i<g.bombs?1:.12f);}
  game.bannerText.enabled=g.state!="Title"&&!g.cutin.activeSelf;
  if(g.state=="StageClear"){clearHeading.text=g.campaign.Current.location+" · 云路暂歇";int next=Mathf.Min(g.campaign.stageIndex+1,g.campaign.stages.Length-1);clearRoute.text=g.campaign.BossName+"让出了山路\n下一站　"+g.campaign.stages[next].location;clearBonus.text="PLAYER +1　　BOMB +1\n分数、Power 与擦弹继续累计";}
  stageText.text=g.EffectiveDifficulty.ToString().ToUpperInvariant()+"\n"+g.campaign.Current.location;timer.text=g.bossActive?Mathf.CeilToInt(g.phaseTime).ToString("D2"):"";timer.color=g.phaseTime<=5?Color.Lerp(Paper,new Color(1,.42f,.37f),Mathf.Repeat(g.phaseTime,1)):g.phaseTime<10?Amber:Paper;
  if(g.bossActive&&g.phaseIndex>=0){if(lastPhase!=g.phaseIndex){lastPhase=g.phaseIndex;phaseAt=Time.unscaledTime;}spellTitle.text=g.playerSpell!=null&&g.playerSpell.active?(g.selectedCharacter==0?"霊符「梦想封印」":"恋符「Master Spark」"):g.phases[g.phaseIndex].spellName;float t=Mathf.Clamp01((Time.unscaledTime-phaseAt)/.3f);game.cutinPortrait.rectTransform.anchoredPosition=new Vector2(85+(1-t)*35,20);}
  else {lastPhase=-99;if(g.playerSpell!=null&&g.playerSpell.active)spellTitle.text=g.selectedCharacter==0?"霊符「梦想封印」":"恋符「Master Spark」";}
  if(g.state=="Paused"&&pauseButtons.Count>0){if(Input.GetKeyDown(KeyCode.DownArrow))pauseIndex=(pauseIndex+1)%pauseButtons.Count;if(Input.GetKeyDown(KeyCode.UpArrow))pauseIndex=(pauseIndex+pauseButtons.Count-1)%pauseButtons.Count;for(int i=0;i<pauseButtons.Count;i++)pauseButtons[i].GetComponentInChildren<Text>().color=i==pauseIndex?Gold:Paper;pauseSeal.rectTransform.anchoredPosition=new Vector2(-84,30-pauseIndex*30);if(Input.GetKeyDown(KeyCode.UpArrow)||Input.GetKeyDown(KeyCode.DownArrow))PlayMenuMove();if(Input.GetKeyDown(KeyCode.Z)||Input.GetKeyDown(KeyCode.Return))pauseButtons[pauseIndex].onClick.Invoke();}
  if(g.state=="Result"){
   float progress=Mathf.Clamp01((Time.unscaledTime-resultAt)/.55f);
   resultHeading.text=g.outcome=="Victory"?(g.usedContinue?"借月重行":"云归九峰"):"归途未明";
   string category=g.outcome=="Victory"?(g.usedContinue?"Continue Clear":"无续关"):"Game Over";
   resultContext.text=category+"　／　"+g.EffectiveDifficulty+"　／　"+g.campaign.Current.location;
   resultScore.text=Mathf.RoundToInt(g.score*progress).ToString("N0");
   resultValues[0].text=g.graze.ToString();
   resultValues[1].text=g.points.ToString();
   resultValues[2].text=g.captures.ToString();
   resultValues[3].text=g.misses.ToString();
   resultValues[4].text=g.bombsUsed.ToString();
   resultValues[5].text=g.continueCount.ToString();
  }
 }
}
public class JourneyPageFade:MonoBehaviour {
 public float duration=.18f;CanvasGroup group;float at;
 void OnEnable(){group=GetComponent<CanvasGroup>();if(!group)group=gameObject.AddComponent<CanvasGroup>();group.alpha=0;at=Time.unscaledTime;}
 void Update(){if(group)group.alpha=Mathf.Clamp01((Time.unscaledTime-at)/duration);}
}
public class JourneyMenuFeedback:MonoBehaviour,IPointerEnterHandler,IPointerClickHandler {
 public CloudHeaven game;
 public void OnPointerEnter(PointerEventData e){if(game&&game.sfx&&game.titlePresentation.moveSound)game.sfx.PlayOneShot(game.titlePresentation.moveSound,.16f);}
 public void OnPointerClick(PointerEventData e){if(game&&game.sfx&&game.titlePresentation.confirmSound)game.sfx.PlayOneShot(game.titlePresentation.confirmSound,.2f);}
}
