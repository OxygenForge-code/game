using System.Collections.Generic;
using UnityEngine;

namespace VerdantHollow
{
    /// <summary>Everything the valley owns: terrain, water, props, animals and the story sites.</summary>
    public class Valley
    {
        public HeightField Field;
        public Transform Root;
        public Vector3 Spawn;
        public Vector3 CrossingPos;
        public Vector3 CairnPos;
        public Vector3 SignalPos;
        public GameObject WaterSurface;

        public RepairSite Crossing;
        public MarkerSite Cairn;
        public Campfire SignalFire;
        public Campfire Camp;
        public Shelter Shelter;

        public readonly List<Forageable> Forage = new List<Forageable>();
        public readonly List<Campfire> Fires = new List<Campfire>();
        public readonly List<Animal> Animals = new List<Animal>();

        public float ForestDensity(float x, float z)
        {
            return Noise.Fbm(x * 0.012f, z * 0.012f, 3, Field.Seed + 7);
        }

        public float Height(float x, float z)
        {
            return Field.SampleHeight(x, z);
        }

        public Vector3 Ground(float x, float z)
        {
            return new Vector3(x, Field.SampleHeight(x, z), z);
        }

        /// <summary>Highest walkable spot inside a search disc - used to place the ridge fire and cairn.</summary>
        public Vector3 FindHighPoint(float cx, float cz, float radius, float maxHeight)
        {
            Vector3 best = Ground(cx, cz);
            float step = 8f;
            for (float z = cz - radius; z <= cz + radius; z += step)
            {
                for (float x = cx - radius; x <= cx + radius; x += step)
                {
                    if (!Field.InBounds(x, z, 40f)) continue;
                    if (Vector2.Distance(new Vector2(x, z), new Vector2(cx, cz)) > radius) continue;
                    if (Field.Slope(x, z) > 0.26f) continue;
                    float h = Field.SampleHeight(x, z);
                    if (h > maxHeight) continue;
                    if (h > best.y) best = new Vector3(x, h, z);
                }
            }
            return best;
        }
    }
}
