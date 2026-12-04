using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
public class StageLabQA:MonoBehaviour {
 IEnumerator Start(){yield return null;var g=FindObjectOfType<CloudHeaven>();var lab=g.GetComponent<StageLab>();var rows=new List<string>();lab.Jump(4);rows.Add((g.stageWorld.waiting&&g.stageWorld.midbosses==1?"PASS":"FAIL")+" F6 jump reaches bounded midboss event");float time=g.stageWorld.clock;yield return new WaitForSecondsRealtime(.15f);rows.Add((g.stageWorld.clock==time?"PASS":"FAIL")+" segment preview pauses logic");g.Step(Time.fixedDeltaTime);rows.Add((g.stageWorld.totalTime>time?"PASS":"FAIL")+" single step runs owned event model");lab.Jump(4);rows.Add((g.stageWorld.midbosses==1?"PASS":"FAIL")+" retry never duplicates midboss registration");g.StartBoss();g.AdvanceDialogueAll();rows.Add((g.stageWorld==null&&g.bossActive?"PASS":"FAIL")+" Boss jump cancels stage emitters");g.developerMode=g.developerPaused=g.developerInvincible=g.showDanmakuHitboxes=false;g.ClearTestInput();g.ShowTitle();File.WriteAllLines(Path.Combine(Directory.GetParent(Application.dataPath).FullName,"Verification/ContinueStage/StageLabChecks.txt"),rows);Debug.Log("STAGE_LAB_QA_COMPLETE");Destroy(gameObject);}
}
