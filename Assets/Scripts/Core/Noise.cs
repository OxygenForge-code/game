using UnityEngine;

namespace VerdantHollow
{
    /// <summary>
    /// Deterministic value-noise helpers. Everything in the valley is generated from
    /// these functions so a seed always reproduces the same landscape.
    /// </summary>
    public static class Noise
    {
        public static float Hash(int x, int z, int seed)
        {
            unchecked
            {
                int h = x * 374761393 + z * 668265263 + seed * 144665;
                h = (h ^ (h >> 13)) * 1274126177;
                h = h ^ (h >> 16);
                return (h & 0x7FFFFFFF) / 2147483647f;
            }
        }

        public static float Value(float x, float z, int seed)
        {
            int xi = Mathf.FloorToInt(x);
            int zi = Mathf.FloorToInt(z);
            float fx = x - xi;
            float fz = z - zi;
            fx = fx * fx * (3f - 2f * fx);
            fz = fz * fz * (3f - 2f * fz);

            float a = Hash(xi, zi, seed);
            float b = Hash(xi + 1, zi, seed);
            float c = Hash(xi, zi + 1, seed);
            float d = Hash(xi + 1, zi + 1, seed);

            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fz);
        }

        public static float Fbm(float x, float z, int octaves, int seed, float lacunarity, float gain)
        {
            float sum = 0f;
            float amp = 1f;
            float norm = 0f;
            for (int i = 0; i < octaves; i++)
            {
                sum += Value(x, z, seed + i * 31) * amp;
                norm += amp;
                amp *= gain;
                x *= lacunarity;
                z *= lacunarity;
            }
            return sum / norm;
        }

        public static float Fbm(float x, float z, int octaves, int seed)
        {
            return Fbm(x, z, octaves, seed, 2f, 0.5f);
        }

        /// <summary>Ridged multifractal - used for the mountain rim around the valley.</summary>
        public static float Ridged(float x, float z, int octaves, int seed)
        {
            float sum = 0f;
            float amp = 1f;
            float norm = 0f;
            for (int i = 0; i < octaves; i++)
            {
                float v = 1f - Mathf.Abs(Value(x, z, seed + i * 17) * 2f - 1f);
                sum += v * v * amp;
                norm += amp;
                amp *= 0.5f;
                x *= 2.03f;
                z *= 2.03f;
            }
            return sum / norm;
        }

        public static float Smooth(float edge0, float edge1, float x)
        {
            return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(edge0, edge1, x));
        }
    }
}
