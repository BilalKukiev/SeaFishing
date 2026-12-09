using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SeaFishing
{
    [InitializeOnLoad]
    internal static class RefreshCatchLabels
    {
        static RefreshCatchLabels()
        {
            EditorSceneManager.sceneOpened += (scene, mode) => UpdateLabels(scene);
            EditorApplication.delayCall += () => UpdateLabels(SceneManager.GetActiveScene());
        }

        private static void UpdateLabels(Scene scene)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !scene.IsValid() || !scene.isLoaded)
                return;
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var game in root.GetComponentsInChildren<FishingGame>(true))
                {
                    var fields = new SerializedObject(game);
                    var count = fields.FindProperty("caught").objectReferenceValue as Text;
                    var status = fields.FindProperty("status").objectReferenceValue as Text;
                    var empty = fields.FindProperty("empty").objectReferenceValue as Text;
                    if (!count || !status || !empty || !count.text.StartsWith("Садок"))
                        continue;
                    count.text = "Улов: 0";
                    status.text = string.Empty;
                    empty.text = "Улов пока пуст. Забрось удочку, чтобы поймать первую рыбу.";
                    EditorSceneManager.MarkSceneDirty(scene);
                }
            }
        }
    }
}
