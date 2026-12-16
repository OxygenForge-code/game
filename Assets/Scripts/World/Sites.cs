using UnityEngine;

namespace VerdantHollow
{
    /// <summary>
    /// The broken crossing. Piling stones and logs here raises a dry causeway over the
    /// river; wading is still possible, just cold and slow.
    /// </summary>
    public class RepairSite : MonoBehaviour, IInteractable
    {
        public bool Done;
        public Vector3 RiverCenter;
        public int NeedStone = 6;
        public int NeedLog = 4;

        public bool Available { get { return !Done; } }

        public string Prompt
        {
            get
            {
                if (Done) return string.Empty;
                bool ready = Game.Inv.Has(Items.Stone, NeedStone) && Game.Inv.Has(Items.Log, NeedLog);
                return ready
                    ? "Build the stepping-stone crossing"
                    : "Washed-out crossing - needs " + NeedStone + " stone and " + NeedLog + " logs";
            }
        }

        public void Interact(PlayerInteractor player)
        {
            if (Done) return;
            if (!Game.Inv.Has(Items.Stone, NeedStone) || !Game.Inv.Has(Items.Log, NeedLog))
            {
                Game.Director.Notify("Not enough material. Stone from the riverbed, logs from deadwood.");
                return;
            }

            Game.Inv.Remove(Items.Stone, NeedStone);
            Game.Inv.Remove(Items.Log, NeedLog);
            Done = true;
            BuildCauseway();
            Game.Director.Notify("The causeway holds.");
            if (Game.Sound != null) Game.Sound.PlayPlace();
            if (Game.Quests != null) Game.Quests.CompleteCrossing();
        }

        bool built;

        public void BuildCauseway()
        {
            if (built) return;
            built = true;

            MeshBuilder mb = new MeshBuilder();
            System.Random rnd = new System.Random(17);

            for (int i = 0; i < 13; i++)
            {
                float t = i / 12f;
                float x = Mathf.Lerp(RiverCenter.x - 15f, RiverCenter.x + 15f, t);
                float z = RiverCenter.z + Mathf.Sin(t * Mathf.PI) * 2.5f;
                float y = HeightField.WaterLevel + 0.08f;
                mb.Blob(new Vector3(x, y, z), 0.85f + (float)rnd.NextDouble() * 0.2f, 300 + i, 0.35f,
                    new Color(0.28f, 0.28f, 0.28f), new Color(0.55f, 0.54f, 0.51f), 0.35f, 1);
            }

            GameObject stones = Mats.Make("Causeway", mb.Build("causeway"), Mats.Rock, transform.parent, false);
            stones.transform.position = Vector3.zero;

            BoxCollider deck = stones.AddComponent<BoxCollider>();
            deck.center = new Vector3(RiverCenter.x, HeightField.WaterLevel + 0.1f, RiverCenter.z);
            deck.size = new Vector3(30f, 0.35f, 3.4f);
        }
    }

    /// <summary>The north cairn. Raising the warden's marker here closes the vow.</summary>
    public class MarkerSite : MonoBehaviour, IInteractable
    {
        public bool Done;

        public bool Available { get { return !Done; } }

        public string Prompt
        {
            get
            {
                if (Done) return string.Empty;
                return Game.Inv.Has(Items.Marker, 1)
                    ? "Raise the warden's marker"
                    : "North cairn - the marker is back at camp";
            }
        }

        public void Restore()
        {
            if (Done) return;
            Done = true;
            SpawnSign();
        }

        void SpawnSign()
        {
            MeshBuilder mb = new MeshBuilder();
            Color board = new Color(0.55f, 0.45f, 0.30f);
            Vector3 basePos = Vector3.zero;
            mb.Cylinder(basePos, basePos + Vector3.up * 1.6f, 0.05f, 0.04f, 6, ProcMesh.Wood, false);
            ProcMesh.Plank(mb, basePos + Vector3.up * 1.15f, basePos + Vector3.up * 1.55f, 0.34f, 0.04f, board);

            GameObject sign = Mats.Make("Marker", mb.Build("marker"), Mats.Wood, transform, false);
            sign.transform.localPosition = Vector3.up * 0.4f;
        }

        public void Interact(PlayerInteractor player)
        {
            if (Done) return;
            if (!Game.Inv.Has(Items.Marker, 1))
            {
                Game.Director.Notify("The post is empty. The board is still at camp.");
                return;
            }

            Game.Inv.Remove(Items.Marker, 1);
            Done = true;
            SpawnSign();

            Game.Director.Notify("The marker stands. The north trail is open.");
            if (Game.Sound != null) Game.Sound.PlayPlace();
            if (Game.Quests != null) Game.Quests.CompleteCairn();
        }
    }
}
