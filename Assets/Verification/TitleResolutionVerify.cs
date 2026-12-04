#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System;
using System.Collections;
using System.IO;
// Changes only the temporary editor Game view. The saved project canvas keeps adaptive layout.
public class TitleResolutionVerify:MonoBehaviour {
 IEnumerator Start(){var game=FindObjectOfType<CloudHeaven>();game.ShowTitle();var assembly=typeof(Editor).Assembly;var sizes=assembly.GetType("UnityEditor.GameViewSizes");var singleton=typeof(ScriptableSingleton<>).MakeGenericType(sizes);var instance=singleton.GetProperty("instance").GetValue(null);var group=sizes.GetMethod("GetGroup").Invoke(instance,new object[]{Enum.ToObject(sizes.GetMethod("GetGroup").GetParameters()[0].ParameterType,0)});var sizeType=assembly.GetType("UnityEditor.GameViewSize");var enumType=assembly.GetType("UnityEditor.GameViewSizeType");var add=group.GetType().GetMethod("AddCustomSize");var getBuiltin=group.GetType().GetMethod("GetBuiltinCount");var getCustom=group.GetType().GetMethod("GetCustomCount");var viewType=assembly.GetType("UnityEditor.GameView");var view=EditorWindow.GetWindow(viewType);var selected=viewType.GetProperty("selectedSizeIndex",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic);int previous=(int)selected.GetValue(view);string root=@"C:\Users\17297\Desktop\西行停云驿";var lines=new System.Collections.Generic.List<string>();
  foreach(var wh in new[]{new Vector2Int(640,480),new Vector2Int(1280,960),new Vector2Int(1920,1080)}){object size=Activator.CreateInstance(sizeType,System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic,null,new object[]{Enum.ToObject(enumType,1),wh.x,wh.y,"TitleQA_"+wh.x+"x"+wh.y},null);int index=(int)getBuiltin.Invoke(group,null)+(int)getCustom.Invoke(group,null);add.Invoke(group,new[]{size});selected.SetValue(view,index);view.Repaint();yield return new WaitForSecondsRealtime(2.2f);var title=game.titlePresentation;float actual=title.background.rectTransform.rect.width/title.background.rectTransform.rect.height;bool ok=Mathf.Abs(actual-4f/3)<.001&&title.frame.localScale.x==title.frame.localScale.y;lines.Add((ok?"PASS ":"FAIL ")+wh.x+"x"+wh.y+" actual="+Screen.width+"x"+Screen.height+" frameAspect="+actual);yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(root+"/运行截图/标题重制_"+wh.x+"x"+wh.y+".png");yield return null;}
 selected.SetValue(view,previous);File.WriteAllLines(root+"/标题分辨率验证.txt",lines);Debug.Log("TITLE_RESOLUTION_COMPLETE");}
}
#endif
