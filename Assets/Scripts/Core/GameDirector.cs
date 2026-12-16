using UnityEngine;

namespace VerdantHollow
{
    /// <summary>
    /// Boots the game, owns the player, and handles death, sleep and the ending.
    /// </summary>
    public class GameDirector : MonoBehaviour
    {
        public string LastCause = "";

        public void Boot(int seed)
        {
            Game.Clear();
            Game.Director = this;
            Application.targetFrameRate = 90;

            Game.World = WorldBuilder.Build(seed);

            GameObject playerGo = new GameObject("Player");
            playerGo.transform.position = Game.World.Spawn;
            playerGo.AddComponent<CharacterController>();
            PlayerController pc = playerGo.AddComponent<PlayerController>();
            pc.Setup(Game.World.Spawn, 20f);
            Game.Player = pc;
            Game.Vitals = playerGo.AddComponent<PlayerVitals>();
            Game.Interactor = playerGo.AddComponent<PlayerInteractor>();
            Game.Interactor.Setup(pc);

            Game.Inv = new Inventory();
            Game.Inv.Add(Items.Flint, 1);
            Game.Inv.Add(Items.Tinder, 2);
            Game.Inv.Add(Items.Bark, 2);
            Game.Inv.Add(Items.Stick, 2);

            GameObject skyGo = new GameObject("Atmosphere");
            Game.Sky = skyGo.AddComponent<Atmosphere>();
            Game.Sky.Setup(seed);

            Game.Sound = gameObject.AddComponent<Sound>();
            Game.Sound.Setup();

            Game.Quests = gameObject.AddComponent<Quests>();

            Game.Hud = gameObject.AddComponent<Hud>();
            Game.Hud.Setup();

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            Notify("You wake at camp. The vow is unfinished.");
        }

        public void Notify(string message)
        {
            if (Game.Hud != null) Game.Hud.Notify(message);
            else Debug.Log("[Verdant] " + message);
        }

        public void OnDeath(string cause)
        {
            LastCause = cause;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Notify("You collapse. " + cause + ".");
        }

        public void OnVowKept()
        {
            Notify("The vow is kept.");
            if (Game.Sound != null) Game.Sound.PlayPlace();
        }

        public void Sleep()
        {
            if (Game.Vitals == null) return;
            Game.Vitals.Sleep(7f);
            Notify("You sleep by the fire until the light comes back.");
        }

        public void Respawn()
        {
            if (Game.World == null || Game.Player == null) return;

            Game.Player.Teleport(Game.World.Spawn, 20f);
            Game.Vitals.Reset();
            Game.Vitals.Health = 55f;
            Game.Vitals.CoreTemp = 36.4f;
            Game.Vitals.Energy = 900f;
            Game.Vitals.Water = 1.2f;
            Game.Vitals.Fatigue = 60f;
            Game.Vitals.Dead = false;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Notify("You come to at camp. Everything hurts.");
        }

        void Update()
        {
            if (Game.Vitals == null) return;
            if (Game.Vitals.Dead && Input.GetKeyDown(KeyCode.R)) Respawn();
        }
    }
}
