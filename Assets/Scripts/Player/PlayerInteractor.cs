using UnityEngine;

namespace VerdantHollow
{
    /// <summary>
    /// Look-at interaction, hotbar handling, the torch in your left hand and spear fishing.
    /// </summary>
    public class PlayerInteractor : MonoBehaviour
    {
        public float Reach = 3.4f;
        public IInteractable Target;
        public string Prompt;
        public bool Fishing;
        public float FishTimer;

        PlayerController pc;
        Camera cam;
        GameObject torchGo;
        GameObject spearGo;
        Light torchLight;
        bool torchOn;
        bool waterAhead;
        public float TorchFuel = 1f;

        public bool TorchEquipped { get { return torchGo != null && torchGo.activeSelf; } }

        /// <summary>Radiant warmth the torch gives the body model, 0..1.</summary>
        public float TorchWarmth { get { return torchOn && TorchFuel > 0f ? 0.10f : 0f; } }

        public void Setup(PlayerController controller)
        {
            pc = controller;
            cam = controller.Cam;

            torchGo = Mats.Make("HeldTorch", ProcMesh.Torch(), Mats.Wood, cam.transform, false);
            torchGo.transform.localPosition = new Vector3(0.34f, -0.36f, 0.62f);
            torchGo.transform.localRotation = Quaternion.Euler(20f, 0f, -14f);
            torchGo.SetActive(false);

            torchLight = Go.New("TorchLight", torchGo.transform).AddComponent<Light>();
            torchLight.type = LightType.Point;
            torchLight.range = 13f;
            torchLight.intensity = 2.2f;
            torchLight.color = new Color(1f, 0.66f, 0.34f);
            torchLight.shadows = LightShadows.None;
            torchLight.transform.localPosition = new Vector3(0f, 0.66f, 0f);

            spearGo = Mats.Make("HeldSpear", ProcMesh.Spear(), Mats.Wood, cam.transform, false);
            spearGo.transform.localPosition = new Vector3(0.30f, -0.42f, 0.75f);
            spearGo.transform.localRotation = Quaternion.Euler(58f, 0f, -8f);
            spearGo.SetActive(false);
        }

        void Update()
        {
            if (Game.Paused || Time.deltaTime <= 0f) return;
            if (Game.Vitals != null && Game.Vitals.Dead) return;

            UpdateTarget();
            UpdateHeld();
            HandleHotbar();
            HandleActions();
            BurnTorch();
        }

        void UpdateTarget()
        {
            Target = null;
            Prompt = null;
            if (cam == null) return;

            Ray ray = new Ray(cam.transform.position, cam.transform.forward);
            RaycastHit[] hits = Physics.RaycastAll(ray, Reach, ~0, QueryTriggerInteraction.Collide);

            float solid = float.MaxValue;
            IInteractable best = null;
            float bestDist = float.MaxValue;

            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i].collider.transform.IsChildOf(transform)) continue;
                IInteractable it = hits[i].collider.GetComponentInParent<IInteractable>();
                if (it != null && it.Available)
                {
                    if (hits[i].distance < bestDist)
                    {
                        bestDist = hits[i].distance;
                        best = it;
                    }
                }
                else if (hits[i].distance < solid)
                {
                    solid = hits[i].distance;
                }
            }

            waterAhead = false;
            if (best != null && bestDist <= solid + 0.8f)
            {
                Target = best;
                Prompt = best.Prompt;
                return;
            }

            if (Game.World != null && cam != null)
            {
                Vector3 probe = transform.position + cam.transform.forward * 3.2f;
                float depth = HeightField.WaterLevel - Game.World.Field.SampleHeight(probe.x, probe.z);
                if (depth > 0.30f)
                {
                    waterAhead = true;
                    Prompt = Game.Inv.Count(Items.WaterRaw) >= 2
                        ? "The billy can is already full"
                        : "Fill the billy can with stream water";
                }
            }
        }

        void UpdateHeld()
        {
            ItemDef def = Game.Inv.SelectedDef;
            bool wantTorch = def != null && def.Id == Items.Torch && torchOn;
            if (torchGo != null && torchGo.activeSelf != wantTorch) torchGo.SetActive(wantTorch);
            if (torchLight != null) torchLight.enabled = wantTorch;

            bool wantSpear = def != null && def.Id == Items.Spear;
            if (spearGo != null && spearGo.activeSelf != wantSpear) spearGo.SetActive(wantSpear);
        }

        void HandleHotbar()
        {
            for (int i = 0; i < 9; i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1 + i) && i < Game.Inv.Slots.Count)
                    Game.Inv.Selected = i;
            }

            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scroll) > 0.05f) Game.Inv.Cycle(scroll > 0f ? 1 : -1);
        }

        void HandleActions()
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (Target != null)
                {
                    Target.Interact(this);
                    return;
                }
                if (waterAhead) FillWater();
            }

            if (Input.GetKeyDown(KeyCode.Q)) Game.Vitals.ConsumeSelected();

            if (Input.GetKeyDown(KeyCode.G))
            {
                Slot drop = Game.Inv.SelectedSlot;
                if (drop == null) Game.Director.Notify("Nothing to drop.");
                else
                {
                    Game.Director.Notify("Dropped " + Items.NameOf(drop.Id) + ".");
                    Game.Inv.RemoveFromSlot(Game.Inv.Selected, 1);
                }
            }

            if (Input.GetKeyDown(KeyCode.F))
            {
                ItemDef def = Game.Inv.SelectedDef;
                if (def != null && def.Id == Items.Torch)
                {
                    torchOn = !torchOn;
                    Game.Director.Notify(torchOn ? "Torch lit." : "Torch out.");
                    if (torchOn && Game.Sound != null) Game.Sound.PlayIgnite();
                }
                else Game.Director.Notify("Equip a torch first.");
            }

            if (Input.GetKeyDown(KeyCode.R)) TryFish();

            if (Input.GetKeyDown(KeyCode.Z))
            {
                bool warm = Game.Vitals.FireWarmth > 0.05f;
                bool dry = Game.Vitals.Sheltered;
                if (warm || dry) Game.Director.Sleep();
                else Game.Director.Notify("You would wake up frozen. Get to a fire or under the lean-to.");
            }

            if (Input.GetKeyDown(KeyCode.F5)) SaveSystem.Save();
            if (Input.GetKeyDown(KeyCode.F9)) SaveSystem.Load();

            if (Fishing) UpdateFishing();
        }

        void BurnTorch()
        {
            if (!torchOn || TorchFuel <= 0f) return;
            TorchFuel -= Game.Sky != null ? Game.Sky.DeltaHours : 0f;

            if (torchLight != null)
                torchLight.intensity = 2.2f * Mathf.Clamp01(TorchFuel * 2.2f);

            if (TorchFuel <= 0f)
            {
                TorchFuel = 0f;
                torchOn = false;
                Game.Inv.Remove(Items.Torch, 1);
                Game.Director.Notify("The torch gutters out and falls apart.");
                if (Game.Sound != null) Game.Sound.PlayIgnite();
            }
        }

        void FillWater()
        {
            if (Game.Inv.Count(Items.WaterRaw) >= 2)
            {
                Game.Director.Notify("The billy can is full. Boil it at the fire.");
                return;
            }
            if (!Game.Inv.Add(Items.WaterRaw, 1))
            {
                Game.Director.Notify("Your pack is too heavy.");
                return;
            }
            Game.Director.Notify("Filled: stream water. Boil it before drinking.");
            if (Game.Sound != null) Game.Sound.PlaySplash();
        }

        void TryFish()
        {
            ItemDef def = Game.Inv.SelectedDef;
            if (def == null || def.Id != Items.Spear)
            {
                Game.Director.Notify("You need the fishing spear in hand.");
                return;
            }

            Vector3 probe = transform.position + cam.transform.forward * 4f;
            float depth = HeightField.WaterLevel - Game.World.Field.SampleHeight(probe.x, probe.z);
            if (depth < 0.35f)
            {
                Game.Director.Notify("No water within reach.");
                return;
            }

            Fishing = true;
            FishTimer = 2.6f;
            Game.Director.Notify("You hold still over the current...");
        }

        void UpdateFishing()
        {
            if (pc.Speed > 0.35f)
            {
                Fishing = false;
                Game.Director.Notify("You moved. The trout scattered.");
                return;
            }

            FishTimer -= Time.deltaTime;
            if (FishTimer > 0f) return;

            Fishing = false;
            float chance = 0.58f + (pc.Crouching ? 0.12f : 0f);
            if (Random.value < chance)
            {
                Game.Inv.Add(Items.TroutRaw, 1);
                Game.Director.Notify("A brown trout. Still kicking.");
                if (Game.Sound != null) Game.Sound.PlaySplash();
                if (Game.Quests != null) Game.Quests.LogSpecies("Brown trout");
            }
            else
            {
                Game.Director.Notify("The spear comes up empty.");
                if (Game.Sound != null) Game.Sound.PlaySplash();
            }
        }
    }
}
