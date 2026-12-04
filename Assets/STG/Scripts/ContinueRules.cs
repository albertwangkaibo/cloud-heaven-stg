using UnityEngine;
[CreateAssetMenu(menuName="Cloud Heaven/续关规则")]
public class ContinueRules:ScriptableObject {
 public int easyCredits=3,normalCredits=3,hardCredits=3,lunaticCredits=3;
 public int restoredLives=3,restoredBombs=3,restoredPower=200;public float invincibility=3,transition=.85f,inputGuard=.4f;public Vector2 respawn=new Vector2(0,-3.7f);
 public int Credits(DanmakuDifficulty difficulty)=>difficulty==DanmakuDifficulty.Easy?easyCredits:difficulty==DanmakuDifficulty.Normal?normalCredits:difficulty==DanmakuDifficulty.Hard?hardCredits:lunaticCredits;
}
