using System.IO;
using UnityEngine;
using UnityEditor;
[InitializeOnLoad]public static class TitleBridge {
 static string file=>@"C:\Users\17297\Documents\Codex\2026-12-01\unity-unitypackage-c-users-17297-desktop\work\title\command.txt";
 static TitleBridge(){EditorApplication.update+=Tick;}
 static void Tick(){if(EditorApplication.isCompiling||!File.Exists(file))return;string c;try{c=File.ReadAllText(file).Trim();File.Delete(file);}catch(IOException){return;}
  if(c=="stop")EditorApplication.isPlaying=false;if(c=="play")EditorApplication.isPlaying=true;if(c=="build"){if(EditorApplication.isPlaying){EditorApplication.isPlaying=false;File.WriteAllText(file,"build");return;}TitleBuild.Apply();}if(c=="resolutions")new GameObject("TitleResolutionChecks").AddComponent<TitleResolutionVerify>();if(c=="swap")BackgroundSwap.Apply();if(c=="polish")TitlePolish.Apply();if(c=="verify")new GameObject("TitleVerification").AddComponent<TitleVerify>();}
}
