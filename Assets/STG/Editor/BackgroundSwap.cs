using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
public static class BackgroundSwap {
 public static void Apply(){EditorSceneManager.OpenScene("Assets/STG/Scenes/CloudHeaven.unity");var g=Object.FindObjectOfType<CloudHeaven>();var title=g.titlePresentation;title.logo.gameObject.SetActive(false);
  for(int i=0;i<title.entries.Length;i++){var e=title.entries[i];e.home=new Vector2(-180,48-i*25);e.root.anchoredPosition=e.home;e.label.fontSize=25;e.label.outlineWidth=.3f;}
  var guide=title.help.rectTransform;guide.anchoredPosition=new Vector2(-155,-191);title.help.color=new Color(.91f,.92f,.86f);
  var atmosphere=title.GetComponentInChildren<TitleAtmosphere>(true);foreach(var d in atmosphere.drifts){var im=d.rect.GetComponent<Image>();if(!im)continue;if(d.rect.name.StartsWith("Rain")){var c=im.color;c.a*=.4f;im.color=c;}if(d.rect.name.StartsWith("PaintedMist")){var c=im.color;c.a=.065f;im.color=c;}}
  // New source already contains its Chinese title and subtitle; never place a second logo over it.
  g.titleText.text=TitleScreen.OfficialName;EditorUtility.SetDirty(title);EditorUtility.SetDirty(atmosphere);EditorUtility.SetDirty(g);AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());Debug.Log("TITLE_BACKGROUND_SWAP_PASS embeddedLogo single");}
}
