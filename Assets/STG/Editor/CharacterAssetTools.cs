using UnityEngine;
using UnityEditor;
public class CharacterAssetTools:EditorWindow {
 string[] ids={"Reimu","Marisa","Dengli","Qingyun","Dailing","Danxia","Yunling","Jinhua","Yuchuan"};int selected;Vector2 scroll;
 [MenuItem("Cloud Heaven/人物美术与动画检阅")]
 static void Open()=>GetWindow<CharacterAssetTools>("人物美术与动画");
 void OnGUI(){selected=EditorGUILayout.Popup("角色",selected,ids);var p=CharacterProfile.Find(ids[selected]);if(!p){EditorGUILayout.HelpBox("未找到角色配置",MessageType.Warning);return;}scroll=EditorGUILayout.BeginScrollView(scroll);EditorGUILayout.LabelField(p.displayName,EditorStyles.boldLabel);EditorGUILayout.HelpBox(p.qualityStatus,MessageType.Info);EditorGUILayout.ObjectField("统一配置",p,typeof(CharacterProfile),false);EditorGUILayout.ObjectField("立绘",p.portrait,typeof(Sprite),false);EditorGUILayout.ObjectField("Animator",p.controller,typeof(RuntimeAnimatorController),false);EditorGUILayout.ObjectField("视觉预制件",p.visualPrefab,typeof(GameObject),false);EditorGUILayout.LabelField("实际判定半径",p.hitRadius.ToString("F3"));
  if(GUILayout.Button("选中人物配置")){Selection.activeObject=p;EditorGUIUtility.PingObject(p);}
  if(GUILayout.Button("打开帧表 Sprite Editor")){Selection.activeObject=p.idle[0].texture;EditorGUIUtility.PingObject(Selection.activeObject);EditorApplication.ExecuteMenuItem("Window/2D/Sprite Editor");}
  if(GUILayout.Button("查看 Animator")){AssetDatabase.OpenAsset(p.controller);}
  foreach(var e in p.expressions){EditorGUILayout.LabelField(e.id+"："+e.note,EditorStyles.wordWrappedLabel);EditorGUILayout.ObjectField(e.sprite,typeof(Sprite),false);}
  EditorGUILayout.EndScrollView();}
}
