using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

public class CombatBalanceQA : MonoBehaviour {
 public string label = "before";
 CloudHeaven game;
 static string Number(float value) => value.ToString("F3", CultureInfo.InvariantCulture);

 void Begin(int stage, int character) {
  game.selectedCharacter = character;
  game.StagePractice();
  game.campaign.selectedStage = stage;
  game.difficulty = DanmakuDifficulty.Normal;
  game.easy = false;
  game.Begin();
  game.AdvanceDialogueAll();
  game.developerMode = game.developerPaused = true;
  game.developerInvincible = false;
  game.invincibleUntil = 0;
  game.playerHits = 0;
 }



 static List<Vector2> LoadCommands(string path) {
  var lines = File.ReadAllLines(path);
  var commands = new List<Vector2>();
  for (int i = 1; i < lines.Length; i++) {
   var values = lines[i].Split(',');
   commands.Add(new Vector2(float.Parse(values[3],CultureInfo.InvariantCulture),float.Parse(values[4],CultureInfo.InvariantCulture)));
  }
  return commands;
 }

 IEnumerator Replay(string root) {
  var checks = new List<string> { "stage,phase,completed,playerHits,misses,bombsUsed,poolExhaustions,enemyPeak" };
  float dt = Time.fixedDeltaTime;
  for (int stage = 0; stage < game.campaign.stages.Length; stage++) {
   var definition = game.campaign.stages[stage];
   for (int phase = -1; phase < definition.phases.Length; phase++) {
    string name = definition.stageId+(phase < 0 ? "-stage" : "-"+phase+"-0");
    string path = Path.Combine(root,"routes",name+".csv");
    if (!File.Exists(path)) {
     checks.Add(definition.stageId+","+phase+",NO_ROUTE,,,,,");
     continue;
    }

    Begin(stage, 1);
    game.lives = 99;
    game.poolExhaustions = 0;
    if (phase >= 0) {
     game.danmakuSeed = 2711;
     game.StartBoss();
     game.AdvanceDialogueAll();
     game.StartPhase(phase);
    }
    var commands = LoadCommands(path);
    var stageWorld = game.stageWorld;
    var bossWorld = game.danmakuWorld;
    int attackTicks = 0, gameTicks = 0;
    bool active = true;
    while (active && game.playerHits == 0 && gameTicks++ < 180 / dt) {
     bool attackStarted = bossWorld == null || game.phaseElapsed > 0;
     var movement = attackStarted ? commands[Mathf.Min(attackTicks/24,commands.Count-1)] : Vector2.zero;
     game.SetTestInput(movement,false,true);
     game.Step(dt);
     if (attackStarted) attackTicks++;
     active = phase < 0 ? game.state == "Stage" : game.state == "Boss" && game.phaseIndex == phase;
     if (gameTicks % 1200 == 0) yield return null;
    }
    checks.Add(string.Join(",", definition.stageId, phase, !active, game.playerHits, game.misses,
     game.bombsUsed, game.poolExhaustions, stageWorld != null ? stageWorld.peakShots : bossWorld.peak));
    File.WriteAllLines(Path.Combine(root,"after-replay.csv"),checks);
    yield return null;
   }
  }
  game.ClearTestInput();
  game.developerMode = game.developerPaused = false;
  game.ShowTitle();
  Debug.Log("COMBAT_REPLAY_COMPLETE " + (checks.Count-1));
 }

 IEnumerator CheckEffects(string root) {
  var rows = new List<string> { "effect,visibleSeconds,recycled" };
  game.ShowTitle();
  var atmosphere = game.GetComponent<StageAtmosphere>();
  foreach (var role in new[] {StageRole.Flyby, StageRole.Heavy, StageRole.Elite}) {
   atmosphere.Defeat(Vector2.zero, role, false);
   var effect = GameObject.Find("FairyDefeatMote");
   float start = Time.realtimeSinceStartup;
   while (effect && effect.activeSelf && Time.realtimeSinceStartup-start < 2) yield return null;
   rows.Add(string.Join(",",role,Number(Time.realtimeSinceStartup-start),effect && !effect.activeSelf));
  }
  var ghost = FindObjectOfType<BossDefeatEffect>(true);
  ghost.Show(Vector2.zero);
  float bossStart = Time.realtimeSinceStartup;
  while (ghost.gameObject.activeSelf && Time.realtimeSinceStartup-bossStart < 3) yield return null;
  rows.Add(string.Join(",","Boss",Number(Time.realtimeSinceStartup-bossStart),!ghost.gameObject.activeSelf));
  for (int i = 0; i < 75; i++) atmosphere.Defeat(Vector2.zero, StageRole.Elite, false);
  int active = GameObjectsNamed("FairyDefeatMote",true);
  game.ShowTitle();
  rows.Add("pool_capacity,"+active+","+(active==32 && GameObjectsNamed("FairyDefeatMote",true)==0));
  File.WriteAllLines(Path.Combine(root,"after-effects.csv"),rows);
  Debug.Log("COMBAT_EFFECTS_COMPLETE");
 }
 int GameObjectsNamed(string name, bool activeOnly) {
  int count = 0;
  foreach (var sprite in game.GetComponentsInChildren<SpriteRenderer>(true))
   if (sprite.name == name && (!activeOnly || sprite.gameObject.activeInHierarchy)) count++;
  return count;
 }
 IEnumerator Search(string root) {
  var rows = new List<string> { "stage,phase,difficulty,start,seed,status,time,peak,minClearance,dangerTime,maxSpeed" };
  string output = Path.Combine(root, "after-search.csv");
  foreach (var stage in game.campaign.stages) {
   var result = StageSearch.Run(stage.timeline, game.danmakuRegistry, DanmakuDifficulty.Normal, new Vector2(0,-3.7f));
   rows.Add(string.Join(",", stage.stageId, "stage", "Normal", 0, "fixed", result.success ? "PATH_FOUND" : "SEARCH_FAILED",
    Number(result.survived), result.peak, Number(result.minClearance), Number(result.dangerTime), Number(result.maxSpeed)));
   WritePath(root, stage.stageId+"-stage", result.path, result.commands, result.success);
   File.WriteAllLines(output, rows);
   yield return null;
   for (int phase = 0; phase < stage.phases.Length; phase++) {
    var pattern = stage.phases[phase];
    foreach (int x in new[] {0, -2, 2}) {
     int seed = x == 2 ? 7907 : 2711;
     var boss = DanmakuSearch.Run(pattern.design, pattern.design.Level(DanmakuDifficulty.Normal), game.danmakuRegistry,
      pattern.duration, seed, new Vector2(x,-3.7f), 1.9f, .07f, stage.bossMoveAmplitude, stage.bossMoveSpeed);
     rows.Add(string.Join(",", stage.stageId, phase, "Normal", x, seed, boss.success ? "PATH_FOUND" : "SEARCH_FAILED",
      Number(boss.survived), boss.peak, Number(boss.minClearance), Number(boss.dangerTime), Number(boss.maxSpeed)));
     WritePath(root, stage.stageId+"-"+phase+"-"+x, boss.path, boss.commands, boss.success);
    }
    File.WriteAllLines(output, rows);
    yield return null;
   }
  }
  Debug.Log("COMBAT_SEARCH_COMPLETE " + (rows.Count-1));
 }
 static void WritePath(string root, string name, List<Vector2> path, List<Vector2> commands, bool success) {
  if (!success) return;
  string routes = Path.Combine(root, "routes");
  Directory.CreateDirectory(routes);
  var data = new List<string> { "t,x,y,dx,dy" };
  for (int i = 0; i < path.Count; i++) {
   var move = i < commands.Count ? commands[i] : Vector2.zero;
   data.Add(string.Join(",", Number(i*.2f), Number(path[i].x), Number(path[i].y), Number(move.x), Number(move.y)));
  }
  File.WriteAllLines(Path.Combine(routes, name+".csv"), data);
 }

 IEnumerator CheckDensity(string projectRoot) {
  string root = Path.Combine(projectRoot,"Verification/BossDensity");
  var previous = new Dictionary<string,Vector2>();
  foreach (var row in File.ReadAllLines(Path.Combine(root,"changes.csv"))) {
   var values = row.Split(',');
   if (float.TryParse(values[2],NumberStyles.Float,CultureInfo.InvariantCulture,out float count))
    previous.Add(values[0],new Vector2(count,float.Parse(values[4],CultureInfo.InvariantCulture)));
  }
  var results = new List<string> { "stage,phase,meanBefore,meanAfter,peakBefore,peakAfter" };
  foreach (var stage in game.campaign.stages) {
   for (int i=0;i<stage.phases.Length;i++) {
    var pattern = stage.phases[i];
    var current = Density(pattern);
    var modified = new Dictionary<DanmakuLevel,Vector2>();
    foreach (var emitter in pattern.design.timeline.emitters) {
     if (!previous.TryGetValue(emitter.pattern.name,out var old)) continue;
     var level = emitter.pattern.Level(DanmakuDifficulty.Normal);
     modified[level] = new Vector2(level.count,level.interval);
     level.count = (int)old.x;
     level.interval = old.y;
    }
    Vector2 baseline;
    try { baseline = Density(pattern); }
    finally {
     foreach (var pair in modified) {
      pair.Key.count = (int)pair.Value.x;
      pair.Key.interval = pair.Value.y;
     }
    }
    results.Add(string.Join(",",stage.stageId,i,Number(baseline.x),Number(current.x),baseline.y,current.y));
   }
   yield return null;
  }
  File.WriteAllLines(Path.Combine(root,"runtime-density.csv"),results);
  Begin(0,0);
  game.StartBoss();
  game.AdvanceDialogueAll();
  game.StartPhase(1);
  game.SetTestInput(Vector2.zero,false,true);
  game.developerInvincible = true;
  for (int step=0;step<120*13;step++) game.Step(Time.fixedDeltaTime);
  game.Refresh();
  yield return new WaitForEndOfFrame();
  var image = ScreenCapture.CaptureScreenshotAsTexture();
  File.WriteAllBytes(Path.Combine(root,"campus-spell-playmode.png"),image.EncodeToPNG());
  Destroy(image);
  game.ClearTestInput();
  game.developerMode = game.developerPaused = game.developerInvincible = false;
  game.ShowTitle();
  Debug.Log("BOSS_DENSITY_QA_COMPLETE "+(results.Count-1));
 }

 IEnumerator CheckAllDensities(string projectRoot) {
  string root=Path.Combine(projectRoot,"Verification/BossDensityAll");
  var oldLevels=new Dictionary<(string,int),Vector3>();
  foreach(var line in File.ReadLines(Path.Combine(root,"baseline-levels.csv"))) {
   var values=line.Split(',');
   if(!int.TryParse(values[1],out int level))continue;
   oldLevels[(values[0],level)]=new Vector3(ReadNumber(values[2]),ReadNumber(values[3]),ReadNumber(values[4]));
  }
  var oldWindows=new Dictionary<(string,int),float>();
  foreach(var line in File.ReadLines(Path.Combine(root,"baseline-windows.csv"))) {
   var values=line.Split(',');
   if(int.TryParse(values[1],out int cue))oldWindows[(values[0],cue)]=ReadNumber(values[2]);
  }
  var rows=new List<string>{"stage,phase,difficulty,meanBefore,meanAfter,peakBefore,peakAfter"};
  foreach(var stage in game.campaign.stages) {
   for(int phase=0;phase<stage.phases.Length;phase++) {
    var pattern=stage.phases[phase];
    var timeline=pattern.design.timeline;
    for(int d=0;d<4;d++) {
     var difficulty=(DanmakuDifficulty)d;
     var current=Density(pattern,difficulty);
     var windows=new float[timeline.emitters.Length];
     var stats=new Vector3[timeline.emitters.Length];
     for(int i=0;i<timeline.emitters.Length;i++) {
      var cue=timeline.emitters[i];
      var level=cue.pattern.Level(difficulty);
      stats[i]=new Vector3(level.count,level.interval,level.burstCount);
      windows[i]=cue.onTime;
      var before=oldLevels[(cue.pattern.name,d)];
      level.count=(int)before.x;
      level.interval=before.y;
      level.burstCount=(int)before.z;
      cue.onTime=oldWindows[(timeline.name,i)];
     }
     Vector2 baseline;
     try { baseline=Density(pattern,difficulty); }
     finally {
      for(int i=0;i<timeline.emitters.Length;i++) {
       var cue=timeline.emitters[i];
       var level=cue.pattern.Level(difficulty);
       level.count=(int)stats[i].x;
       level.interval=stats[i].y;
       level.burstCount=(int)stats[i].z;
       cue.onTime=windows[i];
      }
     }
     rows.Add(string.Join(",",stage.stageId,phase,difficulty,Number(baseline.x),Number(current.x),baseline.y,current.y));
    }
   }
   yield return null;
  }
  File.WriteAllLines(Path.Combine(root,"runtime-density.csv"),rows);
  game.SpellPractice();
  yield return new WaitForSecondsRealtime(.35f);
  var page=GameObject.Find("SpellPracticeRegister");
  var checks=new List<string> {
   "Register visible="+(page!=null),
   "Portrait hidden="+!game.playerPortrait.enabled,
   "Legacy controls hidden="+(!game.campaign.stageDropdown.isActiveAndEnabled&&!game.campaign.spellDropdown.isActiveAndEnabled)
  };
  if(page) {
   var stage=game.campaign.stages[game.campaign.stages.Length-1];
   page.transform.Find(stage.location).GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
   yield return null;
   page.transform.Find("Phase 5").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
   yield return null;
   checks.Add("Stage button selected Extra="+(game.campaign.selectedStage==game.campaign.stages.Length-1));
   checks.Add("Spell button selected fifth phase="+(game.campaign.selectedSpell==4));
   yield return new WaitForEndOfFrame();
   var image=ScreenCapture.CaptureScreenshotAsTexture();
   File.WriteAllBytes(Path.Combine(root,"spell-practice-playmode.png"),image.EncodeToPNG());
   Destroy(image);
   game.Begin();
   game.AdvanceDialogueAll();
   checks.Add("Practice launched selected phase="+(game.state=="Boss"&&game.phaseIndex==4&&game.campaign.Current==stage));
  }
  game.ShowTitle();
  File.WriteAllLines(Path.Combine(root,"practice-checks.txt"),checks);

  var searches=new List<string>{"stage,phase,difficulty,start,seed,result,time,minClearance,maxSpeed"};
  foreach(var stage in game.campaign.stages) {
   int phase=stage.phases.Length-1;
   var pattern=stage.phases[phase];
   var difficulty=DanmakuDifficulty.Normal;
   var result=DanmakuSearch.Run(pattern.design,pattern.design.Level(difficulty),game.danmakuRegistry,pattern.duration,
    2711,new Vector2(0,-3.7f),1.9f,.07f,stage.bossMoveAmplitude,stage.bossMoveSpeed);
   searches.Add(string.Join(",",stage.stageId,phase,difficulty,0,2711,result.success?"PATH_FOUND":"SEARCH_FAILED",
    Number(result.survived),Number(result.minClearance),Number(result.maxSpeed)));
   File.WriteAllLines(Path.Combine(root,"sample-paths.csv"),searches);
   yield return null;
  }
  var campus=game.campaign.stages[0];
  var wall=campus.phases[2];
  foreach(var difficulty in new[]{DanmakuDifficulty.Easy,DanmakuDifficulty.Hard,DanmakuDifficulty.Lunatic})
  foreach(int startX in new[]{0,2}) {
   int seed=startX==0?2711:7907;
   var result=DanmakuSearch.Run(wall.design,wall.design.Level(difficulty),game.danmakuRegistry,wall.duration,
    seed,new Vector2(startX,-3.7f),1.9f,.07f,campus.bossMoveAmplitude,campus.bossMoveSpeed);
   searches.Add(string.Join(",",campus.stageId,2,difficulty,startX,seed,result.success?"PATH_FOUND":"SEARCH_FAILED",
    Number(result.survived),Number(result.minClearance),Number(result.maxSpeed)));
   File.WriteAllLines(Path.Combine(root,"sample-paths.csv"),searches);
   yield return null;
  }
  Debug.Log("ALL_BOSS_DENSITY_COMPLETE "+(rows.Count-1));
 }
 static float ReadNumber(string value)=>float.Parse(value,CultureInfo.InvariantCulture);
 Vector2 Density(BulletPattern pattern,DanmakuDifficulty difficulty=DanmakuDifficulty.Normal) {
  var world = new DanmakuWorld();
  world.Reset(pattern.design,pattern.design.Level(difficulty),game.danmakuRegistry,2711);
  int ticks=0, total=0;
  while (world.time < pattern.duration) {
   world.Step(1f/120f,new Vector2(0,-3.7f));
   total+=world.shots.Count;
   ticks++;
  }
  return new Vector2((float)total/ticks,world.peak);
 }

 IEnumerator CheckDifficultyShift(string projectRoot) {
  string root=Path.Combine(projectRoot,"Verification/DifficultyShift");
  var bosses=new List<string>{"stage,phase,difficulty,meanEnemyShots,peak"};
  var stages=new List<string>{"stage,difficulty,meanEnemyShots,peak,actors,handoffSeconds"};
  foreach(var stage in game.campaign.stages) {
   foreach(DanmakuDifficulty rank in System.Enum.GetValues(typeof(DanmakuDifficulty))) {
    var world=new StageWorld(stage.timeline,game.danmakuRegistry,rank);
    int total=0,ticks=0;
    while(!world.complete&&world.totalTime<180) {
     world.Step(1f/120f,new Vector2(0,-3.7f));
     total+=world.shots.Count;
     ticks++;
    }
    stages.Add(string.Join(",",stage.stageId,rank,Number((float)total/ticks),world.peakShots,world.spawned,Number(world.totalTime)));
    for(int phase=0;phase<stage.phases.Length;phase++) {
     var sample=Density(stage.phases[phase],rank);
     bosses.Add(string.Join(",",stage.stageId,phase,rank,Number(sample.x),sample.y));
    }
   }
   yield return null;
  }
  File.WriteAllLines(Path.Combine(root,"boss-density.csv"),bosses);
  File.WriteAllLines(Path.Combine(root,"stage-density.csv"),stages);

  var restore=game.difficulty;
  bool restoreEasy=game.easy;
  Begin(0,0);
  game.difficulty=DanmakuDifficulty.Hard;
  game.easy=false;
  game.StartBoss();
  game.AdvanceDialogueAll();
  game.StartPhase(1);
  game.SetTestInput(Vector2.zero,false,true);
  game.developerInvincible=true;
  for(int i=0;i<120*13;i++)game.Step(Time.fixedDeltaTime);
  game.Refresh();
  yield return new WaitForEndOfFrame();
  var image=ScreenCapture.CaptureScreenshotAsTexture();
  File.WriteAllBytes(Path.Combine(root,"campus-hard-playmode.png"),image.EncodeToPNG());
  Destroy(image);
  game.difficulty=restore;
  game.easy=restoreEasy;
  game.ClearTestInput();
  game.developerMode=game.developerPaused=game.developerInvincible=false;
  game.ShowTitle();

  var routes=new List<string>{"stage,phase,difficulty,start,seed,result,survived,minClearance,maxSpeed"};
  foreach(var stage in game.campaign.stages) {
   var normal=StageSearch.Run(stage.timeline,game.danmakuRegistry,DanmakuDifficulty.Normal,new Vector2(0,-3.7f));
   routes.Add(string.Join(",",stage.stageId,"stage","Normal",0,"fixed",normal.success?"PATH_FOUND":"SEARCH_FAILED",
    Number(normal.survived),Number(normal.minClearance),Number(normal.maxSpeed)));
   File.WriteAllLines(Path.Combine(root,"sample-paths.csv"),routes);
   yield return null;
  }
  foreach(int stageIndex in new[]{0,6}) {
   var stage=game.campaign.stages[stageIndex];
   int phase=stage.phases.Length-1;
   var pattern=stage.phases[phase];
   foreach(var rank in new[]{DanmakuDifficulty.Easy,DanmakuDifficulty.Normal,DanmakuDifficulty.Hard,DanmakuDifficulty.Lunatic}) {
    var boss=DanmakuSearch.Run(pattern.design,pattern.design.Level(rank),game.danmakuRegistry,pattern.duration,2711,
     new Vector2(0,-3.7f),1.9f,.07f,stage.bossMoveAmplitude,stage.bossMoveSpeed);
    routes.Add(string.Join(",",stage.stageId,phase,rank,0,2711,boss.success?"PATH_FOUND":"SEARCH_FAILED",
     Number(boss.survived),Number(boss.minClearance),Number(boss.maxSpeed)));
    File.WriteAllLines(Path.Combine(root,"sample-paths.csv"),routes);
    yield return null;
   }
  }
  Debug.Log("DIFFICULTY_SHIFT_COMPLETE "+(routes.Count-1));
 }
 IEnumerator Start() {
  yield return null;
  game = FindObjectOfType<CloudHeaven>();
  string root = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Verification/CombatBalance");
  Directory.CreateDirectory(root);
  if (label == "difficulty") {
   yield return CheckDifficultyShift(Directory.GetParent(Application.dataPath).FullName);
   Destroy(gameObject);
   yield break;
  }
  if (label == "all-density") {
   yield return CheckAllDensities(Directory.GetParent(Application.dataPath).FullName);
   Destroy(gameObject);
   yield break;
  }
  if (label == "density") {
   yield return CheckDensity(Directory.GetParent(Application.dataPath).FullName);
   Destroy(gameObject);
   yield break;
  }
  if (label == "search" || label == "replay" || label == "effects") {
   if (label == "search") yield return Search(root);
   if (label == "replay") yield return Replay(root);
   if (label == "effects") yield return CheckEffects(root);
   Destroy(gameObject);
   yield break;
  }
  float dt = Time.fixedDeltaTime;
  var dps = new List<string> { "character,power,focused,dps" };
  for (int character = 0; character < 2; character++)
  foreach (int power in new[] { 0, 200, 400 })
  foreach (bool focused in new[] { false, true }) {
   Begin(0, character);
   game.developerInvincible = true;
   game.StartBoss();
   game.AdvanceDialogueAll();
   game.phaseHP = 100000;
   game.power = power;
   game.SetTestInput(Vector2.zero, true, focused);
   for (int step = 0; step < 12 / dt; step++) {
    game.playerPos = new Vector2(game.bossPos.x, -2.2f);
    game.Step(dt);
   }
   dps.Add(character + "," + power + "," + focused + "," + Number((100000-game.phaseHP) / 10));
   yield return null;
  }
  File.WriteAllLines(Path.Combine(root, label + "-dps.csv"), dps);

  var actorRows = new List<string> { "stage,character,power,startX,wave,actor,role,hp,age,killed,volleys,shots,shotsPerLifetimeSecond" };
  var rows = new List<string> { "stage,character,power,startX,time,meanShots,meanLowerShots,peakShots,maxEmpty,hits,kills,shotsPerSecond,meanKilledAge,meanKilledVolleys,finish" };
  for (int stage = 0; stage < game.campaign.stages.Length; stage++)
  foreach (int power in new[] { 0, 400 })
  foreach (int x in new[] { -2, 0, 2 }) {
   Begin(stage, stage % 2);
   game.lives = 99;
   var world = game.stageWorld;
   var knownActors = new Dictionary<int, StageActor>();
   var killed = new HashSet<int>();
   int ticks = 0, total = 0, lower = 0, shotsBorn = 0;
   float empty = 0, maxEmpty = 0, killedAge = 0, killedVolleys = 0;
   var seenShots = new HashSet<DanmakuShot>();
   var birthsByActor = new Dictionary<int,int>();
   game.SetTestInput(Vector2.zero, true, true);
   while (game.state == "Stage" && ticks++ < 180 / dt) {
    game.playerPos = new Vector2(x, -3.7f);
    game.power = power;
    game.Step(dt);
    bool active = world.waiting;
    foreach (var actor in world.actors) {
     active |= actor.alive;
     knownActors[actor.id] = actor;
     foreach (var shot in actor.attack.shots) {
      if (!seenShots.Add(shot)) continue;
      shotsBorn++;
      birthsByActor.TryGetValue(actor.id, out int births);
      birthsByActor[actor.id] = births+1;
     }
    }
    foreach (var actor in knownActors.Values) {
     if (actor.rewarded && killed.Add(actor.id)) {
      killedAge += actor.age;
      killedVolleys += actor.completedVolleys;
     }
    }
    total += world.shots.Count;
    foreach (var shot in world.shots) {
     if (shot.pos.y < 0) lower++;
    }
    empty = !active && world.shots.Count == 0 && world.beams.Count == 0 ? empty + dt : 0;
    maxEmpty = Mathf.Max(maxEmpty, empty);
   }
   foreach (var actor in knownActors.Values) {
    birthsByActor.TryGetValue(actor.id, out int births);
    actorRows.Add(string.Join(",", game.campaign.Current.stageId, stage%2, power, x, actor.eventId+1, actor.id,
     actor.definition.role, Number(actor.level.hp), Number(actor.age), actor.rewarded, actor.completedVolleys, births,
     Number(births/Mathf.Max(dt,actor.age))));
   }
   rows.Add(string.Join(",", game.campaign.Current.stageId, stage % 2, power, x, Number(world.totalTime),
    Number((float)total / ticks), Number((float)lower / ticks), world.peakShots, Number(maxEmpty), game.playerHits, killed.Count,
    Number(shotsBorn / world.totalTime), Number(killedAge / Mathf.Max(1,killed.Count)), Number(killedVolleys / Mathf.Max(1,killed.Count)), game.state));
   yield return null;
  }
  File.WriteAllLines(Path.Combine(root, label + "-stages.csv"), rows);
  File.WriteAllLines(Path.Combine(root, label + "-actors.csv"), actorRows);

  var spells = new List<string> { "stage,phase,power,startX,time,hit,defeated,peak,enemyPeak,enemyMean" };
  for (int stage = 0; stage < game.campaign.stages.Length; stage++)
  for (int phase = 0; phase < game.campaign.stages[stage].phases.Length; phase++)
  foreach (int power in new[] { 0, 400 })
  foreach (int x in new[] { -2, 0, 2 }) {
   Begin(stage, stage % 2);
   game.StartBoss();
   game.AdvanceDialogueAll();
   game.StartPhase(phase);
   game.power = power;
   game.SetTestInput(Vector2.zero, true, true);
   int ticks = 0, peak = 0, enemyPeak = 0, enemyTotal = 0;
   bool defeated = false;
   int limit = Mathf.CeilToInt((game.phaseTime + 3) / dt);
   while (game.state == "Boss" && game.phaseIndex == phase && game.playerHits == 0 && ticks++ < limit) {
    game.playerPos = new Vector2(x, -3.7f);
    float timeBeforeStep = game.phaseTime;
    game.Step(dt);
    if (game.phaseIndex != phase || game.state != "Boss") defeated = timeBeforeStep > dt;
    peak = Mathf.Max(peak, game.activeBullets);
    int count = game.danmakuWorld?.shots.Count ?? 0;
    enemyPeak = Mathf.Max(enemyPeak, count);
    enemyTotal += count;
   }
   spells.Add(string.Join(",", game.campaign.Current.stageId, phase, power, x, Number(ticks * dt), game.playerHits,
    defeated, peak, enemyPeak, Number((float)enemyTotal / Mathf.Max(1,ticks))));
   yield return null;
  }
  File.WriteAllLines(Path.Combine(root, label + "-boss.csv"), spells);
  game.ClearTestInput();
  game.developerMode = game.developerPaused = false;
  game.ShowTitle();
  Debug.Log("COMBAT_BALANCE_COMPLETE " + label);
  Destroy(gameObject);
 }
}
