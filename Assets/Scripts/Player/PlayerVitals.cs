using UnityEngine;

namespace VerdantHollow
{
    /// <summary>
    /// A body, modelled in the units a body actually uses:
    /// energy in kilocalories, water in litres, and a core temperature in Celsius.
    ///
    /// Metabolism is 71 kcal/h at rest plus activity. Heat is a balance of air temperature,
    /// wind chill, evaporative loss through wet clothing, conduction when wading, and
    /// radiant gain from fire and sun. Below 36 C you shiver (which burns more energy);
    /// below 35 C you are hypothermic; below 33 C it starts to kill you.
    /// </summary>
    public class PlayerVitals : MonoBehaviour
    {
        public const float EnergyMax = 2600f;
        public const float WaterMax = 2.6f;

        public float Energy = 2100f;
        public float Water = 2.2f;
        public float CoreTemp = 37f;
        public float Fatigue = 92f;
        public float Health = 100f;
        public float Stamina = 100f;
        public float Wetness;
        public bool Sick;
        public float SicknessHours;
        public bool Dead;
        public bool Bleeding;
        public float Sprain;          // game hours left with a bad ankle
        public bool Sheltered;

        public float FireWarmth;
        public float TorchWarmth;
        public float Shivering;
        public float Cold;
        public float Heat;
        public float MetabolicRate = 71f;
        public float EffectiveTemp = 18f;

        public float Energy01 { get { return Mathf.Clamp01(Energy / EnergyMax); } }
        public float Water01 { get { return Mathf.Clamp01(Water / WaterMax); } }

        public string Condition
        {
            get
            {
                if (CoreTemp < 33f) return "SEVERE HYPOTHERMIA";
                if (CoreTemp < 35f) return "HYPOTHERMIA";
                if (CoreTemp < 36.2f) return "COLD";
                if (CoreTemp > 39.5f) return "HEAT STROKE";
                if (CoreTemp > 38.2f) return "HEAT EXHAUSTION";
                if (Bleeding) return "BLEEDING";
                if (Sprain > 0f) return "SPRAINED ANKLE";
                if (Sick) return "FEVER";
                if (Energy <= 0f) return "STARVING";
                if (Water <= 0.15f) return "DEHYDRATED";
                if (Fatigue < 15f) return "EXHAUSTED";
                return string.Empty;
            }
        }

        public float SpeedFactor
        {
            get
            {
                float f = 1f - Game.Inv.Load * 0.22f;
                f *= Mathf.Lerp(1f, 0.60f, Cold);
                f *= Mathf.Lerp(1f, 0.86f, Heat);
                if (Energy < 500f) f *= 0.94f;
                if (Energy <= 0f) f *= 0.82f;
                if (Fatigue < 20f) f *= 0.86f;
                if (Water <= 0f) f *= 0.88f;
                if (Sick) f *= 0.93f;
                if (Sprain > 0f) f *= 0.78f;
                return Mathf.Clamp(f, 0.28f, 1f);
            }
        }

        public float StaminaRegen
        {
            get
            {
                float r = 4.2f;
                r *= Mathf.Lerp(1f, 0.25f, Cold);
                r *= Mathf.Lerp(1f, 0.60f, Heat);
                if (Fatigue < 25f) r *= 0.6f;
                if (Energy < 400f) r *= 0.7f;
                if (Water < 0.4f) r *= 0.8f;
                if (Sprain > 0f) r *= 0.85f;
                return r;
            }
        }

        void Update()
        {
            if (Game.Paused || Time.deltaTime <= 0f) return;

            float h = Game.Sky != null ? Game.Sky.DeltaHours : 0f;
            float dt = Time.deltaTime;
            if (h <= 0f) return;

            float speed = Game.Player != null ? Game.Player.Speed : 0f;
            bool wading = Game.Player != null && Game.Player.Wading;

            // ---- metabolism -------------------------------------------------
            Shivering = Mathf.Clamp01((36.2f - CoreTemp) / 1.8f);
            float activity = 20f;
            if (speed > 2.6f) activity = 600f;
            else if (speed > 1.0f) activity = 150f;
            if (wading) activity += 250f;
            activity += Shivering * 260f;

            MetabolicRate = 71f + activity;
            Energy = Mathf.Max(0f, Energy - MetabolicRate * h);

            // ---- water loss -------------------------------------------------
            float air = Game.Sky != null ? Game.Sky.Temperature : 15f;
            float sweat = 55f
                        + (speed > 2.6f ? 450f : (speed > 1f ? 140f : 0f))
                        + (wading ? 120f : 0f)
                        + Mathf.Max(0f, air - 18f) * 32f
                        + (Sick ? 280f : 0f)
                        + Shivering * 60f;
            Water = Mathf.Max(0f, Water - sweat * 0.001f * h);

            // ---- heat sources -----------------------------------------------
            FireWarmth = 0f;
            if (Game.World != null)
            {
                for (int i = 0; i < Game.World.Fires.Count; i++)
                    FireWarmth = Mathf.Max(FireWarmth, Game.World.Fires[i].WarmthAt(transform.position));
            }
            TorchWarmth = Game.Interactor != null ? Game.Interactor.TorchWarmth : 0f;

            // ---- shelter ----------------------------------------------------
            Sheltered = Game.World != null && Game.World.Shelter != null
                        && Game.World.Shelter.Covers(transform.position);

            // ---- wetness ----------------------------------------------------
            if (Game.Sky != null)
            {
                float rainGain = Game.Sky.RainIntensity * 0.020f * (Sheltered ? 0.15f : 1f);
                Wetness += (rainGain - 0.008f) * dt;
                if (wading) Wetness += 0.05f * dt;
                Wetness -= (FireWarmth * 0.06f + TorchWarmth * 0.02f) * dt;
                Wetness = Mathf.Clamp01(Wetness);
            }

            // ---- core temperature -------------------------------------------
            if (Game.Sky != null)
            {
                float sun = Mathf.Clamp01(Game.Sky.SunElevation / 40f);
                // working muscles are a furnace: walking is worth a few degrees,
                // standing still is worth nothing
                float exertion = speed > 2.6f ? 6f : (speed > 1f ? 3.5f : 0f);

                float windChill = Game.Sky.Wind * 2.6f * (Sheltered ? 0.35f : 1f);

                float effective = air
                                - windChill
                                - Wetness * 7f
                                - (wading ? 12f : 0f)
                                + FireWarmth * 16f
                                + TorchWarmth * 5f
                                + sun * 2.5f
                                + exertion;
                EffectiveTemp = effective;

                float target = 37f;
                if (effective < 13f) target = 37f - (13f - effective) * 0.14f;
                else if (effective > 28f) target = 37f + (effective - 28f) * 0.10f;
                target = Mathf.Clamp(target, 29f, 41f);

                CoreTemp = Mathf.MoveTowards(CoreTemp, target, 0.32f * h);
            }

            Cold = Mathf.Clamp01((36.2f - CoreTemp) / 2.2f);
            Heat = Mathf.Clamp01((CoreTemp - 38.2f) / 2f);

            // ---- fatigue and sickness ---------------------------------------
            Fatigue = Mathf.Clamp(Fatigue - 2.5f * h, 0f, 100f);
            if (Sprain > 0f) Sprain = Mathf.Max(0f, Sprain - h);
            if (Sick)
            {
                SicknessHours -= h;
                if (SicknessHours <= 0f)
                {
                    Sick = false;
                    if (Game.Director != null) Game.Director.Notify("The fever has passed.");
                }
            }

            // ---- food spoilage ----------------------------------------------
            if (Game.Inv != null) Game.Inv.Tick(h, air);

            // ---- health -----------------------------------------------------
            float drain = 0f;
            if (Energy <= 0f) drain += 0.45f;
            if (Water <= 0f) drain += 1.5f;
            if (CoreTemp < 33f) drain += (33f - CoreTemp) * 1.4f;
            if (CoreTemp > 40f) drain += (CoreTemp - 40f) * 2f;
            if (Sick) drain += 0.9f;
            if (Bleeding) drain += 0.8f;

            if (drain > 0f)
            {
                Health = Mathf.Clamp(Health - drain * h, 0f, 100f);
            }
            else if (Energy > 900f && Water > 1.2f && CoreTemp > 36.2f && CoreTemp < 38f)
            {
                Health = Mathf.Clamp(Health + 0.9f * h, 0f, 100f);
            }

            if (Health <= 0f && !Dead)
            {
                Dead = true;
                if (Game.Director != null) Game.Director.OnDeath(CauseOfDeath());
            }
        }

        string CauseOfDeath()
        {
            if (CoreTemp < 33f) return "Hypothermia";
            if (CoreTemp > 40f) return "Heat stroke";
            if (Water <= 0.05f) return "Dehydration";
            if (Energy <= 0f) return "Starvation";
            if (Sick) return "Fever";
            return "Exhaustion";
        }

        /// <summary>Eat or drink whatever is in the selected slot.</summary>
        public void ConsumeSelected()
        {
            Slot slot = Game.Inv.SelectedSlot;
            if (slot == null)
            {
                Game.Director.Notify("Nothing in hand.");
                return;
            }

            ItemDef def = Items.Get(slot.Id);
            if (def == null || !def.Consumable)
            {
                Game.Director.Notify("You cannot eat that.");
                return;
            }

            bool spoiled = slot.Spoiled;
            Game.Inv.RemoveFromSlot(Game.Inv.Selected, 1);

            if (def.Kind == ItemKind.Medicine)
            {
                Health = Mathf.Clamp(Health + def.Heal, 0f, 100f);
                bool treated = false;

                if (Bleeding)
                {
                    Bleeding = false;
                    treated = true;
                    Game.Director.Notify("You bind the wound. The bleeding stops.");
                }
                if (Sick)
                {
                    Sick = false;
                    SicknessHours = 0f;
                    treated = true;
                    Game.Director.Notify("The poultice eases the sickness.");
                }
                if (!treated) Game.Director.Notify("Nothing left to treat.");
                return;
            }

            float kcal = def.Kcal * (spoiled ? 0.4f : 1f);
            Energy = Mathf.Min(Energy + kcal, EnergyMax);
            Water = Mathf.Min(Water + def.Litres, WaterMax);
            Health = Mathf.Clamp(Health + def.Heal, 0f, 100f);

            if (def.Kind == ItemKind.Drink)
                Game.Director.Notify("You drink " + def.Litres.ToString("0.00") + " L.");
            else
                Game.Director.Notify("You eat the " + def.Name.ToLower() + ". +" + Mathf.RoundToInt(kcal) + " kcal");

            if (spoiled) Game.Director.Notify("It has turned. That was a mistake.");

            float risk = Mathf.Min(0.9f, def.Risk + (spoiled ? 0.55f : 0f));
            if (risk > 0f && Random.value < risk)
            {
                Sick = true;
                SicknessHours = 20f + Random.value * 16f;
                Game.Director.Notify("Your stomach turns.");
            }
        }

        /// <summary>A fall of more than three metres hurts; past four and a half it sprains.</summary>
        public void Injure(float drop)
        {
            if (drop < 3.4f) return;

            Damage((drop - 3.4f) * 7f, "A fall");

            if (drop > 4.5f)
            {
                Sprain = 10f + Random.value * 6f;
                Game.Director.Notify("Your ankle rolls under you. Walking will hurt for a while.");
            }
            if (drop > 7f)
            {
                Bleeding = true;
                Game.Director.Notify("You are bleeding. Bind it with a moss poultice.");
            }
        }

        public void Damage(float amount, string cause)
        {
            Health = Mathf.Clamp(Health - amount, 0f, 100f);
            if (Health <= 0f && !Dead)
            {
                Dead = true;
                if (Game.Director != null) Game.Director.OnDeath(cause);
            }
        }

        /// <summary>
        /// Sleep quality depends on the hour, on being warm and dry, and on the fire.
        /// Sleeping through the day is worth much less than a night's rest.
        /// </summary>
        public void Sleep(float hours)
        {
            float quality = 1f;
            if (Game.Sky != null && Game.Sky.Hour > 7f && Game.Sky.Hour < 19f) quality *= 0.55f;
            if (CoreTemp < 36f) quality *= 0.7f;
            if (Wetness > 0.5f) quality *= 0.8f;
            if (FireWarmth > 0.2f) quality = Mathf.Min(1f, quality * 1.15f);
            if (Sheltered) quality = Mathf.Min(1f, quality * 1.05f);

            Fatigue = Mathf.Clamp(Fatigue + 13f * hours * quality, 0f, 100f);
            Energy = Mathf.Max(0f, Energy - 60f * hours);
            Water = Mathf.Max(0f, Water - 0.05f * hours);
            Health = Mathf.Clamp(Health + 2.2f * hours * quality, 0f, 100f);
            Wetness *= 0.55f;

            if (FireWarmth > 0.05f)
                CoreTemp = Mathf.MoveTowards(CoreTemp, 37f, 0.25f * hours);

            if (Game.Sky != null) Game.Sky.SleepHours(hours);
        }

        public void Reset()
        {
            Energy = 2100f;
            Water = 2.2f;
            CoreTemp = 37f;
            Fatigue = 92f;
            Health = 100f;
            Stamina = 100f;
            Wetness = 0f;
            Sick = false;
            SicknessHours = 0f;
            Dead = false;
            Shivering = 0f;
            Cold = 0f;
            Heat = 0f;
            Bleeding = false;
            Sprain = 0f;
        }
    }
}
