using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
public class PortraitSelectionQA : MonoBehaviour {
 readonly List<string> checks=new List<string>();
 string Root=>Path.Combine(Directory.GetParent(Application.dataPath).FullName,"Verification/UIRemake");
 void Check(string name,bool passed){checks.Add((passed?"PASS ":"FAIL ")+name);}
 IEnumerator Start(){
  var game=FindObjectOfType<CloudHeaven>();
  game.ShowTitle();
  game.Story();
  for(int id=0;id<2;id++){
   game.Select(id);
   string expected=id==0?"ReimuStanding":"MarisaStanding";
   yield return new WaitForSecondsRealtime(.4f);
   Check(expected+" used by actual select",game.playerPortrait.sprite&&game.playerPortrait.sprite.name==expected);
   yield return new WaitForSecondsRealtime(4);
   Check(expected+" remains after blink interval",game.playerPortrait.sprite&&game.playerPortrait.sprite.name==expected);
   yield return new WaitForEndOfFrame();
   var image=ScreenCapture.CaptureScreenshotAsTexture();
   File.WriteAllBytes(Path.Combine(Root,expected+"_select.png"),image.EncodeToPNG());
   Destroy(image);
  }
  game.ShowTitle();
  File.WriteAllLines(Path.Combine(Root,"PortraitChecks.txt"),checks);
  Debug.Log("PORTRAIT_SELECTION_QA_COMPLETE");
  Destroy(gameObject);
 }
}
