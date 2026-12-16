using UnityEngine;

namespace VerdantHollow
{
    /// <summary>
    /// A gatherable plant, mushroom or loose material. Harvested plants hide themselves and
    /// grow back after their own regrowth time, so the valley refills if you stay a while.
    /// </summary>
    public class Forageable : MonoBehaviour, IInteractable
    {
        public string ItemId;
        public int Amount = 1;
        public string Species;
        public string Verb = "Gather";
        public float RegrowHours = 48f;
        public float HarvestedAt = -100000f;

        Renderer[] renderers;
        Collider body;

        public void Setup(string itemId, int amount, string species, string verb, float regrow)
        {
            ItemId = itemId;
            Amount = amount;
            Species = species;
            Verb = verb;
            RegrowHours = regrow;
            renderers = GetComponentsInChildren<Renderer>();
            body = GetComponent<Collider>();
        }

        bool Harvested
        {
            get { return Game.Sky != null && Game.Sky.TotalHours - HarvestedAt < RegrowHours; }
        }

        public bool Available { get { return !Harvested; } }

        public string Prompt
        {
            get
            {
                if (Harvested) return string.Empty;
                if (string.IsNullOrEmpty(ItemId)) return "Examine " + Species;
                return Verb + " " + Items.NameOf(ItemId);
            }
        }

        void Update()
        {
            if (renderers == null) renderers = GetComponentsInChildren<Renderer>();
            bool show = !Harvested;
            for (int i = 0; i < renderers.Length; i++)
                if (renderers[i].enabled != show) renderers[i].enabled = show;
            if (body != null && body.enabled != show) body.enabled = show;
        }

        public void Interact(PlayerInteractor player)
        {
            if (Harvested) return;

            if (!string.IsNullOrEmpty(Species) && Game.Quests != null)
                Game.Quests.LogSpecies(Species);

            if (!string.IsNullOrEmpty(ItemId))
            {
                if (!Game.Inv.Add(ItemId, Amount))
                {
                    Game.Director.Notify("Your pack is too heavy for that.");
                    return;
                }
                Game.Director.Notify("+" + Amount + " " + Items.NameOf(ItemId));
                if (Game.Sound != null) Game.Sound.PlayPickup();
            }
            else
            {
                Game.Director.Notify("Noted in the journal: " + Species);
            }

            HarvestedAt = Game.Sky != null ? Game.Sky.TotalHours : 0f;
        }
    }
}
