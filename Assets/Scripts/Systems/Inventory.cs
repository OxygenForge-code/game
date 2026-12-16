using System;
using System.Collections.Generic;
using UnityEngine;

namespace VerdantHollow
{
    [Serializable]
    public class Slot
    {
        public string Id;
        public int Count;
        public float Age;
        public bool Spoiled;
    }

    /// <summary>
    /// Weight-limited pack. Each stack carries its own age, so the trout you caught this
    /// morning is not the same object as yesterday's. Carrying too much slows you down.
    /// </summary>
    public class Inventory
    {
        public readonly List<Slot> Slots = new List<Slot>();
        public int MaxSlots = 12;
        public float MaxWeight = 24f;
        public int Selected;

        public float Weight
        {
            get
            {
                float w = 0f;
                for (int i = 0; i < Slots.Count; i++)
                {
                    ItemDef d = Items.Get(Slots[i].Id);
                    if (d != null) w += d.Weight * Slots[i].Count;
                }
                return w;
            }
        }

        public float Load
        {
            get { return Mathf.Clamp01(Weight / MaxWeight); }
        }

        public Slot SelectedSlot
        {
            get { return Selected >= 0 && Selected < Slots.Count ? Slots[Selected] : null; }
        }

        public ItemDef SelectedDef
        {
            get { Slot s = SelectedSlot; return s == null ? null : Items.Get(s.Id); }
        }

        public int Count(string id)
        {
            int total = 0;
            for (int i = 0; i < Slots.Count; i++)
                if (Slots[i].Id == id) total += Slots[i].Count;
            return total;
        }

        public bool Add(string id, int n)
        {
            ItemDef def = Items.Get(id);
            if (def == null || n <= 0) return false;
            if (Weight + def.Weight * n > MaxWeight + 0.001f) return false;

            int left = n;
            for (int i = 0; i < Slots.Count && left > 0; i++)
            {
                if (Slots[i].Id != id) continue;
                int room = def.Stack - Slots[i].Count;
                if (room <= 0) continue;
                int take = Mathf.Min(room, left);
                Slots[i].Count += take;
                if (!Slots[i].Spoiled) Slots[i].Age = 0f;
                left -= take;
            }

            while (left > 0)
            {
                if (Slots.Count >= MaxSlots) return false;
                int take = Mathf.Min(def.Stack, left);
                Slots.Add(new Slot { Id = id, Count = take, Age = 0f });
                left -= take;
            }
            return true;
        }

        public bool Remove(string id, int n)
        {
            if (Count(id) < n) return false;
            int left = n;
            for (int i = Slots.Count - 1; i >= 0 && left > 0; i--)
            {
                if (Slots[i].Id != id) continue;
                int take = Mathf.Min(Slots[i].Count, left);
                Slots[i].Count -= take;
                left -= take;
                if (Slots[i].Count <= 0) Slots.RemoveAt(i);
            }
            if (Selected >= Slots.Count) Selected = Mathf.Max(0, Slots.Count - 1);
            return true;
        }

        public bool RemoveFromSlot(int index, int n)
        {
            if (index < 0 || index >= Slots.Count) return false;
            Slots[index].Count -= n;
            if (Slots[index].Count <= 0) Slots.RemoveAt(index);
            if (Selected >= Slots.Count) Selected = Mathf.Max(0, Slots.Count - 1);
            return true;
        }

        public bool RemoveSelected(int n)
        {
            return RemoveFromSlot(Selected, n);
        }

        public void Cycle(int dir)
        {
            if (Slots.Count == 0) { Selected = 0; return; }
            Selected = (Selected + dir + Slots.Count) % Slots.Count;
        }

        public bool Has(string id, int n)
        {
            return Count(id) >= n;
        }

        /// <summary>Age every stack. Called once per game hour from the vitals tick.</summary>
        public void Tick(float gameHours, float temperature)
        {
            if (gameHours <= 0f) return;
            float rate = Mathf.Lerp(0.55f, 1.7f, Mathf.Clamp01((temperature - 2f) / 26f));

            for (int i = 0; i < Slots.Count; i++)
            {
                ItemDef def = Items.Get(Slots[i].Id);
                if (def == null || !def.Perishes || Slots[i].Spoiled) continue;
                Slots[i].Age += gameHours * rate;
                if (Slots[i].Age > def.ShelfLife) Slots[i].Spoiled = true;
            }
        }

        public int SpoiledCount()
        {
            int n = 0;
            for (int i = 0; i < Slots.Count; i++) if (Slots[i].Spoiled) n++;
            return n;
        }

        public static bool CanCraft(Recipe r)
        {
            Inventory inv = Game.Inv;
            if (inv == null) return false;
            for (int i = 0; i < r.Need.Length; i++)
                if (inv.Count(r.Need[i]) < r.Amount[i]) return false;
            return true;
        }

        public static bool Craft(Recipe r)
        {
            Inventory inv = Game.Inv;
            if (inv == null || !CanCraft(r)) return false;
            for (int i = 0; i < r.Need.Length; i++) inv.Remove(r.Need[i], r.Amount[i]);
            inv.Add(r.Result, r.Count);
            if (Game.Director != null) Game.Director.Notify("Crafted: " + Items.NameOf(r.Result));
            if (Game.Sound != null) Game.Sound.PlayCraft();
            return true;
        }
    }
}
