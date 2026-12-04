using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public partial class CloudHeaven : MonoBehaviour {
 public TitleScreen titlePresentation;public RawImage playfieldView;public Text difficultyLabel;public StageCampaign campaign;public float phaseMaxHP,phaseElapsed;public float bossDamageScale=1f;public bool IsSpellPractice=>practice&&preview;public MusicDirector music;public ArtCatalog art;public StoryPlayer story;
 public Camera battleCamera;public Canvas canvas; public Image background,playerPortrait,bossPortrait,cutinPortrait;
 public GameObject titlePage,selectPage,hud,dialoguePage,pausePage,resultPage,settingsPage,creditsPage;
 public Text titleText,selectionText,hudScore,hudStats,hudStage,hudHelp,dialogueName,dialogueText,resultText,bannerText,musicText,settingsText,creditsText;
 public Slider musicSlider;public Image bossHPFill; public Text bossLabel;
 public GameObject bossBar,cutin;public BulletPattern[] phases;public BulletPattern[] library;
 [Header("可亲自调校的操作参数")]
 public float reimuSpeed=4.25f,marisaSpeed=5.2f,focusSpeed=1.9f,reimuHitRadius=.055f,marisaHitRadius=.07f,grazeRadius=.30f;
 public float shotInterval=.11f,deathbombWindow=.12f,respawnInvulnerability=2.5f;public int initialLives=3,initialBombs=3;
 public float stageSeconds=84,challengeStageSeconds=18;public bool easy=true,challenge,practice;public int selectedCharacter;
 public string state="Title",outcome=""; public int score,highScore,lives,bombs,power,points,graze,captures,misses,bombsUsed;
 public float stageTime,bossTime,phaseTime,phaseHP;public int phaseIndex; public bool bossActive,phaseEligible,focused;
 public Vector2 playerPos=new Vector2(0,-3.7f),bossPos;public float invincibleUntil,deathPendingUntil=-1,bombUntil;
 public GameObject player,hitPoint,boss,deathRing;SpriteRenderer playerRenderer,bossRenderer;Rigidbody2D playerBody;
 public List<STGBullet> bullets=new List<STGBullet>();public List<STGEnemy> enemies=new List<STGEnemy>();public List<STGItem> items=new List<STGItem>();
 public int poolCapacity=1800,peakActive,shotsFired,enemiesKilled,enemyShots,playerHits,poolExhaustions;public int activeBullets;
 public AudioSource bgm,sfx;public string bgmName;public float musicVolume=.5f;public string inputMode="键盘";
 BossDefeatEffect defeatEffect;CharacterVisual playerVisual; float cutinUntil; Sprite[] bulletSprites;Sprite fairy,powerSprite,pointSprite,bombSprite,lifeSprite;int bulletCursor,itemCursor,enemyCursor;float shotClock,waveClock,fireClock,rotation,bannerUntil,dialogueClock,bombTick;
 int waveNumber;bool preview;Vector2 debugMove;bool debugShoot,debugFocus,debugInput;float simulationTime;int scheduledWave,patternVolley;bool phaseTransition;float transitionUntil;List<string[]> dialogue;int lineIndex;Action dialogueDone;bool disposed;
 Sprite R(string path)=>(art?art.Get(path):null)??Resources.Load<Sprite>("STG/"+path);
 Sprite Old(string path)=>(art?art.Get(path):null)??Resources.Load<Sprite>("Jinyun/Art/"+path);
 public float HitRadius=>selectedCharacter==0?reimuHitRadius:marisaHitRadius;
 public float CurrentSpeed=>focused?focusSpeed:(selectedCharacter==0?reimuSpeed:marisaSpeed);
 string CharacterName=>selectedCharacter==0?"博丽灵梦 A · 追踪御札":"雾雨魔理沙 B · 贯穿激光";
 public void Awake(){
  Time.timeScale=1;Time.fixedDeltaTime=1f/120f;highScore=PlayerPrefs.GetInt("CloudHeaven.Best",0);easy=PlayerPrefs.GetInt("CloudHeaven.Easy",0)==1;difficulty=(DanmakuDifficulty)Mathf.Clamp(PlayerPrefs.GetInt("CloudHeaven.DanmakuDifficulty",easy?0:1),0,3);easy=difficulty==DanmakuDifficulty.Easy;musicVolume=PlayerPrefs.GetFloat("CloudHeaven.Music",.5f);
  bgm=gameObject.AddComponent<AudioSource>();bgm.loop=true;bgm.volume=musicVolume;sfx=gameObject.AddComponent<AudioSource>();sfx.volume=.24f;LoadCombatAudio();
  bulletSprites=new[]{R("Bullets/RiceRed"),R("Bullets/RiceCyan"),R("Bullets/RoundGold"),R("Bullets/StarPink"),R("Bullets/Amulet"),R("Bullets/Laser")};fairy=R("Characters/Fairy");powerSprite=R("Items/Power");pointSprite=R("Items/Point");bombSprite=R("Items/Bomb");lifeSprite=R("Items/Life");CreatePools();CreateActors();musicSlider.value=musicVolume;ShowTitle();
 }
 void CreatePools(){
  var pool=new GameObject("预热对象池");pool.transform.SetParent(transform);
  for(int i=0;i<poolCapacity;i++){var g=new GameObject("Bullet_"+i);g.transform.SetParent(pool.transform);var sr=g.AddComponent<SpriteRenderer>();sr.sortingOrder=20;g.SetActive(false);bullets.Add(new STGBullet{go=g,renderer=sr});}
  for(int i=0;i<32;i++){var g=new GameObject("Enemy_"+i);g.transform.SetParent(pool.transform);var sr=g.AddComponent<SpriteRenderer>();sr.sprite=fairy;sr.sortingOrder=12;g.transform.localScale=Vector3.one*.9f;g.SetActive(false);var visual=g.AddComponent<CharacterVisual>();var profile=CharacterProfile.Find("BambooFairy");if(profile)visual.Bind(profile);enemies.Add(new STGEnemy{go=g,renderer=sr});}
  for(int i=0;i<160;i++){var g=new GameObject("Item_"+i,typeof(SpriteRenderer));g.transform.SetParent(pool.transform);g.GetComponent<SpriteRenderer>().sortingOrder=22;g.SetActive(false);items.Add(new STGItem{go=g});}
 }
 void CreateActors(){
  player=new GameObject("Player",typeof(SpriteRenderer),typeof(Rigidbody2D),typeof(CircleCollider2D));playerRenderer=player.GetComponent<SpriteRenderer>();playerRenderer.sortingOrder=30;player.transform.localScale=Vector3.one*.8f;playerBody=player.GetComponent<Rigidbody2D>();playerBody.bodyType=RigidbodyType2D.Kinematic;playerBody.gravityScale=0;playerBody.interpolation=RigidbodyInterpolation2D.None;var collider=player.GetComponent<CircleCollider2D>();collider.isTrigger=true;collider.radius=reimuHitRadius/.8f;
  hitPoint=new GameObject("真实判定点",typeof(SpriteRenderer));var hs=hitPoint.GetComponent<SpriteRenderer>();hs.sprite=R("Items/HitPoint");hs.sortingOrder=40;
  boss=new GameObject("青筠_Boss",typeof(SpriteRenderer),typeof(CircleCollider2D));bossRenderer=boss.GetComponent<SpriteRenderer>();bossRenderer.sprite=R("Characters/Qingyun");bossRenderer.sortingOrder=15;var bossVisual=boss.AddComponent<CharacterVisual>();var bossProfile=CharacterProfile.Find("Qingyun");if(bossProfile)bossVisual.Bind(bossProfile);boss.transform.localScale=Vector3.one*.75f;boss.GetComponent<CircleCollider2D>().radius=.42f;boss.GetComponent<CircleCollider2D>().isTrigger=true;
  var fx=new GameObject("BossDefeatVisual",typeof(SpriteRenderer),typeof(CharacterVisual),typeof(BossDefeatEffect));fx.GetComponent<SpriteRenderer>().sortingOrder=24;defeatEffect=fx.GetComponent<BossDefeatEffect>();defeatEffect.profile=CharacterProfile.Find("Qingyun");fx.SetActive(false);
  deathRing=new GameObject("BombWave",typeof(SpriteRenderer));deathRing.GetComponent<SpriteRenderer>().sprite=R("Items/BombRing");deathRing.GetComponent<SpriteRenderer>().sortingOrder=5;deathRing.SetActive(false);
 }
 void HidePages(){if(titlePresentation)titlePresentation.Hide();background.enabled=true;if(playfieldView)playfieldView.enabled=true;if(musicText)musicText.enabled=true;foreach(var p in new[]{titlePage,selectPage,hud,dialoguePage,pausePage,resultPage,settingsPage,creditsPage})p.SetActive(false);}
 public void ShowTitle(){ResetCombatAudio();HideContinue();if(story)story.Cancel();state="Title";bannerText.text="";bannerUntil=0;if(campaign)campaign.Hide();Time.timeScale=1;ClearAll();HidePages();titlePage.SetActive(!titlePresentation);if(titlePresentation){background.enabled=false;if(playfieldView)playfieldView.enabled=false;if(musicText)musicText.enabled=false;titlePresentation.Present();}bossBar.SetActive(false);cutin.SetActive(false);player.SetActive(false);boss.SetActive(false);hitPoint.SetActive(false);deathRing.SetActive(false);if(defeatEffect)defeatEffect.gameObject.SetActive(false);titleText.text=TitleScreen.OfficialName;ChangeMusic("Title");background.sprite=Old("Backgrounds/Title");}
 public void Story(){challenge=false;practice=false;campaign.SelectRoute();OpenSelect();}
 public void Challenge(){challenge=true;practice=false;campaign.Single();OpenSelect();}
 public void StagePractice(){challenge=false;practice=true;preview=false;campaign.Single();OpenSelect();}
 public void SpellPractice(){challenge=false;practice=true;preview=true;campaign.Single();OpenSelect();}
 public void OpenCharacterSelect(){OpenSelect();}
 void OpenSelect(){HidePages();selectPage.SetActive(true);state="Select";campaign.UpdateSelection();Select(selectedCharacter);}
 public void Reimu(){Select(0);}public void Marisa(){Select(1);}
 public void Select(int id){selectedCharacter=id;
  var profile=CharacterProfile.Find(id==0?"Reimu":"Marisa");
  var portraitView=playerPortrait.GetComponent<PortraitPresenter>();
  if(portraitView){
   portraitView.enabled=!profile.selectionPortrait;
   if(portraitView.enabled)portraitView.Present(profile);
  }
  playerPortrait.sprite=profile.selectionPortrait?profile.selectionPortrait:profile.portrait;
  selectionText.text=CharacterName+"\n\n"+(id==0?"小判定 / 精确操控\n中央散弹，两翼御札追踪最近敌机\nX：梦想封印":"高速 / 正面火力\n星弹与贯穿激光\nX：Master Spark")+"\n\n"+(challenge?"短程试炼 · 约60至90秒":practice?(preview?"符卡练习 · 直接进入非符/符卡":"关卡练习 · 可选全部七关"):campaign.fullRoute?"六面主线 · 保留分数和火力":campaign.extraRun?"Extra · 嘉陵百年梦":"完整一关");RefreshDifficultyLabel();}
 public void ToggleDifficulty(){SetDifficulty((DanmakuDifficulty)(((int)EffectiveDifficulty+1)%4));}
 public void SetDifficulty(DanmakuDifficulty value){difficulty=value;easy=difficulty==DanmakuDifficulty.Easy;PlayerPrefs.SetInt("CloudHeaven.DanmakuDifficulty",(int)difficulty);PlayerPrefs.SetInt("CloudHeaven.Easy",easy?1:0);if(state=="Select")Select(selectedCharacter);SettingsLabel();}
 public void ToggleSettings(){settingsPage.SetActive(!settingsPage.activeSelf);SettingsLabel();}
 public void RefreshDifficultyLabel(){if(difficultyLabel){difficultyLabel.text="当前："+EffectiveDifficulty+" · 点击切换";difficultyLabel.color=easy?new Color(.65f,1,.75f):new Color(1,.83f,.48f);}}
 void SettingsLabel(){RefreshDifficultyLabel();settingsText.text=("难度："+EffectiveDifficulty)+"\nZ 射击  /  Shift 低速\nX 符卡  /  Esc 暂停\n方向键或WASD移动\n音量及难度会保存";}
 public void Volume(float v){musicVolume=v;if(bgm)bgm.volume=v;if(music)music.SetVolume(v);PlayerPrefs.SetFloat("CloudHeaven.Music",v);}
 public void Credits(){creditsPage.SetActive(!creditsPage.activeSelf);}
 public void Begin(){if(music)music.PauseTimeline(false);
  ClearAll();HidePages();score=points=graze=captures=misses=bombsUsed=0;lives=initialLives;bombs=initialBombs;power=100;simulationTime=0;ResetCombatAudio();outcome="";Time.timeScale=1;campaign.BeginRun();InitializeCredits();LoadActor();EnterStage();
  Debug.Log("STG_BEGIN "+CharacterName+" stage="+campaign.Current.stageId+" route="+campaign.fullRoute);
 }
 public void EnterStage(){
  if(story)story.Cancel();ClearAll();HidePages();hud.SetActive(true);state="Stage";stageTime=bossTime=phaseTime=phaseElapsed=0;phaseIndex=-1;bossActive=false;waveNumber=scheduledWave=0;shotClock=waveClock=fireClock=rotation=0;deathPendingUntil=-1;bombUntil=0;invincibleUntil=simulationTime+2;phaseTransition=false;playerPos=new Vector2(0,-3.7f);player.transform.position=playerPos;playerBody.position=playerPos;player.SetActive(true);playerVisual.ResetFlight();boss.SetActive(false);bossBar.SetActive(false);cutin.SetActive(false);hitPoint.SetActive(false);deathRing.SetActive(false);defeatEffect.gameObject.SetActive(false);
  campaign.Configure();var st=campaign.Current;background.sprite=st.background;ChangeMusic(st.stageMusic);var profile=CharacterProfile.Find(st.bossId);boss.name=profile.displayName+"_Boss";boss.GetComponent<CharacterVisual>().Bind(profile);bossRenderer.sprite=profile.idle[0];defeatEffect.profile=profile;Banner(st.title+"\n"+st.location,3);
  ResetStageWorld();if(practice&&preview){StartBoss();AdvanceDialogueAll();}else if(!challenge&&!practice)PlayStageStory("prologue",()=>{state="Stage";ChangeMusic(st.stageMusic);});Refresh();
 }
 public void PlayStageStory(string scene,Action done){PlayStory(scene,done);}
 public void EndRun(bool win){End(win);}
 public void ClearBattle(){ClearAll();}
 void PlayStory(string scene,Action done){state="Dialogue";if(story&&story.Play(campaign.StoryId(scene),done))return;state=bossActive?"Boss":"Stage";done?.Invoke();}
 public void StoryMusic(string name){ChangeMusic(name);}
 public void StoryBanner(string text){Banner(text,2);}
 void LoadActor(){var profile=CharacterProfile.Find(selectedCharacter==0?"Reimu":"Marisa");if(!playerVisual)playerVisual=player.AddComponent<CharacterVisual>();if(profile){playerVisual.Bind(profile);if(selectedCharacter==0)reimuHitRadius=profile.hitRadius;else marisaHitRadius=profile.hitRadius;}player.GetComponent<CircleCollider2D>().radius=HitRadius/.8f;}
 void StartDialogue(string[][] src,Action done){dialogue=new List<string[]>(src);lineIndex=0;dialogueDone=done;state="Dialogue";dialoguePage.SetActive(true);DisplayLine();}
 void DisplayLine(){dialogueName.text=dialogue[lineIndex][0];dialogueText.text=dialogue[lineIndex][1];}
 public void NextLine(){if(story&&story.playing){story.Next();return;}if(state!="Dialogue")return;lineIndex++;if(lineIndex<dialogue.Count)DisplayLine();else{dialoguePage.SetActive(false);var a=dialogueDone;dialogueDone=null;a?.Invoke();}}
 public void AdvanceDialogueAll(){if(story&&story.playing){story.SkipAll();return;}int guard=16;while(state=="Dialogue"&&guard-->0)NextLine();}
 public void Pause(){if(state=="Paused"){state=bossActive?"Boss":"Stage";pausePage.SetActive(false);Time.timeScale=1;sfx.UnPause();if(music)music.PauseTimeline(false);}else if(state=="Stage"||state=="Boss"){state="Paused";pausePage.SetActive(true);Time.timeScale=0;sfx.Pause();if(music)music.PauseTimeline(true);}}
 void Update(){TickContinue();if(state=="Continue"||state=="Reviving")return;
  if(state=="Select"&&Input.GetKeyDown(KeyCode.X)){ShowTitle();return;}
  if(state=="Select"&&(Input.GetKeyDown(KeyCode.LeftArrow)||Input.GetKeyDown(KeyCode.RightArrow)))Select(1-selectedCharacter);
  if(state=="Select"&&(Input.GetKeyDown(KeyCode.Z)||Input.GetKeyDown(KeyCode.Return))){Begin();return;}
  if(state=="Result"&&Input.GetKeyDown(KeyCode.X)){ShowTitle();return;}
  if(state=="Paused"&&Input.GetKeyDown(KeyCode.X)){Pause();return;}
  if(state=="Dialogue")return;
  if(Input.GetKeyDown(KeyCode.Escape))Pause();
  if(state!="Stage"&&state!="Boss")return;
  if(Input.GetKeyDown(KeyCode.X))Bomb();
  playerRenderer.color=simulationTime<invincibleUntil?new Color(1,1,1,Mathf.Sin(simulationTime*35)>.0f?.42f:1):Color.white;
  if(simulationTime>bannerUntil)bannerText.text="";
  if(cutin.activeSelf&&simulationTime>cutinUntil)cutin.SetActive(false);
  if(deathRing.activeSelf){float t=Mathf.Clamp01((bombUntil-simulationTime)/2.4f);deathRing.transform.position=playerPos;deathRing.transform.localScale=Vector3.one*(2+(1-t)*18);deathRing.GetComponent<SpriteRenderer>().color=new Color(.7f,.9f,1,.3f*t);if(t<=0)deathRing.SetActive(false);}
  Refresh();
 }
 public void SetTestInput(Vector2 move,bool shoot,bool focus){debugInput=true;debugMove=move;debugShoot=shoot;debugFocus=focus;}
 public void ClearTestInput(){debugInput=false;}
 void FixedUpdate(){if(developerMode&&developerPaused)return;if(state!="Stage"&&state!="Boss")return;Step(Time.fixedDeltaTime);if(developerMode){for(int extra=1;extra<Mathf.FloorToInt(developerSpeed);extra++)Step(Time.fixedDeltaTime);}}
 public void Step(float dt){if(state!="Stage"&&state!="Boss")return;
  simulationTime+=dt;Vector2 movement=debugInput?debugMove:new Vector2((Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0)+Input.GetAxisRaw("Horizontal"),(Input.GetKey(KeyCode.W)?1:0)-(Input.GetKey(KeyCode.S)?1:0)+Input.GetAxisRaw("Vertical"));movement=Vector2.ClampMagnitude(movement,1);focused=debugInput?debugFocus:Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift);
  if(deathPendingUntil>=0&&simulationTime>=deathPendingUntil)Miss();if(state!="Stage"&&state!="Boss")return;
  if(deathPendingUntil<0){playerPos+=movement*CurrentSpeed*dt;playerPos.x=Mathf.Clamp(playerPos.x,-3.85f,3.85f);playerPos.y=Mathf.Clamp(playerPos.y,-4.55f,4.5f);playerBody.position=playerPos;player.transform.position=playerPos;}
  bool shoot=debugInput?debugShoot:Input.GetKey(KeyCode.Z);shotClock-=dt;if(shoot&&shotClock<=0&&deathPendingUntil<0){FirePlayer();shotClock=shotInterval;}
  if(state=="Stage"&&stageWorld!=null){RunStageWorld(dt);}else if(state=="Stage"){stageTime+=dt;var waves=campaign.Current.waves;float clock=challenge?stageTime*stageSeconds/challengeStageSeconds:stageTime;while(scheduledWave<waves.Length&&clock>=waves[scheduledWave].at)SpawnScheduledWave(waves[scheduledWave++]);if(stageTime>=(challenge?challengeStageSeconds:stageSeconds))StartBoss();}
  else if(bossActive){bossTime+=dt;if(phaseTransition){if(simulationTime>=transitionUntil){phaseTransition=false;cutin.SetActive(false);}}else {int previousSecond=Mathf.CeilToInt(phaseTime);
   phaseTime-=dt;phaseElapsed+=dt;
   int secondsLeft=Mathf.CeilToInt(phaseTime);
   if(secondsLeft!=previousSecond && secondsLeft>0 && secondsLeft<=5)CombatSound(CombatCue.TimeWarning,.42f);
   if(danmakuWorld==null){
    var pattern=phases[phaseIndex];
    var stage=campaign.Current;
    bossPos=new Vector2(Mathf.Sin(bossTime*stage.bossMoveSpeed)*stage.bossMoveAmplitude,3.25f+Mathf.Sin(bossTime*.4f)*.2f);
    boss.transform.position=bossPos;
    fireClock-=dt;
    if(fireClock<=0&&!pattern.design){
     EmitPattern(pattern,bossPos);
     if(pattern.multiEmitter){
      EmitPattern(pattern,bossPos+Vector2.left*1.15f);
      EmitPattern(pattern,bossPos+Vector2.right*1.15f);
     }
     fireClock=pattern.interval*(easy?1.12f:1)*(challenge?.85f:1);
    }
   }
   if(phaseTime<=0)FinishPhase(false);}}
  int grazeBefore=graze;
  UpdateEnemies(dt);UpdateBullets(dt);UpdateItems(dt);StepDanmaku(dt);StepLegacyBeams(dt);
  if(graze>grazeBefore)CombatSound(CombatCue.Graze,.42f,ref grazeCueAt,.09f);
  if(playerSpell!=null)playerSpell.Step(dt);
  if(state=="Stage"||state=="Boss"){
   playerVisual.StepFlight(dt,movement.x,focused,simulationTime<bombUntil,deathPendingUntil>=0);
   hitPoint.SetActive(focused);
   hitPoint.transform.position=playerPos;
   hitPoint.transform.localScale=Vector3.one*(HitRadius*2/.1875f);
  }
  activeBullets=0;foreach(var b in bullets)if(b.active)activeBullets++;peakActive=Mathf.Max(peakActive,activeBullets);
 }
 void FirePlayer(){
  shotsFired++;
  int tier=power/100;
  CombatSound(selectedCharacter==0?CombatCue.ReimuShot:CombatCue.MarisaShot,.17f);
  if(selectedCharacter==0){
   int width=tier>=3?2:1;
   float spacing=focused?3f:8f;
   for(int lane=-width;lane<=width;lane++){
    float angle=lane*spacing*Mathf.Deg2Rad;
    var direction=new Vector2(Mathf.Sin(angle),Mathf.Cos(angle));
    SpawnBullet(playerPos+new Vector2(lane*.055f,.27f),direction*14,true,0,.065f,5f+tier);
   }
   for(int side=-1;side<=1;side+=2){
    var origin=playerPos+new Vector2(side*(focused?.30f:.52f),.08f);
    var charm=SpawnBullet(origin,new Vector2(side*(focused?1.2f:3.3f),11f),true,4,.07f,4f+1.25f*tier);
    if(charm!=null)charm.homing=true;
   }
  }
  else {for(int i=-1;i<=1;i+=2)SpawnBullet(playerPos+new Vector2(i*.16f,.25f),new Vector2(focused?-i*.22f:i*1.7f,focused?26:15),true,3,.075f,13+tier*3);if(tier>=1){var laser=SpawnBullet(playerPos+Vector2.up*.9f,Vector2.up*19,true,5,.15f,14+tier*4);if(laser!=null){laser.pierce=true;laser.go.transform.localScale=new Vector3(.10f,1.8f,1);}}}
 }
 public STGBullet SpawnBullet(Vector2 pos,Vector2 velocity,bool friendly,int sprite,float radius,float damage=1,float accel=0,float turnDelay=0,float turnAngle=0,float life=9){
  STGBullet b=null;for(int i=0;i<bullets.Count;i++){var candidate=bullets[bulletCursor++%bullets.Count];if(!candidate.active){b=candidate;break;}}if(b==null){poolExhaustions++;return null;}
  b.active=true;b.external=false;b.friendly=friendly;b.homing=b.pierce=b.grazed=false;b.pos=b.previous=pos;b.velocity=velocity;b.age=0;b.life=life;b.radius=radius;b.damage=damage;b.accel=accel;b.turnDelay=turnDelay;b.turnAngle=turnAngle;b.ResetHits();b.renderer.sprite=bulletSprites[Mathf.Clamp(sprite,0,bulletSprites.Length-1)];b.renderer.color=Color.white;b.renderer.sortingOrder=friendly?16:22;b.go.transform.position=pos;
  float w=friendly?.18f:radius*2.6f;float h=sprite==0||sprite==1?w*1.7f:w;b.go.transform.localScale=new Vector3(w/(b.renderer.sprite.rect.width/b.renderer.sprite.pixelsPerUnit),h/(b.renderer.sprite.rect.height/b.renderer.sprite.pixelsPerUnit),1);b.go.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(velocity.y,velocity.x)*Mathf.Rad2Deg-90);b.go.SetActive(true);return b;
 }
 public static float SegmentDistance(Vector2 p,Vector2 a,Vector2 b){var d=b-a;float t=d.sqrMagnitude<1e-9f?0:Mathf.Clamp01(Vector2.Dot(p-a,d)/d.sqrMagnitude);return Vector2.Distance(p,a+d*t);}
 void UpdateBullets(float dt){foreach(var b in bullets){if(!b.active||b.external)continue;b.previous=b.pos;b.age+=dt;
   if(b.homing){
    Vector2 target=bossPos;
    float best=bossActive?(bossPos-b.pos).sqrMagnitude:float.PositiveInfinity;
    foreach(var enemy in enemies){
     if(!enemy.active)continue;
     float distance=(enemy.pos-b.pos).sqrMagnitude;
     if(distance<best){best=distance;target=enemy.pos;}
    }
    if(!float.IsPositiveInfinity(best)&&best>.00001f){
     float heading=Mathf.Atan2(b.velocity.y,b.velocity.x)*Mathf.Rad2Deg;
     Vector2 delta=target-b.pos;
     float angle=Mathf.MoveTowardsAngle(heading,Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg,320f*dt);
     float radians=angle*Mathf.Deg2Rad;
     b.velocity=new Vector2(Mathf.Cos(radians),Mathf.Sin(radians))*b.velocity.magnitude;
     b.go.transform.rotation=Quaternion.Euler(0,0,angle-90);
    }
   }
   if(b.accel!=0)b.velocity=b.velocity.normalized*Mathf.Max(.3f,b.velocity.magnitude+b.accel*dt);
   if(b.turnDelay>0&&b.age>=b.turnDelay){b.velocity=Quaternion.Euler(0,0,b.turnAngle)*b.velocity;b.turnDelay=0;}
   b.pos+=b.velocity*dt;b.go.transform.position=b.pos;
   if(b.age>b.life||Mathf.Abs(b.pos.x)>5.3f||Mathf.Abs(b.pos.y)>6){b.Hide();continue;}
   if(b.friendly){
    if(bossActive&&!phaseTransition&&SegmentDistance(bossPos,b.previous,b.pos)<.43f+b.radius&&b.CanHit(int.MinValue,simulationTime)){DamageBoss(b.damage);if(!b.active)continue;if(!b.pierce){b.Hide();continue;}}
    foreach(var e in enemies){if(!e.active)continue;if(SegmentDistance(e.pos,b.previous,b.pos)<.22f+b.radius&&b.CanHit(e.hitId,simulationTime)){DamageEnemy(e,b.damage);if(!b.pierce){b.Hide();break;}}}
   }else {float dist=SegmentDistance(playerPos,b.previous,b.pos);if(dist<HitRadius+b.radius){if(simulationTime>=invincibleUntil&&simulationTime>=bombUntil&&deathPendingUntil<0){playerHits++;deathPendingUntil=simulationTime+deathbombWindow;Banner("决死窗口 · X",.2f);}b.Hide();}
    else if(!b.grazed&&dist<grazeRadius+b.radius){b.grazed=true;graze++;score+=20;}}
  }}
 void SpawnScheduledWave(StageWave wave){waveNumber++;for(int i=0;i<wave.count;i++){var e=AcquireEnemy();if(e==null)return;e.active=true;e.age=0;e.hp=wave.hp;e.path=wave.path;e.pattern=wave.attack;e.speed=wave.speed;e.shotInterval=wave.interval;e.origin=wave.origin+Vector2.right*(i-(wave.count-1)*.5f)*wave.spacing;e.pos=e.origin;e.nextShot=.7f+i*.12f;e.go.SetActive(true);var v=e.go.GetComponent<CharacterVisual>();var p=CharacterProfile.Find(wave.enemy);if(p&&v.profile!=p)v.Bind(p);e.renderer.color=Color.white;e.go.transform.position=e.pos;}}
 int enemyHitSequence;
 STGEnemy AcquireEnemy(){for(int i=0;i<enemies.Count;i++){var e=enemies[enemyCursor++%enemies.Count];if(!e.active){e.hitId=++enemyHitSequence;return e;}}return null;}
 void UpdateEnemies(float dt){if(stageWorld!=null)return;foreach(var e in enemies){if(!e.active)continue;e.age+=dt;float t=e.age*e.speed;Vector2 path=e.path==0?new Vector2(Mathf.Sin(t*1.4f)*.6f,-t):e.path==1?new Vector2(Mathf.Sin(t*.8f)*1.3f,-t*.85f):e.path==2?new Vector2(Mathf.Sin(t*1.2f)*.8f,-Mathf.Min(t,2.4f)-Mathf.Max(0,t-5)*1.6f):e.path==3?new Vector2(t*1.25f,-t*.55f):new Vector2(-t*1.25f,-t*.55f);e.pos=e.origin+path;e.go.transform.position=e.pos;
  if(e.age>=e.nextShot){e.go.GetComponent<CharacterVisual>().Cast();e.nextShot+=e.shotInterval*(easy?1.25f:1);float aim=Mathf.Atan2(playerPos.y-e.pos.y,playerPos.x-e.pos.x)*Mathf.Rad2Deg;int count=easy?3:5;float speed=easy?1.65f:2.15f;
   // Wave attack ids remain numeric for existing StageDefinition assets: each one now has a distinct read and dodge response.
   switch(e.pattern){
    case 0: { // 自机扇射：窄扇形，迫使玩家横移后及时回位
     for(int j=0;j<count;j++)SpawnEnemyBullet(e.pos,aim+(j-(count-1)*.5f)*12,speed,0,.06f);break;}
    case 1: { // 旋转环：低弹数环形扩散，留出环间穿行空间
     int ring=easy?6:9;for(int j=0;j<ring;j++)SpawnEnemyBullet(e.pos,j*360f/ring+e.age*18,speed*.78f,2,.06f);break;}
    case 2: { // 摆动弹列：朝下展开，缓慢左右扫过而非追踪
     for(int j=0;j<count;j++)SpawnEnemyBullet(e.pos,-90+(j-(count-1)*.5f)*18+Mathf.Sin(e.age*1.6f)*13,speed*.92f,1,.058f);break;}
    case 3: { // 延迟折返：少量子弹先直行，再交替拐弯
     int hooks=easy?3:4;for(int j=0;j<hooks;j++)SpawnEnemyBullet(e.pos,aim+(j-(hooks-1)*.5f)*10,speed*.88f,3,.065f,0,.85f,j%2==0?28:-28);break;}
    default: { // 快速点射：三枚紧凑高速针弹，威胁明确且有较宽横向躲避空间
     for(int j=0;j<3;j++)SpawnEnemyBullet(e.pos,aim+(j-1)*5,speed*1.5f,0,.052f);break;}
   }enemyShots++;}
  if(e.pos.y< -5.6f||Mathf.Abs(e.pos.x)>5.8f)e.Hide();if(Vector2.Distance(e.pos,playerPos)<.2f+HitRadius&&simulationTime>=invincibleUntil&&deathPendingUntil<0){deathPendingUntil=simulationTime+deathbombWindow;playerHits++;}}}
 public void DamageEnemy(STGEnemy e,float d){if(DamageStageEnemy(e,d))return;if(!e.active)return;e.hp-=d;if(e.hp>0)return;enemiesKilled++;score+=160;SpawnItem(e.pos,0);SpawnItem(e.pos+new Vector2(.12f,.1f),1);if(enemiesKilled%15==0)SpawnItem(e.pos,2);e.Hide();CombatSound(CombatCue.EnemyDown,.42f,ref enemyCueAt,.065f);}
 public void SpawnItem(Vector2 pos,int kind){for(int i=0;i<items.Count;i++){var it=items[itemCursor++%items.Count];if(it.active)continue;it.active=true;it.kind=kind;it.pos=pos;it.age=0;it.magnet=false;var sr=it.go.GetComponent<SpriteRenderer>();sr.sprite=kind==0?powerSprite:kind==1?pointSprite:kind==2?bombSprite:lifeSprite;it.go.transform.localScale=Vector3.one*.5f;it.go.transform.position=pos;it.go.SetActive(true);return;}}
 void UpdateItems(float dt){foreach(var it in items){if(!it.active)continue;it.age+=dt;it.magnet|=playerPos.y>2.1f||simulationTime<bombUntil||Vector2.Distance(it.pos,playerPos)<(focused?.9f:.5f);it.pos+=it.magnet?(playerPos-it.pos).normalized*8*dt:new Vector2(Mathf.Sin(it.age*3)*.08f,-1.05f)*dt;it.go.transform.position=it.pos;if(Vector2.Distance(it.pos,playerPos)<.19f){if(it.kind==0){int before=power;power=Mathf.Min(400,power+4);score+=50;if(power/100>before/100){CombatSound(CombatCue.PowerUp,.60f);pickupCueAt=simulationTime+.14f;}}else if(it.kind==1){points++;score+=100+(playerPos.y>2.1f?100:0);}else if(it.kind==2)bombs=Mathf.Min(8,bombs+1);else lives=Mathf.Min(8,lives+1);it.Hide();CombatSound(CombatCue.Pickup,.48f,ref pickupCueAt,.07f);}else if(it.pos.y< -5.5f)it.Hide();}}
 public void Bomb(){if((state!="Stage"&&state!="Boss")||bombs<=0||simulationTime<bombUntil)return;bombs--;bombsUsed++;deathPendingUntil=-1;phaseEligible=false;if(playerSpell==null)playerSpell=new PlayerSpellController(this);playerSpell.Begin(selectedCharacter);bombUntil=simulationTime+playerSpell.duration;invincibleUntil=bombUntil+.45f;deathRing.SetActive(false);cutin.SetActive(true);cutinPortrait.sprite=CharacterProfile.Find(selectedCharacter==0?"Reimu":"Marisa").cutin;cutinUntil=simulationTime+1.1f;foreach(var label in cutin.GetComponentsInChildren<Text>())label.text=selectedCharacter==0?"博丽灵梦\n梦想封印":"雾雨魔理沙\nMaster Spark";Banner(selectedCharacter==0?"霊符「梦想封印」":"恋符「Master Spark」",2);CombatSound(selectedCharacter==0?CombatCue.ReimuBomb:CombatCue.MarisaBomb,.9f);foreach(var it in items)if(it.active)it.magnet=true;}
 void Miss(){CombatSound(CombatCue.Miss,.85f);deathPendingUntil=-1;lives--;misses++;phaseEligible=false;power=Mathf.Max(0,power-42);for(int i=0;i<4;i++)SpawnItem(playerPos+new Vector2((i-1.5f)*.16f,.3f+i*.1f),0);const float clearRadius = 1.3f;
  // Simulation-owned shots keep their pool slots until their view maps are pruned.
  if(stageWorld!=null)foreach(var shot in stageWorld.shots)if((shot.pos-playerPos).sqrMagnitude<clearRadius*clearRadius)shot.alive=false;
  if(danmakuWorld!=null)foreach(var shot in danmakuWorld.shots)if((shot.pos-playerPos).sqrMagnitude<clearRadius*clearRadius)shot.alive=false;
  foreach(var b in bullets)if(b.active&&!b.friendly&&!b.external&&(b.pos-playerPos).sqrMagnitude<clearRadius*clearRadius)b.Hide();if(lives<=0){OpenContinue();return;}bombs=initialBombs;playerPos=new Vector2(0,-3.7f);playerBody.position=playerPos;player.transform.position=playerPos;invincibleUntil=simulationTime+respawnInvulnerability;Banner("再临 · 无敌 "+respawnInvulnerability+"秒",1.2f);playerVisual.ResetFlight();}
 public void StartBoss(){if(bossActive)return;ClearStageWorld();foreach(var e in enemies)e.Hide();foreach(var b in bullets)if(b.active&&!b.friendly)b.Hide();bossActive=true;bossPos=new Vector2(0,3.3f);boss.transform.position=bossPos;boss.SetActive(true);bossBar.SetActive(true);ChangeMusic(campaign.Current.bossMusic);PlayStory("boss_before",()=>{state="Boss";StartPhase(practice&&preview?campaign.selectedSpell:0);});}
 public void StartPhase(int i){CancelPlayerSpell();ClearDanmaku();foreach(var beam in beams)beam.go.SetActive(false);foreach(var shot in bullets)if(shot.active)shot.Hide();phaseIndex=i;phaseTime=challenge?(phases[i].nonSpell?10:19):phases[i].duration;phaseMaxHP=phases[i].bossHP*(easy&&!phases[i].design?.9f:1)*(challenge?.35f:1);phaseHP=phaseMaxHP;phaseElapsed=0;foreach(var shot in bullets)if(shot.active&&shot.friendly)shot.Hide();phaseEligible=true;rotation=0;patternVolley=0;fireClock=.3f;phaseTransition=true;boss.GetComponent<CharacterVisual>().Cast(1.8f);transitionUntil=simulationTime+1.8f;cutinUntil=transitionUntil;cutin.SetActive(true);cutinPortrait.sprite=CharacterProfile.Find(campaign.Current.bossId).cutin;foreach(var label in cutin.GetComponentsInChildren<Text>())label.text=campaign.BossName+"\n"+campaign.Current.bossTitle;Banner(phases[i].spellName,2);bossLabel.text=campaign.BossName+"  /  "+phases[i].spellName;if(!phases[i].nonSpell)CombatSound(CombatCue.Declaration,.65f);ResetDanmaku(phases[i]);}
 public void DamageBoss(float amount){if(!bossActive||phaseTransition||phaseIndex<0)return;boss.GetComponent<CharacterVisual>().Hit();phaseHP-=Mathf.Max(0,amount)*bossDamageScale;score+=Mathf.RoundToInt(amount*2);if(phaseHP<=0)FinishPhase(true);}
 void FinishPhase(bool defeated){CancelPlayerSpell();bool spell=!phases[phaseIndex].nonSpell;foreach(var beam in beams)beam.go.SetActive(false);foreach(var b in bullets)if(b.active){if(spell&&!b.friendly)SpawnItem(b.pos,1);b.Hide();}ClearDanmaku();if(spell&&defeated&&phaseEligible){captures++;CombatSound(CombatCue.Capture,.75f);int reward=30000+Mathf.RoundToInt(phaseTime*500);score+=reward;Banner("SPELL CARD GET!\n"+reward.ToString("N0"),2.2f);}else if(spell)Banner(defeated?"符卡击破 · 非取得":"符卡时限结束",1.8f);
  if(practice&&preview){End(defeated);return;}if(phaseIndex+1<phases.Length){StartPhase(phaseIndex+1);}else {if(defeatEffect)defeatEffect.Show(boss.transform.position);bossActive=false;boss.SetActive(false);bossBar.SetActive(false);PlayStory("boss_after",()=>campaign.AfterBoss());}}

 public void EmitPattern(BulletPattern p,Vector2 origin){
  origin+=p.emitterOffset;int count=Mathf.Max(2,Mathf.RoundToInt(p.count*(easy?p.easyDensity:1)));float speed=p.speed*(easy?p.easySpeed:1);float aim=Mathf.Atan2(playerPos.y-origin.y,playerPos.x-origin.x)*Mathf.Rad2Deg;rotation+=p.rotationSpeed*p.interval;
  if(p.kind==PatternKind.Laser){int n=Mathf.Max(1,easy?p.easyLaserCount:p.normalLaserCount);for(int j=0;j<n;j++)SpawnLaser(origin,aim+(j-(n-1)*.5f)*p.spread/Mathf.Max(1,n-1),p);return;}
  for(int i=0;i<count;i++){float centered=i-(count-1)*.5f;float angle=p.angle;int sprite=p.kind==PatternKind.Wave?1:p.kind==PatternKind.Ring?2:0;if(p.bulletIndex>=0)sprite=p.bulletIndex;float acceleration=p.acceleration,turnDelay=0,turn=0;
   switch(p.kind){case PatternKind.Fan:angle=aim+centered*p.spread/(count-1);break;case PatternKind.Ring:angle=p.angle+rotation+i*360f/count;break;case PatternKind.Aimed:angle=aim+centered*9;break;case PatternKind.Fixed:angle=p.angle+centered*p.spread/(count-1);break;case PatternKind.Spiral:angle=rotation+i*360f/count;break;case PatternKind.Wave:angle=p.angle+centered*p.laneSpacing+Mathf.Sin(bossTime*1.2f)*p.swayAngle;break;case PatternKind.Accelerating:angle=rotation+i*360f/count;break;case PatternKind.Turning:angle=p.angle+i*360f/count;turnDelay=p.turnDelay;turn=p.turnAngle;break;case PatternKind.Mirror:angle=p.angle+centered*p.laneSpacing+Mathf.Sin(bossTime*.7f)*p.swayAngle;break;case PatternKind.Combo:angle=rotation+i*360f/count;break;}
   var b=SpawnEnemyBullet(origin,angle,speed,sprite,p.radius,acceleration,turnDelay,turn);if(b!=null){b.renderer.color=p.color;if(p.sprite){float w=b.radius*2.6f;float h=(p.kind==PatternKind.Fan||p.kind==PatternKind.Spiral||p.kind==PatternKind.Wave)?w*1.7f:w;b.renderer.sprite=p.sprite;b.go.transform.localScale=new Vector3(w/(p.sprite.rect.width/p.sprite.pixelsPerUnit),h/(p.sprite.rect.height/p.sprite.pixelsPerUnit),1);}}
   if(p.kind==PatternKind.Mirror)SpawnEnemyBullet(new Vector2(-origin.x,origin.y),180-angle,speed,1,p.radius);
  }
  if(p.kind==PatternKind.Combo){int aimed=Mathf.Max(0,easy?p.easyAimedCount:p.normalAimedCount);for(int j=0;j<aimed;j++)SpawnEnemyBullet(origin,aim+(j-(aimed-1)*.5f)*12,speed*.8f,1,.08f);patternVolley++;if(p.comboLaserEvery>0&&patternVolley%p.comboLaserEvery==0)SpawnLaser(new Vector2(Mathf.Sin(bossTime)*2.7f,4.3f),-90,p);}
 }
 STGBullet SpawnEnemyBullet(Vector2 p,float angle,float speed,int sprite,float radius,float accel=0,float delay=0,float turn=0){float a=angle*Mathf.Deg2Rad;return SpawnBullet(p,new Vector2(Mathf.Cos(a),Mathf.Sin(a))*speed,false,sprite,radius,1,accel,delay,turn);}
 class Beam {public GameObject go;public LineRenderer line;public Vector2 origin,dir;public float time,warning,active,width;public bool hit,graze;}
 readonly List<Beam> beams=new List<Beam>();
 void SpawnLaser(Vector2 pos,float angle,BulletPattern p){Beam b=null;foreach(var x in beams)if(!x.go.activeSelf){b=x;break;}if(b==null){var go=new GameObject("PooledLaser");go.transform.SetParent(transform);var lr=go.AddComponent<LineRenderer>();lr.material=new Material(Shader.Find("Sprites/Default"));lr.positionCount=2;lr.sortingOrder=23;b=new Beam{go=go,line=lr};beams.Add(b);}float a=angle*Mathf.Deg2Rad;b.origin=pos;b.dir=new Vector2(Mathf.Cos(a),Mathf.Sin(a));b.time=0;b.warning=p.laserWarning*(easy?1.2f:1);b.active=p.laserActive;b.width=p.laserWidth*(easy?.8f:1);b.hit=b.graze=false;b.go.SetActive(true);}
 void StepLegacyBeams(float dt){if(state!="Boss"&&state!="Stage")return;foreach(var b in beams){if(!b.go.activeSelf)continue;b.time+=dt;if(b.time>b.warning+b.active){b.go.SetActive(false);continue;}bool live=b.time>=b.warning;b.line.startWidth=b.line.endWidth=live?b.width:.025f;b.line.startColor=b.line.endColor=live?new Color(1,.7f,.8f,.9f):new Color(1,.3f,.4f,.45f);b.line.SetPosition(0,b.origin);b.line.SetPosition(1,b.origin+b.dir*14);float d=SegmentDistance(playerPos,b.origin,b.origin+b.dir*14);if(live&&d<HitRadius+b.width*.5f&&simulationTime>=invincibleUntil&&simulationTime>=bombUntil&&deathPendingUntil<0){deathPendingUntil=simulationTime+deathbombWindow;playerHits++;}else if(live&&!b.graze&&d<grazeRadius+b.width*.5f){graze++;b.graze=true;}}}
 public void PreviewPattern(BulletPattern pattern){campaign.Single();challenge=false;practice=true;preview=true;Begin();AdvanceDialogueAll();phases=(BulletPattern[])phases.Clone();phases[1]=pattern;StartPhase(1);state="Boss";}
 void ClearAll(){var atmosphere=GetComponent<StageAtmosphere>();if(atmosphere)atmosphere.ClearDefeats();ClearStageWorld();CancelPlayerSpell();ClearDanmaku();foreach(var b in bullets)b.Hide();foreach(var e in enemies)e.Hide();foreach(var i in items)i.Hide();foreach(var l in beams)l.go.SetActive(false);}
 void End(bool win){hud.SetActive(false);bossBar.SetActive(false);cutin.SetActive(false);dialoguePage.SetActive(false);player.SetActive(false);boss.SetActive(false);HideContinue();if(music)music.PauseTimeline(false);state="Result";outcome=win?"Victory":"Defeat";Time.timeScale=1;deathPendingUntil=-1;ClearAll();clearCategory=usedContinue?"Continue Clear":"1CC Clear";if(win&&campaign.fullRoute&&!practice&&!challenge&&!developerMode){PlayerPrefs.SetInt(usedContinue?"CloudHeaven.ContinueClear":"CloudHeaven.OneCreditClear",1);if(!usedContinue)PlayerPrefs.SetInt("CloudHeaven.CampaignClear",1);}if(!usedContinue&&!practice&&!challenge&&!developerMode&&score>highScore){highScore=score;PlayerPrefs.SetInt("CloudHeaven.Best",score);}PlayerPrefs.Save();resultPage.SetActive(true);resultText.text=(win?(campaign.fullRoute?"六面通关 · 云归九峰":campaign.extraRun?"嘉陵百年梦 · Extra Clear":"调查完成"):"归途未明 · 再出发")+"\n\n"+CharacterName+"\n"+EffectiveDifficulty.ToString()+" / "+(challenge?"短程试炼":practice?"练习":campaign.Current.location)+"\n\n灵力  "+score.ToString("N0")+"\n擦弹  "+graze+"    Point  "+points+"\n符卡取得  "+captures+"    Miss  "+misses+"\nBomb  "+bombsUsed+"    最高  "+highScore.ToString("N0");ChangeMusic("Ending");Debug.Log("STG_RESULT "+outcome+" score="+score);}
 public void Refresh(){hudScore.text="HIGH SCORE\n"+highScore.ToString("D9")+"\n\nSCORE\n"+score.ToString("D9");hudStats.text="PLAYER  "+lives+"\nBOMB     "+bombs+"\nPOWER   "+(power/100f).ToString("F2")+" / 4.00\nPOINT     "+points+"\nGRAZE    "+graze;hudStage.text=EffectiveDifficulty.ToString().ToUpperInvariant()+"\n"+campaign.Current.location+"\n"+(bossActive?"BOSS · "+campaign.BossName:"道中 "+Mathf.FloorToInt(stageTime)+"秒");hudHelp.text="Z 射击  Shift 低速\nX 符卡  Esc 暂停\n"+(challenge?"短程试炼":"Cloud Heaven");bossBar.SetActive(bossActive&&state!="Result");if(bossActive&&phaseIndex>=0){float max=phaseMaxHP;bossHPFill.fillAmount=Mathf.Clamp01(phaseHP/max);bossLabel.text=campaign.BossName+"  /  "+phases[phaseIndex].spellName+"  "+Mathf.CeilToInt(phaseTime)+"s";}}
 void Banner(string text,float seconds){bannerText.text=text;bannerUntil=simulationTime+seconds;}
 void ChangeMusic(string name){bgmName=name;if(music){music.Play(name);return;}Debug.LogError("Missing MusicDirector for "+name);}
 void Sfx(string name,float volume){var c=Resources.Load<AudioClip>("STG/Audio/"+name);if(c)sfx.PlayOneShot(c,volume);}
 void OnDestroy(){if(disposed)return;disposed=true;Time.timeScale=1;PlayerPrefs.Save();}
}

