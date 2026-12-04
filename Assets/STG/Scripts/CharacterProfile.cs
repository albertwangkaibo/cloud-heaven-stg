using System;
using UnityEngine;
[Serializable] public class CharacterExpression { public string id; public Sprite sprite,portrait; public string note; }
// One editable asset connects each identity to portraits, flight poses and its real hit radius.
[CreateAssetMenu(menuName="Cloud Heaven/Character Profile")]
public class CharacterProfile : ScriptableObject {
 public string characterId,displayName,provenance,qualityStatus;
 public Sprite selectionPortrait;
 public Sprite portrait,cutin,blink;public CharacterExpression[] expressions;
 public Sprite[] idle,moveLeft,moveRight,cast,hit;
 public bool disableHitReaction;
 public RuntimeAnimatorController controller; public GameObject visualPrefab;
 public float visualScale=.8f,hitRadius=.055f;
 public Color spellColor=new Color(.7f,.85f,1,1);
 public static CharacterProfile Find(string id)=>string.IsNullOrEmpty(id)?null:Resources.Load<CharacterProfile>("STG/Characters/"+id);
 public Sprite Expression(string id){if(expressions!=null)foreach(var e in expressions)if(string.Equals(e.id,id,StringComparison.OrdinalIgnoreCase)&&e.sprite)return e.sprite;return portrait;}
 public Sprite Portrait(string id){if(expressions!=null)foreach(var e in expressions)if(string.Equals(e.id,id,StringComparison.OrdinalIgnoreCase)&&e.portrait)return e.portrait;return portrait;}
 public bool HasFullExpression(string id){if(expressions!=null)foreach(var e in expressions)if(string.Equals(e.id,id,StringComparison.OrdinalIgnoreCase)&&e.portrait)return true;return false;}
}
