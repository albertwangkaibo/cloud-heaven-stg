using System.Collections;
using System.IO;
using UnityEngine;
// Screenshots sampled from ordinary rendered frames, not an offline effect recreation.
public class PlayerSpellRealtime:MonoBehaviour {
 IEnumerator Start(){var g=FindObjectOfType<CloudHeaven>();yield return null;string root=Path.Combine(Directory.GetParent(Application.dataPath).FullName,"Verification/SpellTimeline/Realtime");Directory.CreateDirectory(root);
  for(int who=0;who<2;who++){g.selectedCharacter=who;g.SpellPractice();g.campaign.selectedStage=0;g.campaign.selectedSpell=1;g.easy=false;g.difficulty=DanmakuDifficulty.Normal;g.Begin();g.AdvanceDialogueAll();g.developerMode=g.developerPaused=g.developerInvincible=false;g.SetTestInput(Vector2.zero,false,true);yield return new WaitForSecondsRealtime(2.2f);g.phaseHP=g.phaseMaxHP=30000;g.Bomb();
   for(int i=0;i<28;i++){yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(Path.Combine(root,"Bomb_"+who+"_"+i.ToString("D2")+".png"));yield return new WaitForSecondsRealtime(.14f);}g.ShowTitle();yield return null;
  }g.ClearTestInput();g.ShowTitle();Debug.Log("PLAYER_SPELL_REALTIME_COMPLETE");Destroy(gameObject);
 }
}
