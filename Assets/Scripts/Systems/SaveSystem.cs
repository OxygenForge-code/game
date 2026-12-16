using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace VerdantHollow
{
    /// <summary>Plain JSON save next to the player log. The world is regenerated from the seed.</summary>
    public static class SaveSystem
    {
        [Serializable]
        public class Data
        {
            public int seed;
            public float px, py, pz, yaw;
            public float energy, water, coreTemp, fatigue, health, stamina, wetness;
            public float torchFuel;
            public bool shelterBuilt;
            public bool bleeding;
            public float sprain;
            public int smoking;
            public float smokeHours;
            public bool sick;
            public float sicknessHours;
            public float totalHours;
            public int selected;
            public bool signal, crossing, cairn;
            public float fireFuel;
            public bool fireLit;
            public float signalFuel;
            public bool signalLit;
            public List<string> itemIds = new List<string>();
            public List<int> itemCounts = new List<int>();
            public List<float> itemAges = new List<float>();
            public List<bool> itemSpoiled = new List<bool>();
            public List<string> species = new List<string>();
        }

        static string FilePath
        {
            get { return Path.Combine(Application.persistentDataPath, "verdant_hollow_save.json"); }
        }

        public static bool Exists()
        {
            return File.Exists(FilePath);
        }

        public static void Save()
        {
            if (Game.Player == null || Game.Vitals == null || Game.Inv == null) return;

            Data d = new Data();
            d.seed = Game.Seed;
            Vector3 p = Game.Player.transform.position;
            d.px = p.x; d.py = p.y; d.pz = p.z;
            d.yaw = Game.Player.Yaw;

            d.energy = Game.Vitals.Energy;
            d.water = Game.Vitals.Water;
            d.coreTemp = Game.Vitals.CoreTemp;
            d.fatigue = Game.Vitals.Fatigue;
            d.health = Game.Vitals.Health;
            d.stamina = Game.Vitals.Stamina;
            d.wetness = Game.Vitals.Wetness;
            d.sick = Game.Vitals.Sick;
            d.sicknessHours = Game.Vitals.SicknessHours;

            d.totalHours = Game.Sky != null ? Game.Sky.TotalHours : 0f;
            d.selected = Game.Inv.Selected;

            for (int i = 0; i < Game.Inv.Slots.Count; i++)
            {
                d.itemIds.Add(Game.Inv.Slots[i].Id);
                d.itemCounts.Add(Game.Inv.Slots[i].Count);
                d.itemAges.Add(Game.Inv.Slots[i].Age);
                d.itemSpoiled.Add(Game.Inv.Slots[i].Spoiled);
            }

            if (Game.Quests != null)
            {
                d.signal = Game.Quests.SignalDone;
                d.crossing = Game.Quests.CrossingDone;
                d.cairn = Game.Quests.CairnDone;
                d.species.AddRange(Game.Quests.Species);
            }

            if (Game.World != null && Game.World.Fires.Count > 0)
            {
                d.fireFuel = Game.World.Fires[0].Fuel;
                d.fireLit = Game.World.Fires[0].Lit;
            }
            if (Game.Interactor != null) d.torchFuel = Game.Interactor.TorchFuel;
            if (Game.World != null && Game.World.Shelter != null) d.shelterBuilt = Game.World.Shelter.Built;
            if (Game.World != null && Game.World.Camp != null)
            {
                d.smoking = Game.World.Camp.Smoking;
                d.smokeHours = Game.World.Camp.SmokeHours;
            }
            d.bleeding = Game.Vitals.Bleeding;
            d.sprain = Game.Vitals.Sprain;

            if (Game.World != null && Game.World.SignalFire != null)
            {
                d.signalFuel = Game.World.SignalFire.Fuel;
                d.signalLit = Game.World.SignalFire.Lit;
            }

            try
            {
                File.WriteAllText(FilePath, JsonUtility.ToJson(d, true));
                if (Game.Director != null) Game.Director.Notify("Saved to " + FilePath);
            }
            catch (Exception e)
            {
                Debug.LogError("Save failed: " + e.Message);
            }
        }

        public static void Load()
        {
            if (!Exists())
            {
                if (Game.Director != null) Game.Director.Notify("No save found.");
                return;
            }

            try
            {
                Data d = JsonUtility.FromJson<Data>(File.ReadAllText(FilePath));
                if (d == null) return;

                if (Game.Player != null) Game.Player.Teleport(new Vector3(d.px, d.py, d.pz), d.yaw);

                if (Game.Vitals != null)
                {
                    Game.Vitals.Energy = d.energy;
                    Game.Vitals.Water = d.water;
                    Game.Vitals.CoreTemp = d.coreTemp;
                    Game.Vitals.Bleeding = d.bleeding;
                    Game.Vitals.Sprain = d.sprain;
                    Game.Vitals.Fatigue = d.fatigue;
                    Game.Vitals.Health = d.health;
                    Game.Vitals.Stamina = d.stamina;
                    Game.Vitals.Wetness = d.wetness;
                    Game.Vitals.Sick = d.sick;
                    Game.Vitals.SicknessHours = d.sicknessHours;
                    Game.Vitals.Dead = false;
                }

                if (Game.Inv != null)
                {
                    Game.Inv.Slots.Clear();
                    for (int i = 0; i < d.itemIds.Count && i < d.itemCounts.Count; i++)
                    {
                        Game.Inv.Slots.Add(new Slot
                        {
                            Id = d.itemIds[i],
                            Count = d.itemCounts[i],
                            Age = i < d.itemAges.Count ? d.itemAges[i] : 0f,
                            Spoiled = i < d.itemSpoiled.Count && d.itemSpoiled[i]
                        });
                    }
                    Game.Inv.Selected = Mathf.Clamp(d.selected, 0, Mathf.Max(0, Game.Inv.Slots.Count - 1));
                }

                if (Game.Quests != null) Game.Quests.RestoreState(d.species, d.signal, d.crossing, d.cairn);
                if (Game.Sky != null) Game.Sky.SetHours(d.totalHours);

                if (Game.World != null && Game.World.Fires.Count > 0)
                {
                    Game.World.Fires[0].Fuel = d.fireFuel;
                    Game.World.Fires[0].Lit = d.fireLit;
                }
                if (Game.Interactor != null && d.torchFuel > 0f) Game.Interactor.TorchFuel = d.torchFuel;
                if (Game.World != null && Game.World.Shelter != null && d.shelterBuilt)
                {
                    Game.World.Shelter.Built = true;
                    Game.World.Shelter.Setup();
                }
                if (Game.World != null && Game.World.Camp != null)
                {
                    Game.World.Camp.Smoking = d.smoking;
                    Game.World.Camp.SmokeHours = d.smokeHours;
                }

                if (Game.World != null && Game.World.SignalFire != null)
                {
                    Game.World.SignalFire.Fuel = d.signalFuel;
                    Game.World.SignalFire.Lit = d.signalLit;
                }
                if (Game.World != null)
                {
                    if (d.crossing && Game.World.Crossing != null)
                    {
                        Game.World.Crossing.Done = true;
                        Game.World.Crossing.BuildCauseway();
                    }
                    if (d.cairn && Game.World.Cairn != null) Game.World.Cairn.Restore();
                }

                if (Game.Director != null) Game.Director.Notify("Save loaded.");
            }
            catch (Exception e)
            {
                Debug.LogError("Load failed: " + e.Message);
            }
        }
    }
}
