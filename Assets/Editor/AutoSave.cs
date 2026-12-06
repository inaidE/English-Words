using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class AutoSave
{
    private const double Interval = 20;
    private static double lastSaveTime;

    static AutoSave()
    {
        lastSaveTime = EditorApplication.timeSinceStartup;
        EditorApplication.update += Update;
    }

    private static void Update()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode ||
            EditorApplication.isCompiling ||
            EditorApplication.isUpdating)
            return;

        if (EditorApplication.timeSinceStartup - lastSaveTime < Interval)
            return;

        lastSaveTime = EditorApplication.timeSinceStartup;

        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);

            if (scene.isDirty && !string.IsNullOrEmpty(scene.path))
                EditorSceneManager.SaveScene(scene);
        }
    }
}