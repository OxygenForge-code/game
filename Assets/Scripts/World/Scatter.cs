using System.Collections.Generic;
using UnityEngine;

namespace VerdantHollow
{
    /// <summary>
    /// Places all vegetation. Trees, rocks and grass are merged into a handful of static
    /// meshes; only the plants you can actually touch become separate objects.
    /// </summary>
    public static class Scatter
    {
        public const int TreeCount = 1500;

        public static void Build(Valley v)
        {
            HeightField hf = v.Field;
            System.Random rnd = new System.Random(hf.Seed + 101);

            MeshBuilder trunks = new MeshBuilder();
            MeshBuilder canopy = new MeshBuilder();
            MeshBuilder rocks = new MeshBuilder();
            MeshBuilder grass = new MeshBuilder();

            // ---- trees -------------------------------------------------------
            List<Vector3> spots = new List<Vector3>();
            for (float z = -385f; z <= 385f; z += 7f)
            {
                for (float x = -385f; x <= 385f; x += 7f)
                {
                    float px = x + (float)(rnd.NextDouble() - 0.5) * 6f;
                    float pz = z + (float)(rnd.NextDouble() - 0.5) * 6f;
                    if (!hf.InBounds(px, pz, 22f)) continue;
                    if (hf.Slope(px, pz) > 0.40f) continue;
                    float h = hf.SampleHeight(px, pz);
                    if (h < HeightField.WaterLevel + 1.6f) continue;
                    if (Vector2.Distance(new Vector2(px, pz), new Vector2(hf.Camp.x, hf.Camp.z)) < 20f) continue;

                    float density = v.ForestDensity(px, pz);
                    float chance = Mathf.Clamp01((density - 0.34f) * 2.2f);
                    if (density > 0.72f) chance *= 0.55f;
                    if (h > 70f) chance *= 0.4f;
                    if ((float)rnd.NextDouble() > chance) continue;

                    spots.Add(new Vector3(px, h, pz));
                }
            }

            while (spots.Count > TreeCount)
                spots.RemoveAt(rnd.Next(spots.Count));

            for (int i = 0; i < spots.Count; i++)
            {
                Vector3 p = spots[i];
                float forest = v.ForestDensity(p.x, p.z);
                bool conifer = forest > 0.52f ? rnd.NextDouble() < 0.72 : rnd.NextDouble() < 0.35;
                float height = conifer
                    ? 12f + (float)rnd.NextDouble() * 13f
                    : 8f + (float)rnd.NextDouble() * 9f;
                float radius = 0.16f + (float)rnd.NextDouble() * 0.16f;
                ProcMesh.Tree(trunks, canopy, p, height, radius, hf.Seed + i * 13, conifer);
            }

            // ---- rocks -------------------------------------------------------
            for (int i = 0; i < 320; i++)
            {
                float x = (float)(rnd.NextDouble() - 0.5) * 740f;
                float z = (float)(rnd.NextDouble() - 0.5) * 740f;
                if (hf.Slope(x, z) > 0.55f) continue;
                float h = hf.SampleHeight(x, z);
                if (h < HeightField.WaterLevel - 0.4f) continue;
                float size = 0.35f + (float)rnd.NextDouble() * 1.5f;
                ProcMesh.Rock(rocks, new Vector3(x, h, z), size, hf.Seed + i * 7);
            }

            // ---- grass -------------------------------------------------------
            Color grassBase = new Color(0.115f, 0.160f, 0.070f);
            Color grassTip = new Color(0.300f, 0.375f, 0.145f);
            for (int i = 0; i < 7200; i++)
            {
                float a = (float)rnd.NextDouble() * Mathf.PI * 2f;
                float r = Mathf.Sqrt((float)rnd.NextDouble()) * 165f;
                float x = hf.Camp.x + Mathf.Cos(a) * r;
                float z = hf.Camp.z + Mathf.Sin(a) * r;
                if (hf.Slope(x, z) > 0.34f) continue;
                float h = hf.SampleHeight(x, z);
                if (h < HeightField.WaterLevel + 0.15f) continue;
                if (v.ForestDensity(x, z) > 0.62f) continue;
                ProcMesh.GrassTuft(grass, new Vector3(x, h, z), 0.42f, hf.Seed + i, grassBase, grassTip);
            }

            if (trunks.VertexCount > 0)
            {
                GameObject trees = Mats.Make("Trees", trunks.Build("tree_trunks"), Mats.Bark, v.Root, true);
                Mats.Make("Canopy", canopy.Build("tree_canopy"), Mats.Foliage, v.Root, true);
                MeshCollider mc = trees.AddComponent<MeshCollider>();
                mc.sharedMesh = trees.GetComponent<MeshFilter>().sharedMesh;
            }

            if (rocks.VertexCount > 0)
            {
                GameObject rockGo = Mats.Make("Rocks", rocks.Build("rocks"), Mats.Rock, v.Root, true);
                MeshCollider mc = rockGo.AddComponent<MeshCollider>();
                mc.sharedMesh = rockGo.GetComponent<MeshFilter>().sharedMesh;
            }

            if (grass.VertexCount > 0)
                Mats.Make("Grass", grass.Build("grass"), Mats.Grass, v.Root, false);

            // ---- touchable plants -------------------------------------------
            Mesh berryBush = BuildBushMesh();
            Mesh fernMesh = ProcMesh.FernMesh();
            Mesh chanterelle = ProcMesh.MushroomMesh(new Color(0.93f, 0.63f, 0.18f));
            Mesh falseChanterelle = ProcMesh.MushroomMesh(new Color(0.86f, 0.42f, 0.10f));
            Mesh porcini = ProcMesh.MushroomMesh(new Color(0.58f, 0.42f, 0.26f));
            Mesh mossMesh = BuildMossMesh();
            Mesh stoneMesh = ProcMesh.HandStone();
            Mesh logMesh = ProcMesh.LogMesh();

            for (int i = 0; i < 34; i++)
                SpawnForage(v, rnd, berryBush, Mats.Foliage, Items.Bilberry, 3, "Bilberry", "Gather", 0.55f, 60f, 0.30f, 0.55f);
            for (int i = 0; i < 26; i++)
                SpawnForage(v, rnd, chanterelle, Mats.Foliage, Items.Chanterelle, 2, "Chanterelle", "Gather", 0.14f, 48f, 0.40f, 0.62f);
            for (int i = 0; i < 18; i++)
                SpawnForage(v, rnd, falseChanterelle, Mats.Foliage, Items.FalseChanterelle, 2, "False chanterelle", "Gather", 0.14f, 48f, 0.40f, 0.62f);
            for (int i = 0; i < 16; i++)
                SpawnForage(v, rnd, porcini, Mats.Foliage, Items.Porcini, 1, "Porcini", "Gather", 0.18f, 60f, 0.45f, 0.68f);
            for (int i = 0; i < 26; i++)
                SpawnForage(v, rnd, mossMesh, Mats.Foliage, Items.Moss, 2, "Sphagnum moss", "Gather", 0.20f, 36f, 0.35f, 0.70f);
            for (int i = 0; i < 40; i++)
                SpawnForage(v, rnd, fernMesh, Mats.Foliage, null, 0, "Hard fern", "Examine", 0.30f, 0f, 0.30f, 0.60f);
            for (int i = 0; i < 55; i++)
                SpawnForage(v, rnd, logMesh, Mats.Wood, Items.Stick, 2, null, "Gather", 0.10f, 10f, 0.10f, 0.45f);
            for (int i = 0; i < 34; i++)
                SpawnForage(v, rnd, stoneMesh, Mats.Rock, Items.Stone, 1, null, "Gather", 0.14f, 20f, 0.10f, 0.35f);
            for (int i = 0; i < 20; i++)
                SpawnForage(v, rnd, logMesh, Mats.Wood, Items.Log, 1, null, "Roll over the", 1.7f, 9999f, 0.42f, 0.72f);

            Mesh birchMesh = BuildBirchMesh();
            for (int i = 0; i < 24; i++)
                SpawnForage(v, rnd, birchMesh, Mats.Wood, Items.Bark, 2, null, "Peel bark from the", 1f, 9999f, 0.30f, 0.68f);
        }

        static Mesh BuildBushMesh()
        {
            MeshBuilder mb = new MeshBuilder();
            ProcMesh.Bush(mb, Vector3.zero, 0.55f, 77, true);
            return mb.Build("berry_bush");
        }

        static Mesh BuildBirchMesh()
        {
            MeshBuilder mb = new MeshBuilder();
            Color pale = new Color(0.74f, 0.72f, 0.66f);
            Color dark = new Color(0.34f, 0.30f, 0.26f);
            mb.Cylinder(Vector3.zero, Vector3.up * 1.35f, 0.10f, 0.07f, 7, pale, false);
            mb.Blob(Vector3.up * 0.75f, 0.11f, 55, 1.4f, dark, pale, 0.12f, 1);
            mb.Blob(Vector3.up * 1.05f, 0.09f, 57, 1.4f, dark, pale, 0.12f, 1);
            return mb.Build("birch");
        }

        static Mesh BuildMossMesh()
        {
            MeshBuilder mb = new MeshBuilder();
            mb.Blob(Vector3.up * 0.06f, 0.30f, 91, 0.32f, new Color(0.10f, 0.19f, 0.07f), new Color(0.26f, 0.40f, 0.15f), 0.35f, 1);
            return mb.Build("moss");
        }

        static void SpawnForage(Valley v, System.Random rnd, Mesh mesh, Material mat, string itemId, int amount,
            string species, string verb, float scale, float regrow, float minForest, float maxForest)
        {
            HeightField hf = v.Field;
            for (int tries = 0; tries < 60; tries++)
            {
                float x = hf.Camp.x + (float)(rnd.NextDouble() - 0.5) * 300f;
                float z = hf.Camp.z + (float)(rnd.NextDouble() - 0.5) * 300f;
                if (!hf.InBounds(x, z, 30f)) continue;
                if (hf.Slope(x, z) > 0.30f) continue;
                float h = hf.SampleHeight(x, z);
                if (h < HeightField.WaterLevel + 0.5f) continue;
                if (Vector2.Distance(new Vector2(x, z), new Vector2(hf.Camp.x, hf.Camp.z)) < 6f) continue;

                float forest = v.ForestDensity(x, z);
                if (forest < minForest || forest > maxForest) continue;

                GameObject go = Mats.Make("Forage", mesh, mat, v.Root, false);
                go.transform.position = new Vector3(x, h, z);
                go.transform.rotation = Quaternion.Euler(0f, (float)rnd.NextDouble() * 360f, 0f);
                go.transform.localScale = Vector3.one * scale;

                SphereCollider col = go.AddComponent<SphereCollider>();
                col.radius = 0.55f / Mathf.Max(0.2f, scale);
                col.isTrigger = true;
                col.center = new Vector3(0f, 0.6f, 0f);

                Forageable f = go.AddComponent<Forageable>();
                f.Setup(itemId, amount, species, verb, regrow);

                v.Forage.Add(f);
                break;
            }
        }
    }
}
