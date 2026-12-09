using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SeaFishing
{
    internal static class BuildFishingScene
    {
        private const string Folder = "Assets/SeaFishing";
        private const string ScenePath = Folder + "/Scenes/SeaFishingCanvas.unity";

        [MenuItem("Tools/Sea Fishing/Build or Open Scene")]
        private static void BuildOrOpen()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
            {
                Debug.LogError($"Сцена отсутствует: {ScenePath}");
                return;
            }
            else
            {
                EditorSceneManager.OpenScene(ScenePath);
            }

            var buildScene = new EditorBuildSettingsScene(ScenePath, true);
            EditorBuildSettings.scenes = new[] { buildScene }
                .Concat(EditorBuildSettings.scenes.Where(scene => scene.path != ScenePath))
                .ToArray();
            Debug.Log("Сцена «Морская рыбалка» готова. Нажмите Play.");
        }

        [MenuItem("Tools/Sea Fishing/Build or Open Scene", true)]
        private static bool CanBuildOrOpen()
        {
            return !EditorApplication.isPlayingOrWillChangePlaymode;
        }
    }
}
