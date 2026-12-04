using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
[InitializeOnLoad]public static class PresentationWorkbench {
 static string Root=>Directory.GetParent(Application.dataPath).FullName;
 static string Command=>Path.Combine(Root,"Verification/Presentation.command");
 static PresentationWorkbench(){EditorApplication.update+=Tick;}
 static void Tick(){if(EditorApplication.isCompiling||EditorApplication.isUpdating||!File.Exists(Command))return;var cmd=File.ReadAllText(Command).Trim();File.Delete(Command);
  try{if(cmd=="stop"){EditorApplication.isPlaying=false;return;}if(cmd=="play"){EditorApplication.isPlaying=true;return;}
   if(cmd=="dump"){var g=UnityEngine.Object.FindObjectOfType<CloudHeaven>();var lines=g.canvas.GetComponentsInChildren<RectTransform>(true).Select(r=>r.name+" | "+r.parent?.name+" | anchors="+r.anchorMin+"/"+r.anchorMax+" pos="+r.anchoredPosition+" size="+r.sizeDelta+" | "+(r.GetComponent<UnityEngine.UI.Text>()?.text.Replace("\n"," / ")??""));File.WriteAllLines(Path.Combine(Root,"Verification/UIBeforeStructure.txt"),lines);}
   if(cmd=="resolution")SetResolution();
   if(cmd=="before"||cmd=="after"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}var qa=new GameObject("PresentationQA").AddComponent<PresentationQA>();qa.prefix=cmd;}
   if(cmd=="install")Install();
   if(cmd=="titleclean")CleanTitle();
   if(cmd=="danmakubuild")DanmakuBuild.Apply();
   if(cmd=="timelinebuild")SpellTimelineBuild.Apply();
   if(cmd=="stagebuild")StageUpgradeBuild.Apply();
   if(cmd=="remakefinish"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}new GameObject("RemakeFinishQA").AddComponent<RemakeVisualQA>().finishOnly=true;}
   if(cmd=="remakevisual"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}if(!UnityEngine.Object.FindObjectOfType<RemakeVisualQA>())new GameObject("RemakeVisualQA").AddComponent<RemakeVisualQA>();}
   if(cmd=="titlerestoreqa"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}if(!UnityEngine.Object.FindObjectOfType<TitleRestorationQA>())new GameObject("TitleRestorationQA").AddComponent<TitleRestorationQA>();}
   if(cmd=="portraitqa"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}if(!UnityEngine.Object.FindObjectOfType<PortraitSelectionQA>())new GameObject("PortraitSelectionQA").AddComponent<PortraitSelectionQA>();}
   if(cmd=="combat-before"||cmd=="combat-after"||cmd=="combat-search"||cmd=="combat-replay"||cmd=="combat-effects"||cmd=="combat-density"||cmd=="combat-all-density"||cmd=="combat-difficulty"){
    if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}
    if(!UnityEngine.Object.FindObjectOfType<CombatBalanceQA>())
     new GameObject("CombatBalanceQA").AddComponent<CombatBalanceQA>().label=cmd.Substring(7);
   }
   if(cmd=="combat-visual"){
    if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}
    if(!UnityEngine.Object.FindObjectOfType<RemakeVisualQA>())new GameObject("CombatVisualQA").AddComponent<RemakeVisualQA>().outputDirectory="Verification/CombatBalance/visual";
   }
   if(cmd=="continueqa"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}new GameObject("ContinueQA").AddComponent<ContinueQA>();}
   if(cmd=="continuerecordqa"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}new GameObject("ContinueRecordsQA").AddComponent<ContinueRecordsQA>();}
   if(cmd=="stagesearch"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}new GameObject("StageSearchQA").AddComponent<StageSearchQA>();}
   if(cmd=="stagelabqa"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}new GameObject("StageLabQA").AddComponent<StageLabQA>();}
   if(cmd=="stagerealtime"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}new GameObject("StageRealtime").AddComponent<StageRealtime>();}
   if(cmd=="stagetargetsearch"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}new GameObject("StageTargetedQA").AddComponent<StageSearchQA>().targeted=true;}
   if(cmd=="stageresource"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}new GameObject("StageResourceQA").AddComponent<StageResourceQA>();}
   if(cmd=="stageallresource"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}new GameObject("StageResourceQA").AddComponent<StageResourceQA>().allStages=true;}
   if(cmd=="stageruntime"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}new GameObject("StageRuntimeQA").AddComponent<StageRuntimeQA>();}
   if(cmd=="stageinteraction"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}new GameObject("StageInteractionQA").AddComponent<StageInteractionQA>();}
   if(cmd=="stageallruntime"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}new GameObject("StageRuntimeQA").AddComponent<StageRuntimeQA>().allStages=true;}
   if(cmd=="stageall"){StageUpgradeBuild.sampleOnly=false;StageUpgradeBuild.Apply();}
   if(cmd=="bombqa"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}new GameObject("PlayerSpellQA").AddComponent<PlayerSpellQA>();}
   if(cmd=="bombrealtime"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}new GameObject("PlayerSpellRealtime").AddComponent<PlayerSpellRealtime>();}
   if(cmd=="spelloutputqa"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}new GameObject("SpellOutputQA").AddComponent<SpellOutputQA>();}
   if(cmd=="timelineqa"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}new GameObject("SpellTimelineQA").AddComponent<SpellTimelineQA>();}
   if(cmd=="timelineallqa"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}new GameObject("SpellTimelineQA").AddComponent<SpellTimelineQA>().allBosses=true;}
   if(cmd=="timelineall"){SpellTimelineBuild.sampleOnly=false;SpellTimelineBuild.Apply();}
   if(cmd=="timelinetest"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}new GameObject("TimelineVerification").AddComponent<DanmakuVerification>().timelineOnly=true;}
   if(cmd=="danmakulab"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}UnityEngine.Object.FindObjectOfType<CloudHeaven>().GetComponent<DanmakuLab>().Open();}
   if(cmd=="danmakulabqa"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}new GameObject("DanmakuLabQA").AddComponent<DanmakuLabQA>();}
   if(cmd=="danmakuruntime"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}new GameObject("DanmakuRuntimeQA").AddComponent<DanmakuRuntimeQA>();}
   if(cmd=="danmakutest"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}new GameObject("DanmakuVerification").AddComponent<DanmakuVerification>();}
   if(cmd=="danmakustreamtest"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}new GameObject("DanmakuStreamVerification").AddComponent<DanmakuVerification>().streamOnly=true;}
   if(cmd=="baseline"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}new GameObject("DanmakuBaseline").AddComponent<DanmakuBaseline>();}
   if(cmd=="danmakuafter"){if(!EditorApplication.isPlaying){File.WriteAllText(Command,cmd);EditorApplication.isPlaying=true;return;}new GameObject("DanmakuAfter").AddComponent<DanmakuBaseline>().legacy=false;}
  }catch(Exception ex){Debug.LogException(ex);File.WriteAllText(Path.Combine(Root,"Verification/PresentationFailure.txt"),ex.ToString());}
 }
 static void CleanTitle(){if(EditorApplication.isPlaying){EditorApplication.isPlaying=false;File.WriteAllText(Command,"titleclean");return;}EditorSceneManager.OpenScene("Assets/STG/Scenes/CloudHeaven.unity");var g=UnityEngine.Object.FindObjectOfType<CloudHeaven>();var title=g.titlePresentation;if(title.logo){title.logo.gameObject.SetActive(false);while(title.logo.transform.childCount>0)UnityEngine.Object.DestroyImmediate(title.logo.transform.GetChild(0).gameObject);EditorUtility.SetDirty(title.logo.gameObject);}EditorUtility.SetDirty(title);EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());Debug.Log("TITLE_LEGACY_LOGO_CLEANED");}
 static void SetResolution(){var assembly=typeof(Editor).Assembly;var sizes=assembly.GetType("UnityEditor.GameViewSizes");var singleton=typeof(ScriptableSingleton<>).MakeGenericType(sizes);var instance=singleton.GetProperty("instance").GetValue(null);var get=sizes.GetMethod("GetGroup");var group=get.Invoke(instance,new object[]{Enum.ToObject(get.GetParameters()[0].ParameterType,0)});var sizeType=assembly.GetType("UnityEditor.GameViewSize");var enumType=assembly.GetType("UnityEditor.GameViewSizeType");int count=(int)group.GetType().GetMethod("GetBuiltinCount").Invoke(group,null)+(int)group.GetType().GetMethod("GetCustomCount").Invoke(group,null);var size=Activator.CreateInstance(sizeType,System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic,null,new object[]{Enum.ToObject(enumType,1),1280,960,"Journey1280x960"},null);group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{size});var viewType=assembly.GetType("UnityEditor.GameView");var view=EditorWindow.GetWindow(viewType);viewType.GetProperty("selectedSizeIndex",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic).SetValue(view,count);view.Repaint();}
 static void Install(){if(EditorApplication.isPlaying){EditorApplication.isPlaying=false;File.WriteAllText(Command,"install");return;}EditorSceneManager.OpenScene("Assets/STG/Scenes/CloudHeaven.unity");var g=UnityEngine.Object.FindObjectOfType<CloudHeaven>();var p=g.GetComponent<JourneyPresentation>();if(!p)p=g.gameObject.AddComponent<JourneyPresentation>();p.game=g;p.bodyFont=AssetDatabase.LoadAssetAtPath<Font>("Assets/Shared/NotoSansCJKsc-Regular.otf");p.brushFont=AssetDatabase.LoadAssetAtPath<Font>("Assets/Shared/TitleFonts/MaShanZheng-Regular.ttf");p.numberFont=AssetDatabase.LoadAssetAtPath<Font>("Assets/Shared/TitleFonts/CormorantGaramond-MediumItalic.ttf");p.moonArt=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Backgrounds/Title.png");p.inkArt=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Title/MenuInkWash.png");EditorUtility.SetDirty(g);EditorUtility.SetDirty(p);EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());AssetDatabase.SaveAssets();Debug.Log("JOURNEY_PRESENTATION_INSTALLED");}
}
