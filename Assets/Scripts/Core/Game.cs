using UnityEngine;

namespace VerdantHollow
{
    /// <summary>
    /// Global access point. Everything is created from code, so a plain static registry is
    /// simpler than dragging references around the inspector.
    /// </summary>
    public static class Game
    {
        public const string Title = "Verdant Hollow";
        public const string Subtitle = "The Warden's Vow";
        public const int Seed = 20260614;

        public static GameDirector Director;
        public static Valley World;
        public static PlayerController Player;
        public static PlayerVitals Vitals;
        public static PlayerInteractor Interactor;
        public static Inventory Inv;
        public static Atmosphere Sky;
        public static Hud Hud;
        public static Sound Sound;
        public static Quests Quests;

        public static bool Paused;

        public static void Clear()
        {
            Director = null;
            World = null;
            Player = null;
            Vitals = null;
            Interactor = null;
            Inv = null;
            Sky = null;
            Hud = null;
            Sound = null;
            Quests = null;
            Paused = false;
        }
    }

    /// <summary>Convenience for building hierarchies from code.</summary>
    public static class Go
    {
        public static GameObject New(string name, Transform parent)
        {
            GameObject go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            return go;
        }

        public static Transform NewT(string name, Transform parent)
        {
            return New(name, parent).transform;
        }
    }
}
