using System;
using UnityEngine;
public enum DanmakuHitShape { Circle, Capsule, Segment }
public enum DanmakuRotation { Fixed, Velocity, Spin }
public enum DanmakuMotion { Linear, HoldRelease, Curve, Burst, Recall, Drift }
public enum DanmakuMechanism { Aimed, Stream, Fan, Ring, Spiral, CounterSpiral, GateWall, Petals, SpeedLayers, HoldRelease, DelayedTurn, Burst, TwinEmitters, WarningLaser, LargeOrbs, Rhythm, Bait, LanternStreet, BambooPass, MoonReflection, KilnBloom, WindRibbons, NinePeaks, RiverTide, BambooWeave, LastBell, LoopCorridor, BambooEcho, Switchback, SecondMoon, MirrorParallax, FailedExperiment, Elixir, Upstream, RainPools, NineSeals, Seam, HomeLetter, RiverMemory, LastHand, SlowAlley, FacingBanks }
public enum DanmakuDifficulty { Easy, Normal, Hard, Lunatic }
[Serializable]public class DanmakuType {
 public string id,source;public Sprite sprite;public Vector2 visualSize;public DanmakuHitShape hitboxShape;public float hitboxRadius=.055f,halfLength;public DanmakuRotation rotationMode=DanmakuRotation.Velocity;public string blendMode="Alpha";public Sprite[] animation;public float animationFPS=8;public DanmakuMotion movementBehavior;
}
[CreateAssetMenu(menuName="Cloud Heaven/弹种注册表")]
public class DanmakuRegistry:ScriptableObject {public DanmakuType[] types;public DanmakuType Find(string id){foreach(var t in types)if(t.id==id)return t;return types[0];}}
[Serializable]public class DanmakuLevel {
 public int count=8,aimedCount=2;public float interval=1.15f,speed=1.7f,spread=80,gap=1.5f,warning=1.5f;public float angularSpeed=18,burstDelay=1.6f;public int burstCount=5;
 public DanmakuLevel Copy()=>(DanmakuLevel)MemberwiseClone();
}
