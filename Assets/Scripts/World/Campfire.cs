using UnityEngine;

namespace VerdantHollow
{
    /// <summary>
    /// A real fire: it needs tinder and a spark, eats firewood, dies down in the rain and
    /// keeps you warm inside a small radius.
    /// </summary>
    public class Campfire : MonoBehaviour, IInteractable
    {
        public float Fuel;
        public bool Lit;
        public bool Signal;
        public float WarmthRadius = 4.5f;
        public int Smoking;
        public float SmokeHours;
        public const float SmokeTime = 3f;

        Light glow;
        GameObject flame;
        float flickerSeed;

        public void Setup(bool signal)
        {
            Signal = signal;
            flickerSeed = Random.value * 10f;

            glow = gameObject.AddComponent<Light>();
            glow.type = LightType.Point;
            glow.color = new Color(1f, 0.62f, 0.28f);
            glow.range = 14f;
            glow.intensity = 0f;
            glow.shadows = LightShadows.None;

            flame = Mats.Make("Flame", BuildFlameMesh(), Mats.Flame, transform, false);
            flame.transform.localPosition = Vector3.up * 0.12f;
            flame.SetActive(false);

            if (Game.World != null) Game.World.Fires.Add(this);
        }

        public bool Available { get { return true; } }

        public string Prompt
        {
            get
            {
                if (!Lit)
                {
                    bool ready = Game.Inv.Has(Items.Tinder, 1) && Game.Inv.Has(Items.Flint, 1);
                    return ready ? "Light the fire" : "Fire laid - needs tinder and flint";
                }
                if (Smoking > 0)
                    return "Smoking " + Smoking + " trout (" + Mathf.Max(1, Mathf.RoundToInt(SmokeTime - SmokeHours)) + " h left)";
                if (Game.Inv.Count(Items.TroutRaw) >= 2) return "Hang 2 trout to smoke (3 h)";
                if (Game.Inv.Has(Items.TroutRaw, 1)) return "Cook the trout";
                if (Game.Inv.Has(Items.WaterRaw, 1)) return "Boil stream water";
                if (Game.Inv.Has(Items.Log, 1)) return "Add firewood";
                return "Warm your hands";
            }
        }

        public void Interact(PlayerInteractor player)
        {
            if (!Lit)
            {
                if (!Game.Inv.Has(Items.Tinder, 1) || !Game.Inv.Has(Items.Flint, 1))
                {
                    Game.Director.Notify("You need dry tinder and a flint shard.");
                    return;
                }

                float wet = Game.Sky != null ? Game.Sky.Wetness : 0f;
                if (Random.value < 0.10f + wet * 0.6f)
                {
                    Game.Inv.Remove(Items.Tinder, 1);
                    Game.Director.Notify("The tinder is damp. It smoulders out.");
                    return;
                }

                Game.Inv.Remove(Items.Tinder, 1);
                Lit = true;
                Fuel = Mathf.Max(Fuel, 0.4f);
                Game.Director.Notify("The fire takes.");
                if (Game.Sound != null) Game.Sound.PlayIgnite();
                if (Signal && Game.Quests != null) Game.Quests.CompleteSignal();
                return;
            }

            if (Smoking == 0 && Game.Inv.Count(Items.TroutRaw) >= 2)
            {
                Game.Inv.Remove(Items.TroutRaw, 2);
                Smoking = 2;
                SmokeHours = 0f;
                Game.Director.Notify("You hang two trout in the smoke. Three hours, cool fire.");
                return;
            }

            if (Game.Inv.Has(Items.TroutRaw, 1))
            {
                Game.Inv.Remove(Items.TroutRaw, 1);
                Game.Inv.Add(Items.TroutCooked, 1);
                Game.Director.Notify("The trout chars over the embers.");
                return;
            }

            if (Game.Inv.Has(Items.WaterRaw, 1))
            {
                Game.Inv.Remove(Items.WaterRaw, 1);
                Game.Inv.Add(Items.WaterBoiled, 1);
                Game.Director.Notify("The water rolls for a minute. Safe now.");
                return;
            }

            if (Game.Inv.Has(Items.Log, 1))
            {
                Game.Inv.Remove(Items.Log, 1);
                Fuel += Items.Get(Items.Log).Fuel;
                Game.Director.Notify("You feed the fire.");
                return;
            }

            Game.Director.Notify("You hold your hands to the heat.");
        }

        void Update()
        {
            if (Lit)
            {
                float hours = Game.Sky != null ? Game.Sky.DeltaHours : 0f;
                bool sheltered = Game.World != null && Game.World.Shelter != null
                                 && Game.World.Shelter.Covers(transform.position);
                float rain = Game.Sky != null ? Game.Sky.RainIntensity : 0f;
                float burn = hours * (sheltered ? 1f : 1f + rain * 2.5f);

                Fuel -= burn;
                if (Fuel <= 0f)
                {
                    Fuel = 0f;
                    Lit = false;
                }

                if (Smoking > 0 && hours > 0f)
                {
                    SmokeHours += hours;
                    if (SmokeHours >= SmokeTime)
                    {
                        Game.Inv.Add(Items.TroutSmoked, Smoking);
                        Game.Director.Notify("Smoked trout. It will keep for days.");
                        Smoking = 0;
                        SmokeHours = 0f;
                    }
                }
            }

            if (flame != null && flame.activeSelf != Lit) flame.SetActive(Lit);

            if (glow != null)
            {
                float target = Lit ? 2.1f + Mathf.Sin(Time.time * 9f + flickerSeed) * 0.18f
                                   + Mathf.Sin(Time.time * 23f + flickerSeed) * 0.07f : 0f;
                glow.intensity = Mathf.Lerp(glow.intensity, target, Time.deltaTime * 4f);
            }
        }

        public float WarmthAt(Vector3 p)
        {
            if (!Lit) return 0f;
            float d = Vector3.Distance(p, transform.position);
            return Mathf.Clamp01(1f - d / WarmthRadius);
        }

        static Mesh BuildFlameMesh()
        {
            MeshBuilder mb = new MeshBuilder();
            Color hot = new Color(1f, 0.72f, 0.28f, 0.85f);
            Color cool = new Color(0.85f, 0.22f, 0.05f, 0f);

            for (int i = 0; i < 4; i++)
            {
                float a = i * Mathf.PI * 0.25f;
                Vector3 dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                Vector3 side = Vector3.Cross(Vector3.up, dir) * 0.16f;
                Vector3 tip = Vector3.up * 0.62f + dir * 0.05f;
                Vector3 b0 = -side, b1 = side;

                mb.TriC(b0, b1, tip + side * 0.25f, Vector3.up, Vector3.up, Vector3.up, hot, hot, cool,
                    new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f));
                mb.TriC(b0, tip + side * 0.25f, tip - side * 0.25f, Vector3.up, Vector3.up, Vector3.up, hot, cool, cool,
                    new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0f, 1f));
            }
            return mb.Build("flame");
        }
    }
}
