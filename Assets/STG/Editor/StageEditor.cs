using UnityEngine;
using UnityEditor;
public class StageEditor:EditorWindow {
 StageDefinition stage;Editor details;
 [MenuItem("Cloud Heaven/七关流程与波次编辑器")]
 static void Open()=>GetWindow<StageEditor>("关卡与波次");
 void OnGUI(){EditorGUILayout.HelpBox("Stage配置控制独立背景、Boss、音乐、阶段和时间表。修改波次与符卡前复制稳定资源。主线按Campus→Final，Extra独立。",MessageType.Info);var chosen=EditorGUILayout.ObjectField("关卡",stage,typeof(StageDefinition),false) as StageDefinition;if(chosen!=stage){stage=chosen;details=null;}if(stage){if(!details)details=Editor.CreateEditor(stage);details.OnInspectorGUI();if(GUILayout.Button("保存关卡")){EditorUtility.SetDirty(stage);AssetDatabase.SaveAssets();}if(GUILayout.Button("运行中以单关模式重开")){var g=FindObjectOfType<CloudHeaven>();if(g&&EditorApplication.isPlaying){int index=System.Array.IndexOf(g.campaign.stages,stage);if(index>=0){g.StagePractice();g.campaign.selectedStage=index;g.Begin();}}}}
 }
}
