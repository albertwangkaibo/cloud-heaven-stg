using System;
using System.Reflection;
using System.Linq.Expressions;
using UnityEditor;
// Unity 2022 exposes the editor title callback internally. Reflection is editor-only;
// the built player receives its native title from PlayerSettings.productName.
[InitializeOnLoad]public static class GameWindowTitle {
 static Delegate callback;
 static GameWindowTitle(){EditorApplication.delayCall+=Install;}
 static void Install(){try{var flags=BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;var evt=typeof(EditorApplication).GetEvent("updateMainWindowTitle",flags);if(evt==null)return;var invoke=evt.EventHandlerType.GetMethod("Invoke");var param=invoke.GetParameters();if(param.Length!=1||invoke.ReturnType!=typeof(void))return;var p=Expression.Parameter(param[0].ParameterType,"descriptor");var body=Expression.Call(typeof(GameWindowTitle).GetMethod("Set",BindingFlags.Static|BindingFlags.NonPublic),Expression.Convert(p,typeof(object)));callback=Expression.Lambda(evt.EventHandlerType,body,p).Compile();evt.GetAddMethod(true).Invoke(null,new object[]{callback});typeof(EditorApplication).GetMethod("UpdateMainWindowTitle",flags)?.Invoke(null,null);}catch(Exception e){UnityEngine.Debug.LogWarning("Editor title callback unavailable: "+e.Message);}}
 static void Set(object descriptor){var t=descriptor.GetType();var field=t.GetField("title",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);if(field!=null)field.SetValue(descriptor,"西行停云驿～Cloud Heaven · Unity Editor");else t.GetProperty("title",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)?.SetValue(descriptor,"西行停云驿～Cloud Heaven · Unity Editor");}
}
