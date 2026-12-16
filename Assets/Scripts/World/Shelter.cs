using UnityEngine;

namespace VerdantHollow
{
    /// <summary>
    /// The old warden's lean-to frame, a few paces from the fire ring. Rebuilding it costs
    /// six sticks, four bark strips and two logs, and pays for itself the first wet night:
    /// under the roof, rain barely wets you, the wind stops cutting, and you can sleep
    /// without a fire.
    /// </summary>
    public class Shelter : MonoBehaviour, IInteractable
    {
        public bool Built;
        public int NeedStick = 6;
        public int NeedBark = 4;
        public int NeedLog = 2;
        public float Radius = 2.7f;

        public bool Available { get { return !Built; } }

        public string Prompt
        {
            get
            {
                if (Built) return string.Empty;
                bool ready = Game.Inv.Has(Items.Stick, NeedStick)
                          && Game.Inv.Has(Items.Bark, NeedBark)
                          && Game.Inv.Has(Items.Log, NeedLog);
                return ready
                    ? "Rebuild the lean-to"
                    : "Old lean-to frame - needs " + NeedStick + " sticks, " + NeedBark + " bark, " + NeedLog + " logs";
            }
        }

        public void Setup()
        {
            MeshBuilder frame = new MeshBuilder();
            Color pole = new Color(0.44f, 0.34f, 0.24f);

            Vector3 backLeft = new Vector3(-1.7f, 0f, 1.5f);
            Vector3 backRight = new Vector3(1.7f, 0f, 1.5f);
            Vector3 frontLeft = new Vector3(-1.7f, 0f, -1.4f);
            Vector3 frontRight = new Vector3(1.7f, 0f, -1.4f);

            frame.Cylinder(backLeft, backLeft + Vector3.up * 1.85f, 0.055f, 0.05f, 6, pole, false);
            frame.Cylinder(backRight, backRight + Vector3.up * 1.85f, 0.055f, 0.05f, 6, pole, false);
            frame.Cylinder(frontLeft, frontLeft + Vector3.up * 0.95f, 0.055f, 0.05f, 6, pole, false);
            frame.Cylinder(frontRight, frontRight + Vector3.up * 0.95f, 0.055f, 0.05f, 6, pole, false);

            Mats.Make("ShelterFrame", frame.Build("shelter_frame"), Mats.Wood, transform, false);

            if (Built) BuildRoof();
        }

        void BuildRoof()
        {
            MeshBuilder roof = new MeshBuilder();
            Color bark = new Color(0.40f, 0.31f, 0.22f);

            for (int i = 0; i < 7; i++)
            {
                float x = -1.55f + i * 0.52f;
                Vector3 high = new Vector3(x, 1.88f, 1.45f);
                Vector3 low = new Vector3(x, 0.98f, -1.35f);
                ProcMesh.Plank(roof, high, low, 0.26f, 0.05f, bark);
            }

            Mesh roofMesh = roof.Build("shelter_roof");
            Mats.Make("ShelterRoof", roofMesh, Mats.Wood, transform, false);

            MeshCollider col = gameObject.AddComponent<MeshCollider>();
            col.sharedMesh = roofMesh;
        }

        public bool Covers(Vector3 p)
        {
            if (!Built) return false;
            Vector3 local = p - transform.position;
            if (local.y > 2.6f) return false;
            return new Vector2(local.x, local.z).magnitude < Radius;
        }

        public void Interact(PlayerInteractor player)
        {
            if (Built) return;

            if (!Game.Inv.Has(Items.Stick, NeedStick) || !Game.Inv.Has(Items.Bark, NeedBark) || !Game.Inv.Has(Items.Log, NeedLog))
            {
                Game.Director.Notify("Not enough material for the lean-to.");
                return;
            }

            Game.Inv.Remove(Items.Stick, NeedStick);
            Game.Inv.Remove(Items.Bark, NeedBark);
            Game.Inv.Remove(Items.Log, NeedLog);

            Built = true;
            BuildRoof();
            Game.Director.Notify("The lean-to is up. Rain runs off the bark, not down your neck.");
            if (Game.Sound != null) Game.Sound.PlayPlace();
        }
    }
}
