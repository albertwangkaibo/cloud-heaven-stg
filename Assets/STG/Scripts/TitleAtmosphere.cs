using System;
using UnityEngine;
using UnityEngine.UI;
[Serializable]public class TitleDrift {public RectTransform rect;public Vector2 home,velocity;public float amplitude,phase,rotation,baseAngle;public bool wrap;}
public class TitleAtmosphere:MonoBehaviour {
 public TitleDrift[] drifts;public CanvasGroup glow;public Image moonlight;
 void Update(){float t=Time.unscaledTime;foreach(var d in drifts){Vector2 p=d.home+d.velocity*t;if(d.wrap){p.x=Mathf.Repeat(p.x+360,720)-360;p.y=Mathf.Repeat(p.y+260,520)-260;}p.y+=Mathf.Sin(t*.22f+d.phase)*d.amplitude;d.rect.anchoredPosition=p;d.rect.localRotation=Quaternion.Euler(0,0,d.baseAngle+d.rotation*t);}if(glow)glow.alpha=.35f+.08f*Mathf.Sin(t*.24f);if(moonlight){var c=moonlight.color;c.a=.13f+.025f*Mathf.Sin(t*.31f);moonlight.color=c;}}
}
