using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;
public class TitleVerify:MonoBehaviour {
 List<string> rows=new List<string>();int fails;CloudHeaven g;TitleScreen title;string root=@"C:\Users\17297\Desktop\西行停云驿";
 void Check(string n,bool ok){rows.Add((ok?"PASS ":"FAIL ")+n);if(!ok)fails++;Debug.Log(rows[rows.Count-1]);}
 IEnumerator Shot(string n){yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(root+"/运行截图/标题重制_"+n+".png");yield return null;}
 IEnumerator Start(){g=FindObjectOfType<CloudHeaven>();title=g.titlePresentation;g.ShowTitle();yield return new WaitForSecondsRealtime(2.2f);Check("Official product name",Application.productName==TitleScreen.OfficialName);Check("Classic 640x480 canvas",title.frame.sizeDelta==new Vector2(640,480));Check("Full background uses new user art",title.background.sprite.texture.name=="MoonlitJinyun");Check("Battle actors hidden",!g.player.activeSelf&&!g.boss.activeSelf);Check("Menu no rectangular backgrounds",title.entries.All(e=>e.root.GetComponentsInChildren<UnityEngine.UI.Image>().Length==0));Check("Nine requested menu entries",title.entries.Length==9);Check("Replay honestly locked",!title.entries[4].available);Check("Logo and menus faded in",title.logo.alpha>.99f&&title.entries.All(e=>e.group.alpha>.99f));
  foreach(var text in title.GetComponentsInChildren<TextMeshProUGUI>(true)){text.ForceMeshUpdate(true,true);if(text.name.StartsWith("Brush_")){Check("TMP glyphs "+text.text,text.font.HasCharacters(text.text));Check("Not missing-character squares "+text.name,text.textInfo.characterInfo.Take(text.textInfo.characterCount).All(c=>c.textElement!=null));}}
  yield return Shot("01主界面");var fx=title.GetComponentInChildren<TitleAtmosphere>();var before=fx.drifts[0].rect.anchoredPosition;yield return new WaitForSecondsRealtime(.5f);Check("Independent drifting mist",fx.drifts[0].rect.anchoredPosition!=before);Check("Atmosphere not excessive",fx.drifts.Length<75);
  title.Select(1,true);Check("Selection changes highlighted entry",title.selected==1&&title.entries[1].label.color.r>.95f);yield return Shot("02选中Extra");title.Activate(4);Check("Replay locked popup",title.replayPage.activeSelf);title.Back();title.Activate(5);Check("Result displays stored records",title.recordPage.activeSelf&&title.recordText.text.Contains("HIGH SCORE"));yield return Shot("03Result");title.Back();title.Activate(6);Check("Music Room existing system preserved",g.music.roomPage.activeSelf);title.Back();title.Activate(7);Check("Option keeps difficulty and volume",g.settingsPage.activeSelf);title.Back();title.Activate(8);Check("Quit confirm safe",title.quitPage.activeSelf);title.Back();
  title.Activate(2);Check("Practice selection opens",g.state=="Select"&&!title.visible&&g.campaign.stages.Length==7);g.Begin();Check("Practice combat works",g.state=="Stage"&&g.player.activeSelf&&!title.gameObject.activeSelf&&g.playfieldView.enabled);g.StartBoss();g.AdvanceDialogueAll();Check("Boss core intact",g.state=="Boss"&&g.phaseHP>=5000&&g.music.current.resource.Contains("UserProvided"));g.ShowTitle();title.Activate(0);Check("Story route opens",g.state=="Select"&&g.campaign.fullRoute);g.ShowTitle();title.Activate(1);Check("Extra route opens",g.campaign.extraRun&&g.state=="Select");g.ShowTitle();title.Activate(3);Check("Spell practice opens",g.IsSpellPractice);g.ShowTitle();
  rows.Add("Failures="+fails);File.WriteAllLines(root+"/标题重制集成验证.txt",rows);Debug.Log("TITLE_VERIFY_COMPLETE failures="+fails);
 }
}
