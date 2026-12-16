using UnityEngine;

namespace VerdantHollow
{
    /// <summary>
    /// Generators for every plant, rock and hand prop in the valley. Shapes are built from
    /// tapered cylinders and deformed blobs so nothing needs an imported model.
    /// </summary>
    public static class ProcMesh
    {
        public static readonly Color Wood = new Color(0.30f, 0.24f, 0.18f);
        public static readonly Color WoodDark = new Color(0.19f, 0.15f, 0.11f);
        public static readonly Color Stone = new Color(0.46f, 0.45f, 0.43f);

        public static void Tree(MeshBuilder trunk, MeshBuilder canopy, Vector3 basePos, float height, float radius, int seed, bool conifer)
        {
            System.Random rnd = new System.Random(seed);
            float lx = (float)(rnd.NextDouble() - 0.5) * 0.09f * height;
            float lz = (float)(rnd.NextDouble() - 0.5) * 0.09f * height;

            Vector3 p0 = basePos - Vector3.up * 0.4f;
            Vector3 p1 = basePos + Vector3.up * (height * 0.55f) + new Vector3(lx, 0f, lz);
            Vector3 p2 = basePos + Vector3.up * height + new Vector3(lx * 1.7f, 0f, lz * 1.7f);

            Color bark = Color.Lerp(WoodDark, Wood, 0.35f + (float)rnd.NextDouble() * 0.4f);
            trunk.Cylinder(p0, p1, radius, radius * 0.62f, 7, bark, false);
            trunk.Cylinder(p1, p2, radius * 0.62f, radius * 0.22f, 7, bark, false);

            int branches = conifer ? 5 : 4;
            for (int i = 0; i < branches; i++)
            {
                float t = 0.45f + 0.5f * i / branches;
                Vector3 at = Vector3.Lerp(p0, p2, t);
                float a = (float)rnd.NextDouble() * Mathf.PI * 2f;
                Vector3 dir = new Vector3(Mathf.Cos(a), 0.55f, Mathf.Sin(a)).normalized;
                float len = radius * (conifer ? 5.5f : 7.5f) * (1f - t * 0.4f);
                trunk.Cylinder(at, at + dir * len, radius * 0.28f, radius * 0.05f, 5, bark, false);
            }

            Color dark = conifer
                ? new Color(0.062f, 0.105f, 0.055f)
                : new Color(0.105f, 0.160f, 0.060f);
            Color light = conifer
                ? new Color(0.135f, 0.205f, 0.095f)
                : new Color(0.255f, 0.330f, 0.120f);

            if (conifer)
            {
                float rf = radius * 11f;
                canopy.Blob(Vector3.Lerp(p1, p2, 0.10f), rf, seed + 1, 1.35f, dark, light, 0.28f, 1);
                canopy.Blob(Vector3.Lerp(p1, p2, 0.55f), rf * 0.72f, seed + 2, 1.30f, dark, light, 0.30f, 1);
                canopy.Blob(p2, rf * 0.42f, seed + 3, 1.45f, dark, light, 0.32f, 1);
            }
            else
            {
                float rf = radius * 12f;
                canopy.Blob(p2 + new Vector3(lx * 0.3f, -rf * 0.35f, lz * 0.3f), rf, seed + 1, 0.82f, dark, light, 0.30f, 1);
                canopy.Blob(p2 + new Vector3(-rf * 0.55f, -rf * 0.1f, rf * 0.3f), rf * 0.72f, seed + 2, 0.85f, dark, light, 0.34f, 1);
                canopy.Blob(p2 + new Vector3(rf * 0.5f, -rf * 0.2f, -rf * 0.4f), rf * 0.66f, seed + 3, 0.88f, dark, light, 0.34f, 1);
            }
        }

        public static void Rock(MeshBuilder mb, Vector3 pos, float size, int seed)
        {
            mb.Blob(pos + Vector3.up * size * 0.25f, size, seed, 0.62f, new Color(0.28f, 0.28f, 0.28f), new Color(0.55f, 0.54f, 0.51f), 0.42f, 1);
            mb.Blob(pos + new Vector3(size * 0.55f, size * 0.05f, size * 0.3f), size * 0.45f, seed + 5, 0.7f, new Color(0.26f, 0.26f, 0.26f), new Color(0.5f, 0.49f, 0.46f), 0.45f, 0);
        }

        public static void Blade(MeshBuilder mb, Vector3 basePos, Vector3 dir, float height, float width, Color cBase, Color cTip)
        {
            Vector3 side = Vector3.Cross(Vector3.up, dir).normalized * (width * 0.5f);
            Vector3 tip = basePos + Vector3.up * height + dir * height * 0.3f;
            Vector3 tSide = side * 0.25f;
            Vector3 up = Vector3.up;

            Color b = cBase; b.a = 0f;
            Color t = cTip; t.a = 1f;

            mb.TriC(basePos - side, basePos + side, tip + tSide, up, up, up, b, b, t,
                new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f));
            mb.TriC(basePos - side, tip + tSide, tip - tSide, up, up, up, b, t, t,
                new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0f, 1f));
        }

        public static void GrassTuft(MeshBuilder mb, Vector3 pos, float height, int seed, Color cBase, Color cTip)
        {
            System.Random rnd = new System.Random(seed);
            int blades = 3 + rnd.Next(3);
            for (int i = 0; i < blades; i++)
            {
                float a = (float)rnd.NextDouble() * Mathf.PI * 2f;
                Vector3 dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                float h = height * (0.6f + (float)rnd.NextDouble() * 0.6f);
                Vector3 p = pos + dir * (float)rnd.NextDouble() * 0.12f;
                Blade(mb, p, dir, h, 0.055f + (float)rnd.NextDouble() * 0.03f, cBase, cTip);
            }
        }

        public static void Bush(MeshBuilder mb, Vector3 pos, float size, int seed, bool withBerries)
        {
            Color dark = new Color(0.085f, 0.145f, 0.065f);
            Color light = new Color(0.190f, 0.265f, 0.105f);
            mb.Blob(pos + Vector3.up * size * 0.55f, size, seed, 0.75f, dark, light, 0.30f, 1);
            mb.Blob(pos + new Vector3(size * 0.6f, size * 0.35f, size * 0.2f), size * 0.62f, seed + 2, 0.8f, dark, light, 0.32f, 1);
            mb.Blob(pos + new Vector3(-size * 0.45f, size * 0.30f, -size * 0.35f), size * 0.55f, seed + 3, 0.8f, dark, light, 0.32f, 1);

            if (!withBerries) return;
            System.Random rnd = new System.Random(seed + 11);
            Color berry = new Color(0.10f, 0.12f, 0.22f);
            for (int i = 0; i < 14; i++)
            {
                Vector3 d = new Vector3((float)rnd.NextDouble() * 2f - 1f, (float)rnd.NextDouble() * 0.9f, (float)rnd.NextDouble() * 2f - 1f).normalized;
                Vector3 p = pos + Vector3.up * size * 0.55f + d * size * 0.95f;
                mb.Blob(p, 0.028f, seed + i, 1f, berry, new Color(0.22f, 0.24f, 0.38f), 0.1f, 0);
            }
        }

        public static void Fern(MeshBuilder mb, Vector3 pos, float size, int seed)
        {
            System.Random rnd = new System.Random(seed);
            Color cBase = new Color(0.095f, 0.150f, 0.065f);
            Color cTip = new Color(0.220f, 0.320f, 0.130f);
            int fronds = 7;
            for (int i = 0; i < fronds; i++)
            {
                float a = i * Mathf.PI * 2f / fronds + (float)rnd.NextDouble() * 0.3f;
                Vector3 dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                float h = size * (0.75f + (float)rnd.NextDouble() * 0.35f);
                Vector3 basePos = pos + dir * 0.05f;
                Vector3 tip = basePos + dir * h * 0.65f + Vector3.up * h * 0.45f;
                Vector3 side = Vector3.Cross(Vector3.up, dir).normalized * (0.055f * size);
                Color b = cBase; b.a = 0f;
                Color t = cTip; t.a = 1f;
                mb.TriC(basePos - side, basePos + side, tip, Vector3.up, Vector3.up, Vector3.up, b, b, t,
                    new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 1f));
            }
        }

        public static void Mushroom(MeshBuilder mb, Vector3 pos, float size, int seed, Color cap)
        {
            mb.Cylinder(pos, pos + Vector3.up * size * 0.9f, size * 0.14f, size * 0.12f, 6, new Color(0.72f, 0.68f, 0.58f), false);
            mb.Blob(pos + Vector3.up * size * 0.95f, size * 0.45f, seed, 0.42f, cap * 0.8f, cap, 0.18f, 1);
        }

        public static void Deadwood(MeshBuilder mb, Vector3 pos, float len, int seed)
        {
            System.Random rnd = new System.Random(seed);
            float a = (float)rnd.NextDouble() * Mathf.PI * 2f;
            Vector3 dir = new Vector3(Mathf.Cos(a), 0.05f, Mathf.Sin(a)).normalized;
            Vector3 p0 = pos - dir * len * 0.5f + Vector3.up * 0.06f;
            Vector3 p1 = pos + dir * len * 0.5f + Vector3.up * 0.09f;
            mb.Cylinder(p0, p1, 0.055f, 0.035f, 6, WoodDark, true);
            Vector3 mid = Vector3.Lerp(p0, p1, 0.6f);
            mb.Cylinder(mid, mid + Vector3.Cross(dir, Vector3.up).normalized * len * 0.3f + Vector3.up * len * 0.12f, 0.02f, 0.01f, 4, WoodDark, false);
        }

        public static void FireRing(MeshBuilder mb, Vector3 pos, int seed)
        {
            System.Random rnd = new System.Random(seed);
            for (int i = 0; i < 11; i++)
            {
                float a = i * Mathf.PI * 2f / 11f;
                Vector3 p = pos + new Vector3(Mathf.Cos(a) * 0.95f, 0.03f, Mathf.Sin(a) * 0.95f);
                mb.Blob(p, 0.13f + (float)rnd.NextDouble() * 0.05f, seed + i, 0.7f,
                    new Color(0.30f, 0.30f, 0.30f), new Color(0.55f, 0.54f, 0.51f), 0.35f, 0);
            }
            mb.Cylinder(pos + new Vector3(-0.45f, 0.05f, -0.1f), pos + new Vector3(0.45f, 0.12f, 0.12f), 0.06f, 0.055f, 6, WoodDark, true);
            mb.Cylinder(pos + new Vector3(-0.1f, 0.07f, 0.45f), pos + new Vector3(0.15f, 0.14f, -0.45f), 0.055f, 0.05f, 6, WoodDark, true);
        }

        public static void Cairn(MeshBuilder mb, Vector3 pos, int seed)
        {
            System.Random rnd = new System.Random(seed);
            float y = 0f;
            for (int i = 0; i < 6; i++)
            {
                float s = 0.34f - i * 0.042f;
                Vector3 p = pos + new Vector3((float)rnd.NextDouble() * 0.06f - 0.03f, y + s * 0.4f, (float)rnd.NextDouble() * 0.06f - 0.03f);
                mb.Blob(p, s, seed + i, 0.55f, new Color(0.30f, 0.30f, 0.30f), new Color(0.56f, 0.55f, 0.52f), 0.3f, 1);
                y += s * 0.75f;
            }
        }

        public static void Plank(MeshBuilder mb, Vector3 a, Vector3 b, float width, float thick, Color col)
        {
            Vector3 dir = (b - a).normalized;
            Vector3 side = Vector3.Cross(Vector3.up, dir).normalized * width * 0.5f;
            Vector3 up = Vector3.up * thick * 0.5f;
            mb.QuadN(a - side + up, a + side + up, b + side + up, b - side + up, Vector3.up, Vector3.up, Vector3.up, Vector3.up, col);
            mb.QuadN(a - side - up, b - side - up, b + side - up, a + side - up, Vector3.down, Vector3.down, Vector3.down, Vector3.down, col);
            mb.QuadN(a - side - up, a - side + up, b - side + up, b - side - up, -side.normalized, -side.normalized, -side.normalized, -side.normalized, col);
            mb.QuadN(a + side - up, b + side - up, b + side + up, a + side + up, side.normalized, side.normalized, side.normalized, side.normalized, col);
        }

        public static void LeanTo(MeshBuilder wood, MeshBuilder roof, Vector3 pos, float yaw, int seed)
        {
            Quaternion rot = Quaternion.Euler(0f, yaw, 0f);
            Vector3 f = rot * Vector3.forward;
            Vector3 r = rot * Vector3.right;

            Vector3 backL = pos - f * 1.1f - r * 1.4f;
            Vector3 backR = pos - f * 1.1f + r * 1.4f;
            Vector3 frontL = pos + f * 1.3f - r * 1.4f;
            Vector3 frontR = pos + f * 1.3f + r * 1.4f;

            wood.Cylinder(backL, backL + Vector3.up * 1.15f, 0.06f, 0.05f, 6, Wood, false);
            wood.Cylinder(backR, backR + Vector3.up * 1.15f, 0.06f, 0.05f, 6, Wood, false);
            wood.Cylinder(frontL, frontL + Vector3.up * 0.75f, 0.06f, 0.05f, 6, Wood, false);
            wood.Cylinder(frontR, frontR + Vector3.up * 0.75f, 0.06f, 0.05f, 6, Wood, false);

            Vector3 ridgeL = backL + Vector3.up * 1.15f;
            Vector3 ridgeR = backR + Vector3.up * 1.15f;
            Vector3 eaveL = frontL + Vector3.up * 0.75f;
            Vector3 eaveR = frontR + Vector3.up * 0.75f;

            wood.Cylinder(ridgeL, ridgeR, 0.05f, 0.05f, 6, Wood, false);

            int slats = 9;
            for (int i = 0; i <= slats; i++)
            {
                float t = i / (float)slats;
                Vector3 a = Vector3.Lerp(ridgeL, ridgeR, t);
                Vector3 b = Vector3.Lerp(eaveL, eaveR, t);
                ProcMesh.Plank(roof, a, b, 0.30f, 0.05f, Color.Lerp(new Color(0.24f, 0.19f, 0.13f), new Color(0.38f, 0.31f, 0.20f), (float)i / slats));
            }

            Color bedding = new Color(0.16f, 0.14f, 0.09f);
            roof.Blob(pos + Vector3.up * 0.06f, 1.05f, seed, 0.10f, bedding, bedding * 1.3f, 0.35f, 1);
        }

        public static Mesh Torch()
        {
            MeshBuilder mb = new MeshBuilder();
            mb.Cylinder(Vector3.zero, Vector3.up * 0.62f, 0.022f, 0.018f, 6, Wood, false);
            mb.Blob(Vector3.up * 0.63f, 0.045f, 3, 1.1f, new Color(0.09f, 0.07f, 0.05f), new Color(0.18f, 0.13f, 0.09f), 0.3f, 1);
            return mb.Build("torch");
        }

        public static Mesh Spear()
        {
            MeshBuilder mb = new MeshBuilder();
            mb.Cylinder(Vector3.zero, Vector3.up * 1.55f, 0.019f, 0.016f, 6, Wood, false);
            mb.Blob(Vector3.up * 1.63f, 0.038f, 7, 2.6f, new Color(0.32f, 0.31f, 0.29f), new Color(0.52f, 0.50f, 0.46f), 0.25f, 1);
            return mb.Build("spear");
        }

        public static Mesh HandStone()
        {
            MeshBuilder mb = new MeshBuilder();
            mb.Blob(Vector3.zero, 0.075f, 12, 0.75f, new Color(0.30f, 0.30f, 0.30f), new Color(0.55f, 0.54f, 0.51f), 0.4f, 1);
            return mb.Build("stone");
        }

        public static Mesh LogMesh()
        {
            MeshBuilder mb = new MeshBuilder();
            mb.Cylinder(Vector3.down * 0.3f, Vector3.up * 0.3f, 0.085f, 0.075f, 7, Wood, true);
            return mb.Build("log");
        }

        public static Mesh BerryMesh()
        {
            MeshBuilder mb = new MeshBuilder();
            mb.Blob(Vector3.zero, 0.07f, 21, 1f, new Color(0.09f, 0.10f, 0.20f), new Color(0.20f, 0.22f, 0.36f), 0.2f, 1);
            return mb.Build("berry");
        }

        public static Mesh MushroomMesh(Color cap)
        {
            MeshBuilder mb = new MeshBuilder();
            Mushroom(mb, Vector3.zero, 0.12f, 31, cap);
            return mb.Build("mushroom");
        }

        public static Mesh FernMesh()
        {
            MeshBuilder mb = new MeshBuilder();
            Fern(mb, Vector3.zero, 0.35f, 41);
            return mb.Build("fern");
        }
    }
}
