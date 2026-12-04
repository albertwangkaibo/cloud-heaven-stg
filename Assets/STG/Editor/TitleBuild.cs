using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.TextCore.LowLevel;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class TitleBuild {
 const string Art="Assets/Art/Title/",Fonts="Assets/Shared/TitleFonts/";
 static TMP_FontAsset brush,serif,cjk;static CloudHeaven game;
 public static void Apply(){
  if(!AssetDatabase.IsValidFolder("Assets/TextMesh Pro/Resources")){var pkg=Directory.GetFiles("Library/PackageCache","TMP Essential Resources.unitypackage",SearchOption.AllDirectories).FirstOrDefault();if(pkg==null)throw new Exception("TMP Essential Resources package unavailable");AssetDatabase.ImportPackage(pkg,false);AssetDatabase.Refresh();}
  foreach(string file in Directory.GetFiles(Art,"*.png")){var path=file.Replace('\\','/');var ti=(TextureImporter)AssetImporter.GetAtPath(path);ti.textureType=TextureImporterType.Sprite;ti.spriteImportMode=SpriteImportMode.Single;ti.filterMode=FilterMode.Bilinear;ti.mipmapEnabled=false;ti.alphaIsTransparency=true;ti.maxTextureSize=2048;ti.textureCompression=TextureImporterCompression.Uncompressed;ti.SaveAndReimport();}
  var brushFont=AssetDatabase.LoadAssetAtPath<Font>(Fonts+"MaShanZheng-Regular.ttf");var serifFont=AssetDatabase.LoadAssetAtPath<Font>(Fonts+"CormorantGaramond-MediumItalic.ttf");var cjkFont=AssetDatabase.LoadAssetAtPath<Font>("Assets/Shared/NotoSansCJKsc-Regular.otf");
  brush=FontAsset(brushFont,"MaShanZheng_Title_SDF",90,2048);serif=FontAsset(serifFont,"Cormorant_Title_SDF",64,1024);cjk=FontAsset(cjkFont,"Noto_Title_SDF",40,2048);serif.fallbackFontAssetTable.Add(cjk);brush.fallbackFontAssetTable.Add(cjk);
  if(!brush.TryAddCharacters("西行停云驿山月西行至此，云亦忘归。",out string missing))throw new Exception("Brush glyphs missing "+missing);
  cjk.TryAddCharacters("西行停云驿～Cloud Heaven\n故事开始未解锁开发中录像最高分六面主线已通关未通关记录返回继续取消退出本作东方Project非官方二次创作原作上海爱丽丝幻乐团制作素材鉴赏方向键选择确认暂无音量简单普通↑↓返回ESC0123456789",out string ignore);
  serif.TryAddCharacters("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 /:·—()",out ignore);
  EditorSceneManager.OpenScene("Assets/STG/Scenes/CloudHeaven.unity");game=UnityEngine.Object.FindObjectOfType<CloudHeaven>();if(game.titlePresentation)throw new Exception("Title already applied; use targeted edits rather than rebuilding");
  game.canvas.sortingOrder=10;game.playfieldView=game.canvas.GetComponentsInChildren<RawImage>(true).First(x=>x.name=="Vertical Playfield");
  var root=new GameObject("MoonRainTitle",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster),typeof(TitleScreen));var canvas=root.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=5;var scaler=root.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(640,480);scaler.matchWidthOrHeight=1;
  var title=root.GetComponent<TitleScreen>();title.game=game;game.titlePresentation=title;title.uiAudio=root.AddComponent<AudioSource>();title.uiAudio.playOnAwake=false;title.moveSound=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/STG/Resources/STG/Audio/Hit.wav");title.confirmSound=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/STG/Resources/STG/Audio/Switch.wav");
  var wide=Pic(root.transform,"WidePaintedExtension",Sprite("WidescreenHaze"),0,0,640,480);Stretch(wide.rectTransform);wide.color=new Color(.45f,.36f,.5f,1);
  var frame=Rect(root.transform,"Classic640x480",0,0,640,480);title.frame=frame;title.background=Pic(frame,"UserMoonlitJinyun",Sprite("MoonlitJinyun"),0,0,640,480);title.background.raycastTarget=false;
  Pic(frame,"LeftInkWash",Sprite("MenuInkWash"),0,0,640,480);
  var effects=Rect(frame,"IndependentAtmosphere",0,0,640,480).gameObject.AddComponent<TitleAtmosphere>();var drifts=new List<TitleDrift>();
  var glow=Rect(frame,"BoundaryLight",0,0,640,480);effects.glow=glow.gameObject.AddComponent<CanvasGroup>();var g1=Pic(glow,"VioletBoundary",Sprite("BoundaryGlow"),100,100,450,370);g1.color=new Color(.75f,.35f,.65f,.32f);
  var moon=Pic(glow,"MoonHalo",Sprite("BoundaryGlow"),-118,145,370,330);moon.color=new Color(1,.83f,.64f,.13f);effects.moonlight=moon;
  for(int i=0;i<3;i++){var mist=Pic(effects.transform,"PaintedMist"+i,Sprite("PaintedMist"),0,-80+i*74,760,100+i*20);mist.color=new Color(.87f,.8f,.94f,.10f);drifts.Add(new TitleDrift{rect=mist.rectTransform,home=mist.rectTransform.anchoredPosition,velocity=new Vector2(i%2==0?1.4f:-1.1f,0),phase=i*1.8f,amplitude=4,wrap=true});}
  var random=new System.Random(2711);
  for(int i=0;i<45;i++){float x=(float)random.NextDouble()*640-320,y=(float)random.NextDouble()*480-240;var rain=Pic(effects.transform,"Rain"+i,Sprite("RainThread"),x,y,1.4f,18+(float)random.NextDouble()*16);rain.color=new Color(.82f,.8f,.94f,.12f+(float)random.NextDouble()*.08f);drifts.Add(new TitleDrift{rect=rain.rectTransform,home=new Vector2(x,y),velocity=new Vector2(-8,-75-(float)random.NextDouble()*45),wrap=true});}
  for(int i=0;i<14;i++){float x=(float)random.NextDouble()*640-320,y=(float)random.NextDouble()*480-240;var p=Pic(effects.transform,"MoonMote"+i,Sprite("MoonlightMote"),x,y,2+(float)random.NextDouble()*2,3);p.color=new Color(1,.91f,.74f,.23f);drifts.Add(new TitleDrift{rect=p.rectTransform,home=new Vector2(x,y),velocity=new Vector2(.7f,1.5f),amplitude=3,phase=i,wrap=true});}
  var amulet=game.art.Get("Bullets/Amulet")??game.art.Get("Bullets/Amulet_Red");for(int i=0;i<5;i++){var p=Pic(effects.transform,"DriftingAmulet"+i,amulet,-70+i*73,-186+i*47,8,17);p.color=new Color(.94f,.85f,.86f,.15f);drifts.Add(new TitleDrift{rect=p.rectTransform,home=p.rectTransform.anchoredPosition,velocity=new Vector2(.5f,.7f),amplitude=4,phase=i,rotation=(i%2==0?2:-2),baseAngle=i*13-30,wrap=true});}
  effects.drifts=drifts.ToArray();
  var logo=Rect(frame,"CalligraphyLogo",0,0,640,480);title.logo=logo.gameObject.AddComponent<CanvasGroup>();
  var first=Label(logo,"Brush_Xixing","西行",brush,74,87,178,160,90);first.color=new Color(.98f,.96f,.9f);first.rectTransform.localRotation=Quaternion.Euler(0,0,8);Outline(first,.23f);
  var rest=Label(logo,"Brush_Tingyunyi","停云驿",brush,64,187,124,245,84);rest.color=new Color(.94f,.84f,.57f);rest.rectTransform.localRotation=Quaternion.Euler(0,0,4);Outline(rest,.23f);
  var en=Label(logo,"EnglishSubtitle","～Cloud Heaven",serif,30,179,76,275,42);en.rectTransform.localRotation=Quaternion.Euler(0,0,4);en.color=new Color(.96f,.91f,.8f);Outline(en,.13f);
  var seal=Label(logo,"VermilionSeal","山\n月",brush,14,288,191,26,42);seal.color=new Color(.76f,.2f,.24f);Outline(seal,.1f);
  var verse=Label(logo,"Inscription","西行至此，云亦忘归。",brush,14,192,48,260,22);verse.color=new Color(.87f,.83f,.79f);Outline(verse,.15f);
  var menu=Rect(frame,"PureTextVerticalMenu",0,0,640,480);string[] names={"Story Start","Extra Start","Practice Start","Spell Practice","Replay","Result","Music Room","Option","Quit"};string[] ids={"Story","Extra","Practice","Spell","Replay","Result","Music","Option","Quit"};var items=new List<TitleMenuEntry>();
  for(int i=0;i<names.Length;i++){float y=53-i*26;var rt=Rect(menu,"Menu_"+ids[i],-180,y,200,28);var label=Label(rt,"Label",names[i]+(i==4?"  <size=10>未解锁</size>":""),serif,26,0,0,200,28);label.alignment=TextAlignmentOptions.MidlineLeft;label.raycastTarget=true;Outline(label,.2f);var group=rt.gameObject.AddComponent<CanvasGroup>();var pointer=label.gameObject.AddComponent<TitlePointer>();pointer.screen=title;pointer.index=i;items.Add(new TitleMenuEntry{id=ids[i],root=rt,label=label,group=group,home=new Vector2(-180,y),available=i!=4});}
  title.entries=items.ToArray();var mark=Pic(menu,"SelectedOfuda",amulet,-287,53,10,23);mark.color=new Color(1,.87f,.7f);title.marker=mark.rectTransform;
  ClickLabel(game.selectPage.transform,"短程挑战 · 60–90秒",-190,-128,170,20,game.Challenge);var challengeLink=game.gameObject.AddComponent<TitleChallengeLink>();challengeLink.game=game;challengeLink.link=game.selectPage.transform.Find("短程挑战 · 60–90秒").gameObject;
  title.help=Label(frame,"KeyboardGuide","↑↓ 选择  /  Z 确认  /  X 返回",cjk,8,-155,-199,280,18);title.help.alignment=TextAlignmentOptions.MidlineLeft;title.help.color=new Color(.83f,.76f,.74f);Outline(title.help,.12f);
  Label(frame,"NonOfficialCredit","东方Project非官方二次创作  /  原作 ZUN・上海爱丽丝幻乐团",cjk,8,0,-222,610,18).color=new Color(.9f,.86f,.83f);
  title.replayPage=Modal(frame,"ReplayUnavailable","Replay · 尚未解锁\n\n录像与回放功能仍在开发中。\n\nZ / X 返回标题菜单",title);
  title.recordPage=Modal(frame,"PlayerRecords","",title);title.recordText=title.recordPage.GetComponentInChildren<TextMeshProUGUI>();ClickLabel(title.recordPage.transform,"Credits / 制作与素材",0,-155,240,25,title.OpenCredits);title.recordText.rectTransform.anchoredPosition=new Vector2(0,15);title.recordText.rectTransform.sizeDelta=new Vector2(460,300);
  title.quitPage=Modal(frame,"QuitConfirmation","Quit\n\n结束今夜的旅程？\n\nZ / Enter 退出   ·   X 取消",title);ClickLabel(title.quitPage.transform,"Quit / 退出",-100,-125,160,27,title.Quit);ClickLabel(title.quitPage.transform,"Cancel / 取消",100,-125,160,27,title.Back);
  // Extra is implemented and deliberately available; Replay is the sole locked mode.
  root.SetActive(false);game.titlePage.SetActive(false);RenamePlayerStrings(game);PlayerSettings.productName=TitleScreen.OfficialName;PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=960;PlayerSettings.resizableWindow=true;PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
  EditorUtility.SetDirty(game);AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());Debug.Log("TITLE_BUILD_PASS glyphs=西行停云驿 name="+PlayerSettings.productName);
 }
 static TMP_FontAsset FontAsset(Font f,string name,int size,int atlas){if(!f)throw new Exception("Missing font "+name);var a=TMP_FontAsset.CreateFontAsset(f,size,9,GlyphRenderMode.SDFAA,atlas,atlas,AtlasPopulationMode.Dynamic,true);a.name=name;string path=Fonts+name+".asset";AssetDatabase.CreateAsset(a,path);AssetDatabase.AddObjectToAsset(a.material,a);foreach(var texture in a.atlasTextures)AssetDatabase.AddObjectToAsset(texture,a);a.fallbackFontAssetTable=new List<TMP_FontAsset>();return a;}
 static Sprite Sprite(string name)=>AssetDatabase.LoadAssetAtPath<Sprite>(Art+name+".png");
 static RectTransform Rect(Transform p,string name,float x,float y,float w,float h){var o=new GameObject(name,typeof(RectTransform));o.transform.SetParent(p,false);var rt=o.GetComponent<RectTransform>();rt.anchorMin=rt.anchorMax=new Vector2(.5f,.5f);rt.pivot=new Vector2(.5f,.5f);rt.anchoredPosition=new Vector2(x,y);rt.sizeDelta=new Vector2(w,h);return rt;}
 static void Stretch(RectTransform r){r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;}
 static Image Pic(Transform p,string n,Sprite sp,float x,float y,float w,float h){var r=Rect(p,n,x,y,w,h);var im=r.gameObject.AddComponent<Image>();im.sprite=sp;im.raycastTarget=false;return im;}
 static TextMeshProUGUI Label(Transform p,string n,string text,TMP_FontAsset f,int size,float x,float y,float w,float h){var r=Rect(p,n,x,y,w,h);var t=r.gameObject.AddComponent<TextMeshProUGUI>();t.font=f;t.text=text;t.fontSize=size;t.enableWordWrapping=false;t.overflowMode=TextOverflowModes.Overflow;t.alignment=TextAlignmentOptions.Center;t.raycastTarget=false;t.color=new Color(.94f,.89f,.8f);return t;}
 static void Outline(TextMeshProUGUI t,float width){t.outlineColor=new Color(.13f,.06f,.2f,.98f);t.outlineWidth=width;}
 static GameObject Modal(Transform parent,string n,string text,TitleScreen screen){var r=Rect(parent,n,0,0,640,480);var im=r.gameObject.AddComponent<Image>();im.color=new Color(.08f,.04f,.13f,.94f);var t=Label(r,"ModalText",text,cjk,18,0,15,520,310);ClickLabel(r,"Back / 返回",0,-175,180,26,screen.Back);r.gameObject.SetActive(false);return r.gameObject;}
 static void ClickLabel(Transform parent,string text,float x,float y,float w,float h,UnityEngine.Events.UnityAction action){var t=Label(parent,text,text,cjk,14,x,y,w,h);t.raycastTarget=true;var b=t.gameObject.AddComponent<Button>();b.targetGraphic=t;b.transition=Selectable.Transition.ColorTint;var colors=b.colors;colors.highlightedColor=new Color(1,.88f,.5f);b.colors=colors;UnityEditor.Events.UnityEventTools.AddPersistentListener(b.onClick,action);}
 static void RenamePlayerStrings(CloudHeaven g){foreach(var t in Resources.FindObjectsOfTypeAll<Text>())if(t.gameObject.scene.IsValid()){t.text=t.text.Replace("东方project西行停云驿 - Cloud Heaven",TitleScreen.OfficialName).Replace("东方project西行停云驿 ～ Cloud Heaven",TitleScreen.OfficialName).Replace("東方縉雲異聞",TitleScreen.OfficialName).Replace("西行停云驿 ～ Cloud Heaven",TitleScreen.OfficialName);if(t.text=="Cloud Heaven"||t.text=="西行停云驿")t.text=TitleScreen.OfficialName;}
  foreach(var page in new[]{g.pausePage,g.resultPage,g.creditsPage,g.music.roomPage})Label(page.transform,"OfficialGameName",TitleScreen.OfficialName,cjk,11,0,195,560,22);
 }
}
