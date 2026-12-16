using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace VerdantHollow.EditorTools
{
    /// <summary>
    /// Editor helpers. The game builds itself at runtime; this just gives you a saved scene
    /// so builds have something to start from.
    /// </summary>
    public static class VerdantTools
    {
        const string ScenePath = "Assets/Scenes/VerdantHollow.unity";

        [MenuItem("Verdant Hollow/Create Playable Scene", false, 1)]
        public static void CreatePlayableScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject root = new GameObject("VerdantHollow");
            root.AddComponent<GameDirector>();

            if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
                AssetDatabase.CreateFolder("Assets", "Scenes");

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildSettings(ScenePath);

            Selection.activeGameObject = root;
            Debug.Log("[Verdant Hollow] Scene created at " + ScenePath + ". Press Play.");
        }

        [MenuItem("Verdant Hollow/Open Playable Scene", false, 2)]
        public static void OpenPlayableScene()
        {
            if (!System.IO.File.Exists(ScenePath))
            {
                CreatePlayableScene();
                return;
            }
            EditorSceneManager.OpenScene(ScenePath);
        }

        [MenuItem("Verdant Hollow/Regenerate World Seed", false, 20)]
        public static void NewSeed()
        {
            Debug.Log("[Verdant Hollow] Edit VerdantHollow.Game.Seed to change the valley.");
        }

        static void AddSceneToBuildSettings(string path)
        {
            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            for (int i = 0; i < scenes.Length; i++)
                if (scenes[i].path == path) return;

            EditorBuildSettingsScene[] next = new EditorBuildSettingsScene[scenes.Length + 1];
            scenes.CopyTo(next, 0);
            next[scenes.Length] = new EditorBuildSettingsScene(path, true);
            EditorBuildSettings.scenes = next;
        }
    }
}
