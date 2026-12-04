using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
public class TitleRestorationQA : MonoBehaviour {
 IEnumerator Start(){
  var game=FindObjectOfType<CloudHeaven>();
  game.ShowTitle();
  yield return new WaitForSecondsRealtime(2);
  var title=game.titlePresentation;
  var checks=new List<string>();
  checks.Add((title.background.sprite&&title.background.sprite.name=="MoonlitJinyun"?"PASS":"FAIL")+" supplied title painting");
  checks.Add((!title.frame.Find("MoonRoadTitle")?"PASS":"FAIL")+" embedded logo appears once");
  checks.Add((System.Array.TrueForAll(title.entries,e=>e.home.x<0)?"PASS":"FAIL")+" menu occupies left scenery");
  title.Select(6,false);
  yield return new WaitForSecondsRealtime(.4f);
  checks.Add((title.selected==6?"PASS":"FAIL")+" menu focus moves");
  title.Select(0,false);
  yield return new WaitForSecondsRealtime(.4f);
  yield return new WaitForEndOfFrame();
  var image=ScreenCapture.CaptureScreenshotAsTexture();
  string root=Path.Combine(Directory.GetParent(Application.dataPath).FullName,"Verification/UIRemake");
  File.WriteAllBytes(Path.Combine(root,"RestoredTitle.png"),image.EncodeToPNG());
  Destroy(image);
  title.Activate(0);
  checks.Add((game.state=="Select"?"PASS":"FAIL")+" Start reaches player selection");
  game.ShowTitle();
  int returnStage=game.campaign.selectedStage,returnSpell=game.campaign.selectedSpell;
  game.SpellPractice();
  game.campaign.selectedStage=0;
  game.campaign.selectedSpell=1;
  game.Begin();
  game.AdvanceDialogueAll();
  checks.Add((game.bannerText.text.Contains("永不抵达的早八")?"PASS":"FAIL")+" Campus spell uses its declaration");
  game.Pause();
  game.ShowTitle();
  yield return null;
  checks.Add((string.IsNullOrEmpty(game.bannerText.text)&&!game.bannerText.enabled?"PASS":"FAIL")+" battle banner clears on returning to title");
  yield return new WaitForEndOfFrame();
  image=ScreenCapture.CaptureScreenshotAsTexture();
  File.WriteAllBytes(Path.Combine(root,"TitleAfterSpell.png"),image.EncodeToPNG());
  Destroy(image);
  game.campaign.selectedStage=returnStage;
  game.campaign.selectedSpell=returnSpell;
  File.WriteAllLines(Path.Combine(root,"TitleRestoreChecks.txt"),checks);
  Debug.Log("TITLE_RESTORE_QA_COMPLETE");
  Destroy(gameObject);
 }
}
