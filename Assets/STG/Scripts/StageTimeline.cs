using System;
using UnityEngine;
public enum StageRole { Flyby, Sniper, Fixed, SideRush, Heavy, Formation, Summoner, Mother, Laser, Control, Reward, Elite, Courier, CrossPair, WakeKeeper }
public enum StagePath { Down, Across, Diagonal, Sine, SCurve, Bezier, Arc, StopExit, SwitchLane, BankHover }
public enum StageFormation { Line, V, Mirror, SemiCircle, Cross }
[Serializable]public class StageLevel {public int count=3;public float hp=45,moveSpeed=1,shotInterval=2.4f,bulletSpeed=1.5f;public int shotCount=3;}
[Serializable]public class StageEvent {
 public string name,description;public float at;public StageEnemyDefinition enemy;public StageFormation formation;public Vector2 origin=new Vector2(0,4.9f);public float spacing=1.3f;
 public bool midboss,waitForClear,reward;public float waitTimeout=12,earlyAdvance=0;public Color atmosphere=Color.white;
}
[CreateAssetMenu(menuName="Cloud Heaven/道中时间轴")]
public class StageTimeline:ScriptableObject {
 public string theme,signature;public float duration=80;public StageEvent[] events;public int maxEnemies=18,maxBullets=110;public float threatArea=2.8f;public float exitRecovery=1.8f;
}
