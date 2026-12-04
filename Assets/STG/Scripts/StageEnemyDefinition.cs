using UnityEngine;
[CreateAssetMenu(menuName="Cloud Heaven/道中敌人行为")]
public class StageEnemyDefinition:ScriptableObject {
 public string characterId="BambooFairy",identity,dodge;public StageRole role;public StagePath path;public string bullet="Rice";public StageLevel[] levels;
 public DanmakuDesign signature;
 public int powerDrops=1,pointDrops=1,bombDrops,lifeDrops,score=160;public float entryWarning=.8f,lifetime=10;
}
