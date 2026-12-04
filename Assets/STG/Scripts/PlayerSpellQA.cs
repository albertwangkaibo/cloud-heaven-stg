using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
public class PlayerSpellQA:MonoBehaviour {
 CloudHeaven g;readonly List<string> checks=new List<string>();string Root=>Path.Combine(Directory.GetParent(Application.dataPath).FullName,"Verification/SpellTimeline");
 void Check(string s,bool ok){checks.Add((ok?"PASS ":"FAIL ")+s);}
 void Begin(int character){g.selectedCharacter=character;g.SpellPractice();g.campaign.selectedStage=0;g.campaign.selectedSpell=1;g.easy=false;g.difficulty=DanmakuDifficulty.Normal;g.Begin();g.AdvanceDialogueAll();g.developerMode=true;g.developerPaused=true;g.developerInvincible=false;g.SetTestInput(Vector2.zero,false,true);for(int i=0;i<240;i++)g.Step(Time.fixedDeltaTime);g.phaseHP=g.phaseMaxHP=30000;}
 IEnumerator Shot(string name){g.Refresh();yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(Path.Combine(Root,name+".png"));yield return null;}
 IEnumerator Start(){Directory.CreateDirectory(Root);g=FindObjectOfType<CloudHeaven>();yield return null;for(int character=0;character<2;character++){
  Begin(character);g.deathPendingUntil=100000;int bombs=g.bombs,hits=g.playerHits;float hp=g.phaseHP;g.Bomb();Check("Bomb "+character+" immediate protection/resource/deathbomb",g.bombs==bombs-1&&g.deathPendingUntil<0&&g.invincibleUntil>g.bombUntil&&g.playerSpell.active&&!g.phaseEligible);int used=g.bombs;g.Bomb();Check("Bomb "+character+" repeat rejected",g.bombs==used);yield return Shot("Bomb_"+character+"_start");
  float age=g.playerSpell.age;g.Pause();for(int i=0;i<30;i++)yield return null;Check("Bomb "+character+" pause freezes lifecycle",Mathf.Approximately(age,g.playerSpell.age));g.Pause();
  int photo=0;while(g.playerSpell.active){g.Step(Time.fixedDeltaTime);float t=g.playerSpell.age;if(photo==0&&t>.85f||photo==1&&t>1.8f||photo==2&&t>g.playerSpell.duration-.2f){yield return Shot("Bomb_"+character+"_"+photo);photo++;}if(t>4)break;}
  Check("Bomb "+character+" actual damage",g.phaseHP<hp&&g.playerSpell.damageApplied>0);Check("Bomb "+character+" no player hit",g.playerHits==hits);Check("Bomb "+character+" ends attack",!g.playerSpell.active);int erased=g.playerSpell.cleared;Check("Bomb "+character+" erases/fades locally",erased>0);for(int i=0;i<150;i++)g.Step(Time.fixedDeltaTime);Check("Bomb "+character+" invulnerability expires",g.InvincibilityRemaining<=0);
  int captured=g.captures;g.DamageBoss(99999);Check("Bomb "+character+" prevents spell capture reward",g.captures==captured);Begin(character);g.Bomb();g.StartPhase(2);Check("Bomb "+character+" phase change cancels",!g.playerSpell.active&&g.danmakuWorld.time==0);g.Bomb();g.ShowTitle();Check("Bomb "+character+" exit cancels",!g.playerSpell.active&&g.danmakuWorld==null);Begin(character);g.Bomb();g.DamageBoss(99999);Check("Bomb "+character+" boss defeat cancels",!g.playerSpell.active);
 }
 Begin(0);g.Bomb();g.Begin();Check("Retry cancels Bomb",!g.playerSpell.active&&g.bombs==g.initialBombs);g.ClearTestInput();g.developerMode=g.developerPaused=false;g.ShowTitle();File.WriteAllLines(Path.Combine(Root,"BombChecks.txt"),checks);Debug.Log("PLAYER_SPELL_QA_COMPLETE");Destroy(gameObject);}
}
