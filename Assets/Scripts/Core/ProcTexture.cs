using UnityEngine;

namespace VerdantHollow
{
    /// <summary>
    /// All surface textures are painted at load time from noise: terrain splat, terrain
    /// normal map, bark, stone and a tiling detail grain.
    /// </summary>
    public static class ProcTexture
    {
        static Texture2D white;

        public static Texture2D White()
        {
            if (white == null)
            {
                white = new Texture2D(1, 1, TextureFormat.RGBA32, false);
                white.SetPixel(0, 0, Color.white);
                white.Apply();
                white.wrapMode = TextureWrapMode.Repeat;
            }
            return white;
        }

        static Texture2D NewTex(int res, bool mips)
        {
            Texture2D t = new Texture2D(res, res, TextureFormat.RGBA32, mips);
            t.wrapMode = TextureWrapMode.Repeat;
            t.filterMode = FilterMode.Trilinear;
            t.anisoLevel = 4;
            return t;
        }

        /// <summary>Large splat map covering the whole valley: grass, forest floor, gravel, rock, alpine turf.</summary>
        public static Texture2D TerrainAlbedo(HeightField hf, int res, int seed)
        {
            Texture2D tex = NewTex(res, true);
            tex.wrapMode = TextureWrapMode.Clamp;
            Color[] px = new Color[res * res];

            Color grassA = new Color(0.235f, 0.305f, 0.135f);
            Color grassB = new Color(0.400f, 0.455f, 0.200f);
            Color forestFloor = new Color(0.180f, 0.160f, 0.105f);
            Color gravel = new Color(0.360f, 0.345f, 0.315f);
            Color rock = new Color(0.400f, 0.395f, 0.375f);
            Color alpine = new Color(0.330f, 0.330f, 0.215f);

            for (int j = 0; j < res; j++)
            {
                float v = (j + 0.5f) / res;
                float z = (v - 0.5f) * hf.Size;
                for (int i = 0; i < res; i++)
                {
                    float u = (i + 0.5f) / res;
                    float x = (u - 0.5f) * hf.Size;

                    float y = hf.SampleHeight(x, z);
                    float slope = hf.Slope(x, z);
                    float grain = Noise.Fbm(x * 0.85f, z * 0.85f, 3, seed + 11);
                    float patch = Noise.Fbm(x * 0.055f, z * 0.055f, 3, seed + 13);
                    float forest = Noise.Fbm(x * 0.012f, z * 0.012f, 3, seed + 7);

                    Color c = Color.Lerp(grassA, grassB, Mathf.Clamp01(grain * 0.65f + patch * 0.45f - 0.1f));
                    c = Color.Lerp(c, forestFloor, Noise.Smooth(0.50f, 0.80f, forest) * 0.8f);
                    c = Color.Lerp(gravel, c, Noise.Smooth(2.2f, 6.5f, y));
                    c = Color.Lerp(c, rock, Noise.Smooth(0.28f, 0.52f, slope));
                    c = Color.Lerp(c, alpine, Noise.Smooth(58f, 96f, y));
                    c *= 0.86f + 0.28f * grain;

                    px[j * res + i] = c;
                }
            }

            tex.SetPixels(px);
            tex.Apply(true);
            return tex;
        }

        /// <summary>Normal map derived from the height field so the ground reads as real relief.</summary>
        public static Texture2D TerrainNormal(HeightField hf, int res, float strength)
        {
            Texture2D tex = NewTex(res, true);
            tex.wrapMode = TextureWrapMode.Clamp;
            Color[] px = new Color[res * res];
            float e = hf.Size / res;

            for (int j = 0; j < res; j++)
            {
                float z = ((j + 0.5f) / res - 0.5f) * hf.Size;
                for (int i = 0; i < res; i++)
                {
                    float x = ((i + 0.5f) / res - 0.5f) * hf.Size;
                    float dx = hf.SampleHeight(x + e, z) - hf.SampleHeight(x - e, z);
                    float dz = hf.SampleHeight(x, z + e) - hf.SampleHeight(x, z - e);

                    Vector3 n = new Vector3(-dx * strength, -dz * strength, 2f * e).normalized;
                    px[j * res + i] = new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f);
                }
            }

            tex.SetPixels(px);
            tex.Apply(true);
            return tex;
        }

        public static Texture2D Bark(int res, int seed)
        {
            Texture2D tex = NewTex(res, true);
            Color[] px = new Color[res * res];
            Color dark = new Color(0.135f, 0.110f, 0.085f);
            Color light = new Color(0.330f, 0.270f, 0.205f);

            for (int j = 0; j < res; j++)
            {
                float v = (j + 0.5f) / res;
                for (int i = 0; i < res; i++)
                {
                    float u = (i + 0.5f) / res;
                    float wobble = Noise.Fbm(u * 6f, v * 3f, 3, seed + 5);
                    float ridge = Mathf.Abs(Mathf.Sin((u * 20f + wobble * 4f) * Mathf.PI));
                    float grain = Noise.Fbm(u * 40f, v * 6f, 2, seed + 9);
                    float t = Mathf.Clamp01(Mathf.Pow(ridge, 0.55f) * 0.75f + grain * 0.25f);
                    px[j * res + i] = Color.Lerp(dark, light, t);
                }
            }

            tex.SetPixels(px);
            tex.Apply(true);
            return tex;
        }

        public static Texture2D Rock(int res, int seed)
        {
            Texture2D tex = NewTex(res, true);
            Color[] px = new Color[res * res];
            Color dark = new Color(0.215f, 0.215f, 0.220f);
            Color light = new Color(0.520f, 0.510f, 0.490f);

            for (int j = 0; j < res; j++)
            {
                float v = (j + 0.5f) / res;
                for (int i = 0; i < res; i++)
                {
                    float u = (i + 0.5f) / res;
                    float n = Noise.Fbm(u * 7f, v * 7f, 4, seed);
                    float veins = Noise.Ridged(u * 4f, v * 4f, 3, seed + 3);
                    Color c = Color.Lerp(dark, light, n);
                    c *= 0.80f + 0.35f * veins;
                    c = Color.Lerp(c, new Color(0.30f, 0.33f, 0.24f), Mathf.Clamp01((veins - 0.75f) * 2.5f) * 0.5f);
                    px[j * res + i] = c;
                }
            }

            tex.SetPixels(px);
            tex.Apply(true);
            return tex;
        }

        /// <summary>Neutral grain used to break up the large splat texture up close.</summary>
        public static Texture2D Detail(int res, int seed)
        {
            Texture2D tex = NewTex(res, true);
            Color[] px = new Color[res * res];
            for (int j = 0; j < res; j++)
            {
                for (int i = 0; i < res; i++)
                {
                    float u = (i + 0.5f) / res;
                    float v = (j + 0.5f) / res;
                    float n = Noise.Fbm(u * 24f, v * 24f, 4, seed) * 0.6f + Noise.Fbm(u * 90f, v * 90f, 2, seed + 4) * 0.4f;
                    px[j * res + i] = new Color(n, n, n, 1f);
                }
            }
            tex.SetPixels(px);
            tex.Apply(true);
            return tex;
        }
    }
}
