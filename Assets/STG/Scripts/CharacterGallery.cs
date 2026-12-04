using UnityEngine;
using UnityEngine.UI;
public class CharacterGallery : MonoBehaviour {
 public GameObject page;public Image portrait,expression,flight;public Text label;public Animator previewAnimator;public RuntimeAnimatorController[] uiControllers;
 public string[] characterIds={"Reimu","Marisa","Dengli","Qingyun","Dailing","Danxia","Yunling","Jinhua","Yuchuan"};
 public string[] emotions={"neutral","happy","angry","surprised","smug","defeated"};public string[] actions={"Idle","MoveLeft","MoveRight","Cast","Hit","Defeated"};
 public int index,emotionIndex,actionIndex;
 public void Open(){page.SetActive(true);Refresh();}public void Close(){page.SetActive(false);}
 public void Next(){index=(index+1)%characterIds.Length;Refresh();}public void Previous(){index=(index+characterIds.Length-1)%characterIds.Length;Refresh();}
 public void Emotion(){emotionIndex=(emotionIndex+1)%emotions.Length;Refresh();}public void Action(){actionIndex=(actionIndex+1)%actions.Length;Refresh();}
 public void Refresh(){var p=CharacterProfile.Find(characterIds[index]);if(!p)return;var presenter=portrait.GetComponent<PortraitPresenter>();presenter.Present(p,emotions[emotionIndex]);expression.sprite=p.Expression(emotions[emotionIndex]);expression.enabled=!p.HasFullExpression(emotions[emotionIndex]);flight.color=Color.white;flight.sprite=p.idle[0];previewAnimator.runtimeAnimatorController=uiControllers[index];previewAnimator.updateMode=AnimatorUpdateMode.UnscaledTime;previewAnimator.Play(actions[actionIndex],0,0);label.text=p.displayName+"  "+(index+1)+" / 9\n"+p.qualityStatus+"\n\n表情："+emotions[emotionIndex]+"\n动作："+actions[actionIndex]+"\n\n"+p.provenance+"\n\n六面主线与独立Extra；素材仍按候选/待重绘项记录。";}
}
