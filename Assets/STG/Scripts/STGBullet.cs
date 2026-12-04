using UnityEngine;
// 弹幕采用固定物理步更新，并以圆/线段扫掠进行精确几何判定。
// 不为上千颗子弹创建Rigidbody或每帧Instantiate/Destroy。
public class STGBullet {
 public GameObject go; public SpriteRenderer renderer;public bool active,friendly,homing,pierce,grazed,external;
 public Vector2 pos,previous,velocity;public float age,life,radius,damage,accel,turnDelay,turnAngle;System.Collections.Generic.Dictionary<int,float> nextHitByTarget;
 public bool CanHit(int target,float time){
  if(!pierce)return true;
  if(nextHitByTarget==null)nextHitByTarget=new System.Collections.Generic.Dictionary<int,float>();
  if(nextHitByTarget.TryGetValue(target,out float next)&&time<next)return false;
  nextHitByTarget[target]=time+.09f;
  return true;
 }
 public void ResetHits(){nextHitByTarget?.Clear();}
 public void Hide(){active=false;go.SetActive(false);}
}
public class STGEnemy {
 public GameObject go;public SpriteRenderer renderer;public bool active;public int hitId;public Vector2 pos,origin;public float age,hp,nextShot,speed=1,shotInterval=1.5f;public int path,pattern;public void Hide(){active=false;go.SetActive(false);}
}
public class STGItem {
 public GameObject go;public bool active,magnet;public Vector2 pos;public int kind;public float age;public void Hide(){active=false;go.SetActive(false);}
}
