using UnityEngine;
using UnityEngine.UI;
[RequireComponent(typeof(Image))]
public class PortraitPresenter : MonoBehaviour {
 public CharacterProfile profile;public string emotion="neutral";public int blinkCount;
 public bool inset;public RuntimeAnimatorController breathingController;
 Image image;Sprite normal;float blinkAt,blinkUntil;
 void Awake(){image=GetComponent<Image>();}
 void OnEnable(){blinkAt=Time.unscaledTime+3.4f;if(profile)Present(profile,emotion,inset);}
 public void Present(CharacterProfile value,string expression="neutral",bool face=false){if(!image)image=GetComponent<Image>();profile=value;emotion=expression;inset=face;normal=face?value.Expression(expression):value.Portrait(expression);image.sprite=normal;blinkAt=Time.unscaledTime+3.4f;blinkUntil=0;var a=GetComponent<Animator>();if(a&&breathingController){a.runtimeAnimatorController=breathingController;a.updateMode=AnimatorUpdateMode.UnscaledTime;}}
 void Update(){if(!image||!profile||!image.enabled)return;
  // Only use a supplied matching closed-eye image; never invent missing eye artwork.
  if(!inset&&profile.blink&&(emotion=="neutral"||emotion=="happy")){
   if(Time.unscaledTime>=blinkAt){blinkCount++;blinkUntil=Time.unscaledTime+.1f;blinkAt=Time.unscaledTime+4.3f;}
   image.sprite=Time.unscaledTime<blinkUntil?profile.blink:normal;
  }
 }
}
