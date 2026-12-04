using UnityEditor;
using UnityEditor.SceneManagement;

public static class CloudHeavenPlay {
    [MenuItem("Cloud Heaven/从标题开始游戏")]
    public static void Run() {
        if (EditorApplication.isPlaying) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.OpenScene("Assets/STG/Scenes/CloudHeaven.unity");
        EditorApplication.isPlaying = true;
    }
}
