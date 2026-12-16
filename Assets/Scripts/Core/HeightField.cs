using UnityEngine;

namespace VerdantHollow
{
    /// <summary>
    /// The valley floor. A river runs roughly north-south and has cut a shallow gorge;
    /// the map is ringed by mountains so the player cannot walk out of the world.
    /// Heights are sampled from the same grid the terrain mesh uses, so props and the
    /// player always sit exactly on the visible surface.
    /// </summary>
    public class HeightField
    {
        public const float WaterLevel = 0.6f;

        public readonly int Seed;
        public readonly int Seg;
        public readonly float Size;
        public readonly float Cell;
        public readonly float[] Heights;
        public readonly Vector3 Camp;
        public readonly float CampY;

        public HeightField(int seed, float size, int seg)
        {
            Seed = seed;
            Size = size;
            Seg = seg;
            Cell = size / seg;
            Heights = new float[(seg + 1) * (seg + 1)];

            // The camp sits on a river terrace: flat ground, fresh water, dry firewood.
            float cz = -70f;
            float cx = RiverCenterX(cz) + 26f;
            CampY = RawHeight(cx, cz);
            Camp = new Vector3(cx, CampY, cz);

            for (int j = 0; j <= seg; j++)
            {
                float z = -size * 0.5f + j * Cell;
                for (int i = 0; i <= seg; i++)
                {
                    float x = -size * 0.5f + i * Cell;
                    Heights[j * (seg + 1) + i] = HeightAt(x, z);
                }
            }
        }

        public static float RiverCenterX(float z)
        {
            return 44f * Mathf.Sin(z * 0.0072f) + 17f * Mathf.Sin(z * 0.0205f + 1.3f) - 30f;
        }

        /// <summary>Terrain before the camp terrace is flattened.</summary>
        public float RawHeight(float x, float z)
        {
            float h = 6f + Noise.Fbm(x * 0.0030f, z * 0.0030f, 5, Seed) * 52f;
            h += (Noise.Fbm(x * 0.011f, z * 0.011f, 3, Seed + 3) - 0.5f) * 7f;

            float r = Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)) / (Size * 0.5f);
            float rim = Noise.Smooth(0.58f, 0.98f, r);
            h += rim * rim * 150f * (0.55f + 0.45f * Noise.Ridged(x * 0.008f, z * 0.008f, 3, Seed + 9));

            float d = Mathf.Abs(x - RiverCenterX(z));
            float bank = Noise.Smooth(5f, 78f, d);
            float bed = -0.95f + Noise.Fbm(x * 0.04f, z * 0.04f, 2, Seed + 21) * 0.55f;
            h = Mathf.Lerp(bed, h, bank);

            return h;
        }

        public float HeightAt(float x, float z)
        {
            float d = Vector2.Distance(new Vector2(x, z), new Vector2(Camp.x, Camp.z));
            return Mathf.Lerp(CampY, RawHeight(x, z), Noise.Smooth(9f, 30f, d));
        }

        public float SampleHeight(float x, float z)
        {
            float fx = (x + Size * 0.5f) / Cell;
            float fz = (z + Size * 0.5f) / Cell;
            int i = Mathf.Clamp(Mathf.FloorToInt(fx), 0, Seg - 1);
            int j = Mathf.Clamp(Mathf.FloorToInt(fz), 0, Seg - 1);
            float tx = Mathf.Clamp01(fx - i);
            float tz = Mathf.Clamp01(fz - j);

            int s = Seg + 1;
            float h00 = Heights[j * s + i];
            float h10 = Heights[j * s + i + 1];
            float h01 = Heights[(j + 1) * s + i];
            float h11 = Heights[(j + 1) * s + i + 1];

            return Mathf.Lerp(Mathf.Lerp(h00, h10, tx), Mathf.Lerp(h01, h11, tx), tz);
        }

        public Vector3 SampleNormal(float x, float z)
        {
            float e = Cell;
            float hl = SampleHeight(x - e, z);
            float hr = SampleHeight(x + e, z);
            float hd = SampleHeight(x, z - e);
            float hu = SampleHeight(x, z + e);
            Vector3 n = new Vector3(hl - hr, 2f * e, hd - hu);
            return n.normalized;
        }

        public float Slope(float x, float z)
        {
            return 1f - SampleNormal(x, z).y;
        }

        public float DepthBelowWater(float x, float z)
        {
            return WaterLevel - SampleHeight(x, z);
        }

        public bool InBounds(float x, float z, float margin)
        {
            float lim = Size * 0.5f - margin;
            return Mathf.Abs(x) < lim && Mathf.Abs(z) < lim;
        }
    }
}
