using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;

// Compare recording content, not just track IDs: two IDs may refer to the same song.
[InitializeOnLoad]
public static class BossMusicValidation {
 static string Root => Directory.GetParent(Application.dataPath).FullName;
 static string Request => Path.Combine(Root,"Verification/BossMusicValidation.request");
 static BossMusicValidation(){EditorApplication.update+=CheckRequest;}
 static void CheckRequest(){
  if(EditorApplication.isCompiling||EditorApplication.isUpdating||!File.Exists(Request))return;
  File.Delete(Request);
  Validate();
 }
 static string Hash(string path){using(var sha=SHA256.Create())using(var stream=File.OpenRead(path))return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","").ToLowerInvariant();}
 [MenuItem("Cloud Heaven/验证七位Boss音乐不重复")]
 public static void Validate(){
  var rows=new List<string>();int failures=0;
  Action<string,bool> check=(name,ok)=>{rows.Add((ok?"PASS ":"FAIL ")+name);if(!ok)failures++;};
  try {
   var config=Resources.Load<TextAsset>("STG/music_tracks");
   var db=JsonUtility.FromJson<MusicDatabase>(config.text);
   check("Music track IDs unique",db.tracks.Select(t=>t.id).Distinct().Count()==db.tracks.Length);
   var recordings=new Dictionary<string,string>();
   foreach(var t in db.tracks){
    var clip=Resources.Load<AudioClip>(t.resource);
    check("Load approved audio "+t.id,t.approved&&clip&&clip.length>1);
    if(!clip)continue;
    string path=AssetDatabase.GetAssetPath(clip);
    var importer=AssetImporter.GetAtPath(path) as AudioImporter;
    check("Streaming "+t.id,importer&&importer.defaultSampleSettings.loadType==AudioClipLoadType.Streaming);
    recordings[t.id]=Hash(Path.Combine(Root,path));
    rows.Add("AUDIO "+t.id+" seconds="+clip.length.ToString("F3",System.Globalization.CultureInfo.InvariantCulture)+" frequency="+clip.frequency+" channels="+clip.channels+" sha256="+recordings[t.id]);
   }
   var used=new HashSet<string>();
   var stages=AssetDatabase.FindAssets("t:StageDefinition",new[]{"Assets/STG/Data/Stages"});
   check("Seven stages",stages.Length==7);
   foreach(var guid in stages){
    var s=AssetDatabase.LoadAssetAtPath<StageDefinition>(AssetDatabase.GUIDToAssetPath(guid));
    string hash;
    bool found=recordings.TryGetValue(s.bossMusic,out hash);
    check("Boss "+s.bossId+" uses unique recording "+s.bossMusic,found&&used.Add(hash));
    check("Stage music resolves "+s.stageId,recordings.ContainsKey(s.stageMusic));
   }
   foreach(var pair in new[]{new[]{"GorgeousGuardianUser","IOSYS - Gorgeous Guardian.mp3"},new[]{"MagicMasqueradeUser","Iron Attack! - Magic Masquerade (インスト).mp3"},new[]{"SatelliteUser","豚乙女 - 幻想のサテライト.mp3"},new[]{"IrohaUser","Senya - 色は匂へど散りぬるを (幻想万華鏡 春雪異変の章 OP主題歌).mp3"}}){
    var source=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"Downloads",pair[1]);
    var destination=Path.Combine(Application.dataPath,"STG/Resources/STG/Audio/UserProvided",pair[0]+".mp3");
    if(File.Exists(source))check("Original MP3 byte match "+pair[0],Hash(source)==Hash(destination));
   }
  }catch(Exception ex){failures++;rows.Add("FAIL "+ex);}
  rows.Add("Failures="+failures);
  Directory.CreateDirectory(Path.Combine(Root,"Verification"));
  File.WriteAllLines(Path.Combine(Root,"Verification/BossMusicValidation.txt"),rows);
  Debug.Log("BOSS_MUSIC_VALIDATION_COMPLETE failures="+failures);
 }
}
