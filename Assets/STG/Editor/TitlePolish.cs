using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
public static class TitlePolish {
 public static void Apply(){EditorSceneManager.OpenScene("Assets/STG/Scenes/CloudHeaven.unity");var g=Object.FindObjectOfType<CloudHeaven>();var title=g.titlePresentation;
  Set(title,"Brush_Xixing",80,195,64);Set(title,"Brush_Tingyunyi",194,150,58);Set(title,"EnglishSubtitle",200,112,27);Set(title,"Inscription",216,90,12);Set(title,"VermilionSeal",287,204,14);
  foreach(var e in title.entries){e.label.outlineColor=new Color(.12f,.045f,.19f);e.label.outlineWidth=.28f;}
  // One official identity in each existing screen, not duplicate HUD lines.
  foreach(var text in g.hud.GetComponentsInChildren<Text>(true)){if(text.text==TitleScreen.OfficialName){if(text.rectTransform.anchoredPosition.y>190){text.fontSize=12;text.text=TitleScreen.OfficialName;}else text.text="";}}
  foreach(var p in new[]{g.pausePage,g.resultPage,g.creditsPage,g.music.roomPage}){var name=p.transform.Find("OfficialGameName");if(name){var r=name.GetComponent<RectTransform>();r.anchoredPosition=new Vector2(0,p==g.pausePage?127:p==g.music.roomPage?-213:195);}}
  g.titleText.text=TitleScreen.OfficialName;g.titlePage.SetActive(false);EditorUtility.SetDirty(g);EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());AssetDatabase.SaveAssets();Debug.Log("TITLE_POLISH_PASS faceClear logoTopRight");}
 static void Set(TitleScreen title,string name,float x,float y,int size){var t=title.GetComponentsInChildren<TextMeshProUGUI>(true);foreach(var text in t)if(text.name==name){text.rectTransform.anchoredPosition=new Vector2(x,y);text.fontSize=size;}}
}
