using UnityEngine;

namespace VerdantHollow
{
    /// <summary>
    /// Wildlife. Nothing here attacks you: the deer avoid you, the crows leave when you get
    /// close, and both can be written into the journal if you are quiet enough to watch.
    /// </summary>
    public abstract class Animal : MonoBehaviour
    {
        public string Species;
        protected float observeTime;
        protected bool logged;

        public virtual void Setup(Vector3 position, int seed) { }

        protected virtual void Update()
        {
            if (Game.Paused || Time.deltaTime <= 0f) return;
            Think();
            Watch();
        }

        protected abstract void Think();

        void Watch()
        {
            if (logged || Game.Player == null) return;
            Vector3 to = transform.position - Game.Player.transform.position;
            if (to.magnitude > 16f) { observeTime = 0f; return; }

            float dot = Vector3.Dot(Game.Player.Cam.transform.forward, to.normalized);
            if (dot < 0.55f) { observeTime = Mathf.Max(0f, observeTime - Time.deltaTime); return; }

            observeTime += Time.deltaTime;
            if (observeTime > 1.8f)
            {
                logged = true;
                if (Game.Quests != null) Game.Quests.LogSpecies(Species);
            }
        }

        protected float GroundY(float x, float z)
        {
            return Game.World != null ? Game.World.Field.SampleHeight(x, z) : 0f;
        }

        protected float PlayerDistance()
        {
            return Game.Player != null ? Vector3.Distance(Game.Player.transform.position, transform.position) : 999f;
        }

        /// <summary>
        /// How far away this animal notices you. Sprinting carries 30 m, walking 15 m,
        /// crouching 6 m; a steady wind masks some of it. If you are upwind the animal
        /// smells you from much further out.
        /// </summary>
        protected float DetectRadius()
        {
            if (Game.Player == null) return 0f;

            float noise = Game.Player.Sprinting ? 30f : (Game.Player.Crouching ? 6f : 15f);
            if (Game.Inv != null) noise *= 1f + Game.Inv.Load * 0.35f;   // a full pack clinks
            if (Game.Sky != null) noise *= Mathf.Lerp(1f, 0.7f, Game.Sky.Wind);

            float scent = 0f;
            if (Game.Sky != null)
            {
                Vector3 toAnimal = transform.position - Game.Player.transform.position;
                toAnimal.y = 0f;
                if (toAnimal.sqrMagnitude > 0.01f)
                {
                    float along = Vector3.Dot(toAnimal.normalized, Game.Sky.WindVector);
                    if (along > 0.35f) scent = 26f;
                }
            }
            return Mathf.Max(noise, scent);
        }

        /// <summary>Deer and crows are busiest at dawn and dusk and bed down at midday.</summary>
        protected float ActivityFactor()
        {
            if (Game.Sky == null) return 1f;
            float h = Game.Sky.Hour;
            float dawn = Mathf.Exp(-Mathf.Pow((h - 7f) / 2.2f, 2f));
            float dusk = Mathf.Exp(-Mathf.Pow((h - 19f) / 2.2f, 2f));
            return Mathf.Clamp01(0.15f + dawn + dusk);
        }
    }

    public class Deer : Animal
    {
        Vector3 target;
        float timer;
        float fleeTimer;
        float speed;
        Vector3 home;

        public override void Setup(Vector3 position, int seed)
        {
            Species = "Red deer";
            home = position;
            transform.position = position;
            speed = 1.1f;
            timer = 0f;

            Mesh mesh = WildlifeMeshes.Deer();
            Mats.Make("DeerBody", mesh, Mats.Animal, transform, true);
            PickTarget();
        }

        void PickTarget()
        {
            float a = Random.value * Mathf.PI * 2f;
            float r = 6f + Random.value * 22f;
            target = home + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
            timer = 5f + Random.value * 8f;
            speed = 0.7f + Random.value * 0.7f;
        }

        protected override void Think()
        {
            float dt = Time.deltaTime;
            float dist = PlayerDistance();
            float radius = DetectRadius();

            bool spooked = dist < radius || (dist < radius * 1.7f && Game.Player != null && Game.Player.Speed > 2.4f);
            if (spooked && fleeTimer <= 0f) fleeTimer = 6f + Random.value * 3f;
            if (fleeTimer > 0f) fleeTimer -= dt;

            if (fleeTimer > 0f && Game.Player != null)
            {
                Vector3 away = transform.position - Game.Player.transform.position;
                away.y = 0f;
                away = away.sqrMagnitude < 0.01f ? Vector3.forward : away.normalized;

                Vector3 next = transform.position + away * 8.2f * dt;
                next.y = GroundY(next.x, next.z) + 0.92f;
                transform.position = next;
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(away), dt * 9f);
                return;
            }

            if (ActivityFactor() < 0.35f)
            {
                // bedded down for the middle of the day: still, low, easy to watch
                Vector3 lying = transform.position;
                lying.y = GroundY(lying.x, lying.z) + 0.55f;
                transform.position = lying;
                return;
            }

            timer -= dt;
            Vector3 to = target - transform.position;
            to.y = 0f;
            if (timer <= 0f || to.magnitude < 1.5f)
            {
                PickTarget();
                to = target - transform.position;
                to.y = 0f;
            }

            Vector3 step = transform.position + to.normalized * speed * dt;
            step.y = GroundY(step.x, step.z) + 0.92f;
            transform.position = step;

            if (to.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(to), dt * 3f);
        }
    }

    public class Crow : Animal
    {
        float bob;
        float fleeTimer;
        Vector3 start;

        public override void Setup(Vector3 position, int seed)
        {
            Species = "Carrion crow";
            start = position;
            transform.position = position;
            bob = Random.value * 6f;
            Mats.Make("CrowBody", WildlifeMeshes.Crow(), Mats.Animal, transform, true);
        }

        protected override void Think()
        {
            float dt = Time.deltaTime;
            bob += dt * 2.2f;

            float dist = PlayerDistance();
            if (dist < DetectRadius()) fleeTimer = 1f;
            if (fleeTimer > 0f) fleeTimer -= dt;

            Vector3 p = transform.position;
            if (fleeTimer > 0f)
            {
                p += Vector3.up * 9f * dt + transform.forward * 4f * dt;
                p.y = Mathf.Min(p.y, GroundY(p.x, p.z) + 60f);
                transform.rotation = Quaternion.Euler(-12f, transform.eulerAngles.y + 40f * dt, 0f);
            }
            else
            {
                p.y = start.y + Mathf.Sin(bob) * 0.03f;
            }
            transform.position = p;
        }
    }

    public static class Wildlife
    {
        public static void Spawn(Valley v)
        {
            System.Random rnd = new System.Random(v.Field.Seed + 909);

            for (int i = 0; i < 12; i++)
            {
                Vector3 p = FindSpot(v, rnd, 60f, 300f);
                if (p.y > 500f) continue;
                GameObject go = Go.New("Deer", v.Root);
                Deer d = go.AddComponent<Deer>();
                d.Setup(p, i);
                v.Animals.Add(d);
            }

            for (int i = 0; i < 9; i++)
            {
                Vector3 p = FindSpot(v, rnd, 40f, 260f);
                if (p.y > 500f) continue;
                p.y += 0.22f;
                GameObject go = Go.New("Crow", v.Root);
                Crow c = go.AddComponent<Crow>();
                c.Setup(p, i);
                v.Animals.Add(c);
            }
        }

        static Vector3 FindSpot(Valley v, System.Random rnd, float minR, float maxR)
        {
            for (int tries = 0; tries < 80; tries++)
            {
                float a = (float)rnd.NextDouble() * Mathf.PI * 2f;
                float r = minR + (float)rnd.NextDouble() * (maxR - minR);
                float x = v.Field.Camp.x + Mathf.Cos(a) * r;
                float z = v.Field.Camp.z + Mathf.Sin(a) * r;
                if (!v.Field.InBounds(x, z, 40f)) continue;
                if (v.Field.Slope(x, z) > 0.35f) continue;
                float h = v.Field.SampleHeight(x, z);
                if (h < HeightField.WaterLevel + 0.6f) continue;
                return new Vector3(x, h, z);
            }
            return new Vector3(0f, 999f, 0f);
        }
    }

    /// <summary>One-off meshes for animals, built once and shared.</summary>
    public static class WildlifeMeshes
    {
        static Mesh deer;
        static Mesh crow;

        public static Mesh Deer()
        {
            if (deer != null) return deer;
            MeshBuilder mb = new MeshBuilder();
            Color coat = new Color(0.32f, 0.22f, 0.14f);
            Color pale = new Color(0.46f, 0.36f, 0.24f);

            mb.Blob(new Vector3(0f, 1.05f, 0f), 0.55f, 3, 0.85f, coat, pale, 0.18f, 1);
            mb.Cylinder(new Vector3(0f, 1.15f, 0.45f), new Vector3(0f, 1.55f, 0.72f), 0.17f, 0.12f, 6, coat, false);
            mb.Blob(new Vector3(0f, 1.62f, 0.80f), 0.16f, 5, 1.1f, coat, pale, 0.2f, 1);
            mb.Cylinder(new Vector3(-0.09f, 1.72f, 0.78f), new Vector3(-0.16f, 1.95f, 0.74f), 0.03f, 0.015f, 4, pale, false);
            mb.Cylinder(new Vector3(0.09f, 1.72f, 0.78f), new Vector3(0.16f, 1.95f, 0.74f), 0.03f, 0.015f, 4, pale, false);

            Vector3[] legs = { new Vector3(-0.3f, 0.05f, 0.34f), new Vector3(0.3f, 0.05f, 0.34f), new Vector3(-0.3f, 0.05f, -0.34f), new Vector3(0.3f, 0.05f, -0.34f) };
            for (int i = 0; i < legs.Length; i++)
                mb.Cylinder(legs[i], legs[i] + Vector3.up * 0.95f, 0.055f, 0.07f, 5, coat, false);

            deer = mb.Build("deer");
            return deer;
        }

        public static Mesh Crow()
        {
            if (crow != null) return crow;
            MeshBuilder mb = new MeshBuilder();
            Color black = new Color(0.055f, 0.055f, 0.07f);
            Color sheen = new Color(0.14f, 0.15f, 0.20f);

            mb.Blob(Vector3.zero, 0.20f, 11, 0.85f, black, sheen, 0.2f, 1);
            mb.Blob(new Vector3(0f, 0.10f, 0.17f), 0.10f, 13, 0.95f, black, sheen, 0.2f, 1);
            mb.Cylinder(new Vector3(0f, 0.10f, 0.24f), new Vector3(0f, 0.09f, 0.40f), 0.035f, 0.005f, 5, new Color(0.18f, 0.16f, 0.14f), false);
            ProcMesh.Plank(mb, new Vector3(-0.42f, 0.04f, 0.02f), new Vector3(-0.05f, 0.06f, 0.05f), 0.20f, 0.03f, black);
            ProcMesh.Plank(mb, new Vector3(0.05f, 0.06f, 0.05f), new Vector3(0.42f, 0.04f, 0.02f), 0.20f, 0.03f, black);
            ProcMesh.Plank(mb, new Vector3(0f, 0.03f, -0.14f), new Vector3(0f, 0.02f, -0.42f), 0.22f, 0.03f, black);

            crow = mb.Build("crow");
            return crow;
        }
    }
}
