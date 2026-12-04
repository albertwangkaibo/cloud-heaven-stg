using UnityEngine;
[CreateAssetMenu(menuName="Cloud Heaven/符卡机制设计")]
public class DanmakuDesign:ScriptableObject {
 public SpellTimeline timeline;
 public string theme,image,primaryType="Rice",secondaryType="SmallOrb",dodge,expectedDifficulty,previousDifference,secondaryDescription;
 public DanmakuMechanism mechanism;public Color primaryColor=Color.white,secondaryColor=new Color(.6f,.85f,1);public DanmakuLevel[] levels=new DanmakuLevel[4];
 public float cycle=6,rest=1.4f;public bool primaryEnabled=true,secondaryEnabled=true;
 public DanmakuLevel Level(DanmakuDifficulty d)=>levels[Mathf.Clamp((int)d,0,levels.Length-1)];
}
