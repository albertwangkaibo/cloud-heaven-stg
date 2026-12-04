using UnityEngine;
// One visual-only pooled ghost; no damage, collision, score or timing changes.
public class BossDefeatEffect : MonoBehaviour {
 public CharacterProfile profile;SpriteRenderer sprite;CharacterVisual visual;float until;const float Lifetime=1.45f;
 public void Show(Vector3 position){if(!sprite)sprite=GetComponent<SpriteRenderer>();if(!visual)visual=GetComponent<CharacterVisual>();gameObject.SetActive(true);transform.position=position;transform.localScale=Vector3.one*.75f;visual.Bind(profile);visual.Defeat();sprite.color=Color.white;until=Time.time+Lifetime;}
 void Update(){float t=Mathf.Clamp01((until-Time.time)/Lifetime);sprite.color=new Color(1,.85f,.95f,t);transform.localScale=Vector3.one*(.75f+(1-t)*.18f);if(t<=0)gameObject.SetActive(false);}
}
