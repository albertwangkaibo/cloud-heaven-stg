using System;
using UnityEngine;
[Serializable]public class StageWave {
 public float at;public string enemy="BambooFairy";public int count=4,path;
 public float hp=45,speed=1,interval=1.5f;public Vector2 origin;public float spacing=1.5f;
 [Tooltip("攻击类型：0自机扇射、1旋转环、2摆动弹列、3延迟折返、4高速点射")]
 public int attack;
}
[CreateAssetMenu(menuName="Cloud Heaven/关卡配置")]
public class StageDefinition:ScriptableObject {
 public StageTimeline timeline;
 public string stageId,title,location,bossId,bossTitle,storyPrefix;
 public Sprite background;public string backgroundKey,stageMusic,bossMusic;
 public float stageDuration=80,bossMoveAmplitude=1.35f,bossMoveSpeed=.55f;
 public BulletPattern[] phases;public StageWave[] waves;
 public bool extra;
}
