using UnityEngine;

namespace VerdantHollow
{
    /// <summary>
    /// Press Play in any scene and the valley builds itself. There is no authored scene
    /// content to lose, and nothing to drag into the inspector.
    /// </summary>
    public static class GameBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AutoBoot()
        {
            if (Object.FindObjectOfType<GameDirector>() != null) return;
            Launch(Game.Seed);
        }

        public static GameDirector Launch(int seed)
        {
            GameObject root = new GameObject("VerdantHollow");
            GameDirector director = root.AddComponent<GameDirector>();
            director.Boot(seed);
            return director;
        }
    }
}
