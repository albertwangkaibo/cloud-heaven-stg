using UnityEditor;
using UnityEngine;
using System.IO;
[InitializeOnLoad]
public static class RemakeArtImport {
 static RemakeArtImport(){EditorApplication.delayCall+=Apply;}
 public static void Apply(){
  ImportSelectionPortrait("Reimu");
  ImportSelectionPortrait("Marisa");
  string path="Assets/STG/Resources/STG/Remake/MoonRoad.png";
  var importer=AssetImporter.GetAtPath(path) as TextureImporter;
  if(!importer)return;
  importer.textureType=TextureImporterType.Sprite;
  importer.spriteImportMode=SpriteImportMode.Single;
  importer.mipmapEnabled=false;
  importer.maxTextureSize=2048;
  importer.textureCompression=TextureImporterCompression.Uncompressed;
  importer.SaveAndReimport();
  string sheetPath="Assets/STG/Resources/STG/Remake/SixJourneys.png";
  var sheet=AssetImporter.GetAtPath(sheetPath) as TextureImporter;
  if(!sheet)return;
  sheet.npotScale=TextureImporterNPOTScale.None;
  sheet.textureType=TextureImporterType.Sprite;
  sheet.spriteImportMode=SpriteImportMode.Multiple;
  sheet.mipmapEnabled=false;
  sheet.maxTextureSize=2048;
  sheet.textureCompression=TextureImporterCompression.Uncompressed;
  sheet.GetSourceTextureWidthAndHeight(out int sourceWidth,out int sourceHeight);
  var names=new[]{"Bamboo","Lake","Temple","Mountain","Final","Extra"};
  var slices=new SpriteMetaData[6];
  for(int i=0;i<6;i++){
   slices[i]=new SpriteMetaData{name=names[i],pivot=new Vector2(.5f,.5f),alignment=0,
    rect=new Rect(i%3*(sourceWidth/3),(1-i/3)*(sourceHeight/2),sourceWidth/3,sourceHeight/2)};
  }
  sheet.spritesheet=slices;
  sheet.SaveAndReimport();
 }
 static void ImportSelectionPortrait(string id){
  string path="Assets/STG/Resources/STG/Remake/"+id+"Standing.png";
  var importer=AssetImporter.GetAtPath(path) as TextureImporter;
  if(!importer)return;
  if(importer.textureType!=TextureImporterType.Sprite){
   importer.textureType=TextureImporterType.Sprite;
   importer.spriteImportMode=SpriteImportMode.Single;
   importer.npotScale=TextureImporterNPOTScale.None;
   importer.alphaIsTransparency=true;
   importer.mipmapEnabled=false;
   importer.maxTextureSize=2048;
   importer.textureCompression=TextureImporterCompression.Uncompressed;
   importer.filterMode=FilterMode.Bilinear;
   importer.SaveAndReimport();
  }
  var profile=CharacterProfile.Find(id);
  var portrait=AssetDatabase.LoadAssetAtPath<Sprite>(path);
  if(profile&&portrait&&profile.selectionPortrait!=portrait){
   profile.selectionPortrait=portrait;
   EditorUtility.SetDirty(profile);
   AssetDatabase.SaveAssets();
  }
 }
}
