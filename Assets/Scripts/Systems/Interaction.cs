using UnityEngine;

namespace VerdantHollow
{
    public interface IInteractable
    {
        string Prompt { get; }
        bool Available { get; }
        void Interact(PlayerInteractor player);
    }

    /// <summary>A one-shot item cache. Used for the warden's marker at camp.</summary>
    public class Pickup : MonoBehaviour, IInteractable
    {
        public string ItemId;
        public int Amount = 1;
        public string Label = "Take";
        public bool Taken;

        public string Prompt
        {
            get { return Taken ? string.Empty : Label + " " + Items.NameOf(ItemId); }
        }

        public bool Available { get { return !Taken; } }

        public void Interact(PlayerInteractor player)
        {
            if (Taken) return;
            if (!Game.Inv.Add(ItemId, Amount))
            {
                Game.Director.Notify("Your pack is full.");
                return;
            }
            Taken = true;
            if (Game.Sound != null) Game.Sound.PlayPickup();
            Game.Director.Notify("Taken: " + Items.NameOf(ItemId));
            gameObject.SetActive(false);
        }
    }
}
