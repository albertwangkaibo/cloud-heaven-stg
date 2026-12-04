using UnityEngine;
public enum PatternKind { Fan, Ring, Aimed, Fixed, Spiral, Wave, Accelerating, Turning, Mirror, Laser, Combo }
[CreateAssetMenu(menuName="Cloud Heaven/弹幕与符卡配置")]
public class BulletPattern : ScriptableObject {
 public DanmakuDesign design;
 public bool nonSpell,multiEmitter;public int bulletIndex=-1;public string spellName="风符「千竹回廊」"; public PatternKind kind;
 [Range(1,72)] public int count=12;
 [Range(.08f,6)] public float interval=.5f;
 public float angle=-90, spread=100,rotationSpeed=19,speed=2.5f,acceleration=0,turnDelay=1.2f,turnAngle=32;
 [Header("弹路与组合减压参数")]
 public float laneSpacing=9,swayAngle=22;
 public int normalLaserCount=3,easyLaserCount=2,normalAimedCount=5,easyAimedCount=3;
 [Tooltip("0关闭组合弹幕附加激光；正数表示每N轮一束")]
 public int comboLaserEvery=5;
 public Vector2 emitterOffset;public Color color=Color.white;public Sprite sprite;
 [Range(.03f,.3f)] public float radius=.095f;
 [Range(8,100)] public float duration=32;
 [Range(40,30000)] public float bossHP=620;
 [Range(.2f,2)] public float easyDensity=.65f,easySpeed=.78f;
 public float laserWarning=1.2f,laserActive=.65f,laserWidth=.17f;
}
