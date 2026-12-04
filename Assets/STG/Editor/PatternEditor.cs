using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
// 编辑真实ScriptableObject资源；运行预览直接调用游戏同一套发射器。
public class PatternEditor : EditorWindow {
 BulletPattern pattern;Editor inspector;int tab;
 [MenuItem("Cloud Heaven/弹幕与符卡编辑器")]static void Open(){GetWindow<PatternEditor>("弹幕与符卡");}
 void OnGUI(){EditorGUILayout.HelpBox("选取Data中的符卡/Example资源。改动会保存到真实配置；不要覆盖稳定符卡，先复制个人版本。",MessageType.Info);var next=EditorGUILayout.ObjectField("配置",pattern,typeof(BulletPattern),false) as BulletPattern;if(next!=pattern){pattern=next;inspector=null;}if(pattern){if(inspector==null)inspector=Editor.CreateEditor(pattern);inspector.OnInspectorGUI();if(GUILayout.Button("保存配置")){EditorUtility.SetDirty(pattern);AssetDatabase.SaveAssets();}if(GUILayout.Button("运行中立即预览")){var game=FindObjectOfType<CloudHeaven>();if(EditorApplication.isPlaying&&game)game.PreviewPattern(pattern);else EditorUtility.DisplayDialog("预览","先打开CloudHeaven场景并Play，再点击预览。","确定");}}
  if(GUILayout.Button("打开STG场景"))EditorSceneManager.OpenScene("Assets/STG/Scenes/CloudHeaven.unity");
 }
}
