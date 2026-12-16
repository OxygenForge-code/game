using UnityEngine;
using UnityEngine.Rendering;

namespace VerdantHollow
{
    /// <summary>Builds the whole valley from a seed. No scene file, no imported assets.</summary>
    public static class WorldBuilder
    {
        public static Valley Build(int seed)
        {
            Valley v = new Valley();
            v.Field = new HeightField(seed, 800f, 384);
            Mats.Init(v.Field, seed);
            v.Root = Go.NewT("Valley", null);

            BuildTerrain(v);
            BuildWater(v);
            Scatter.Build(v);
            BuildCamp(v);
            BuildSignal(v);
            BuildCrossing(v);
            BuildCairn(v);
            Wildlife.Spawn(v);

            return v;
        }

        static void BuildTerrain(Valley v)
        {
            HeightField hf = v.Field;
            int seg = hf.Seg;
            int n = seg + 1;
            Vector3[] verts = new Vector3[n * n];
            Vector3[] normals = new Vector3[n * n];
            Vector2[] uv = new Vector2[n * n];

            for (int j = 0; j < n; j++)
            {
                float z = -hf.Size * 0.5f + j * hf.Cell;
                for (int i = 0; i < n; i++)
                {
                    float x = -hf.Size * 0.5f + i * hf.Cell;
                    int idx = j * n + i;
                    verts[idx] = new Vector3(x, hf.Heights[idx], z);
                    normals[idx] = hf.SampleNormal(x, z);
                    uv[idx] = new Vector2(i / (float)seg, j / (float)seg);
                }
            }

            int[] tris = new int[seg * seg * 6];
            int t = 0;
            for (int j = 0; j < seg; j++)
            {
                for (int i = 0; i < seg; i++)
                {
                    int i0 = j * n + i;
                    int i1 = i0 + 1;
                    int i2 = i0 + n;
                    int i3 = i2 + 1;
                    tris[t++] = i0; tris[t++] = i2; tris[t++] = i1;
                    tris[t++] = i1; tris[t++] = i2; tris[t++] = i3;
                }
            }

            Mesh mesh = new Mesh();
            mesh.name = "terrain";
            mesh.indexFormat = IndexFormat.UInt32;
            mesh.vertices = verts;
            mesh.normals = normals;
            mesh.uv = uv;
            mesh.triangles = tris;
            mesh.RecalculateBounds();

            GameObject terrain = Mats.Make("Terrain", mesh, Mats.Terrain, v.Root, true);
            MeshCollider mc = terrain.AddComponent<MeshCollider>();
            mc.sharedMesh = BuildCollisionMesh(hf);
        }

        static Mesh BuildCollisionMesh(HeightField hf)
        {
            int step = 2;
            int seg = hf.Seg / step;
            int n = seg + 1;
            Vector3[] verts = new Vector3[n * n];
            Vector2[] uv = new Vector2[n * n];

            for (int j = 0; j < n; j++)
            {
                float z = -hf.Size * 0.5f + j * step * hf.Cell;
                for (int i = 0; i < n; i++)
                {
                    float x = -hf.Size * 0.5f + i * step * hf.Cell;
                    int idx = j * n + i;
                    verts[idx] = new Vector3(x, hf.SampleHeight(x, z), z);
                    uv[idx] = Vector2.zero;
                }
            }

            int[] tris = new int[seg * seg * 6];
            int t = 0;
            for (int j = 0; j < seg; j++)
            {
                for (int i = 0; i < seg; i++)
                {
                    int i0 = j * n + i;
                    int i1 = i0 + 1;
                    int i2 = i0 + n;
                    int i3 = i2 + 1;
                    tris[t++] = i0; tris[t++] = i2; tris[t++] = i1;
                    tris[t++] = i1; tris[t++] = i2; tris[t++] = i3;
                }
            }

            Mesh mesh = new Mesh();
            mesh.name = "terrain_collision";
            mesh.indexFormat = IndexFormat.UInt32;
            mesh.vertices = verts;
            mesh.uv = uv;
            mesh.triangles = tris;
            mesh.RecalculateBounds();
            return mesh;
        }

        static void BuildWater(Valley v)
        {
            MeshBuilder mb = new MeshBuilder();
            int q = 48;
            float size = 1600f;
            float step = size / q;
            float y = HeightField.WaterLevel;

            for (int j = 0; j < q; j++)
            {
                for (int i = 0; i < q; i++)
                {
                    float x0 = -size * 0.5f + i * step;
                    float z0 = -size * 0.5f + j * step;
                    Vector3 a = new Vector3(x0, y, z0);
                    Vector3 b = new Vector3(x0 + step, y, z0);
                    Vector3 c = new Vector3(x0 + step, y, z0 + step);
                    Vector3 d = new Vector3(x0, y, z0 + step);
                    mb.Quad(a, b, c, d, Color.white);
                }
            }

            GameObject water = Mats.Make("Water", mb.Build("water"), Mats.Water, v.Root, false);
            MeshRenderer mr = water.GetComponent<MeshRenderer>();
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
            v.WaterSurface = water;
        }

        static void BuildCamp(Valley v)
        {
            Vector3 camp = v.Field.Camp;

            MeshBuilder ring = new MeshBuilder();
            ProcMesh.FireRing(ring, camp, 5);
            Mats.Make("FireRing", ring.Build("firering"), Mats.Rock, v.Root, true);

            GameObject fireGo = Go.New("Campfire", v.Root);
            fireGo.transform.position = camp + Vector3.up * 0.1f;
            Campfire fire = fireGo.AddComponent<Campfire>();
            fire.Setup(false);
            v.Fires.Add(fire);
            v.Camp = fire;
            SphereCollider fc = fireGo.AddComponent<SphereCollider>();
            fc.radius = 1.6f;
            fc.center = Vector3.up * 0.4f;
            fc.isTrigger = true;

            // The lean-to frame stands where the old warden left it; the roof is long gone.
            GameObject shelterGo = Go.New("Shelter", v.Root);
            shelterGo.transform.position = v.Ground(camp.x + 6f, camp.z - 1f);
            shelterGo.transform.rotation = Quaternion.Euler(0f, -35f, 0f);
            Shelter shelter = shelterGo.AddComponent<Shelter>();
            shelter.Setup();
            v.Shelter = shelter;

            // The warden's marker waits under the shelter.
            MeshBuilder board = new MeshBuilder();
            ProcMesh.Plank(board, Vector3.zero, Vector3.up * 0.85f, 0.3f, 0.05f,
                new Color(0.62f, 0.50f, 0.32f));
            GameObject marker = Mats.Make("WardenMarker", board.Build("warden_marker"), Mats.Wood, v.Root, false);
            marker.transform.position = camp + new Vector3(6.2f, 0.05f, -1.6f);
            marker.transform.rotation = Quaternion.Euler(70f, -35f, 0f);

            Pickup pickup = marker.AddComponent<Pickup>();
            pickup.ItemId = Items.Marker;
            pickup.Label = "Take the";
            BoxCollider pb = marker.AddComponent<BoxCollider>();
            pb.isTrigger = true;
            pb.size = new Vector3(0.9f, 1.1f, 0.6f);
            pb.center = Vector3.up * 0.45f;

            Vector3 spawn = v.Ground(camp.x + 1.5f, camp.z + 4f);
            v.Spawn = spawn + Vector3.up * 0.1f;
        }

        static void BuildSignal(Valley v)
        {
            Vector3 p = v.FindHighPoint(-95f, 85f, 60f, 70f);
            v.SignalPos = p;

            MeshBuilder ring = new MeshBuilder();
            ProcMesh.FireRing(ring, p, 15);
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI / 3f;
                Vector3 d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                ring.Cylinder(p + d * 1.6f + Vector3.up * 0.1f, p + d * 1.6f + Vector3.up * 0.55f, 0.07f, 0.06f, 6, ProcMesh.Wood, true);
            }
            Mats.Make("SignalRing", ring.Build("signalring"), Mats.Rock, v.Root, true);

            GameObject fireGo = Go.New("SignalFire", v.Root);
            fireGo.transform.position = p + Vector3.up * 0.1f;
            Campfire fire = fireGo.AddComponent<Campfire>();
            fire.Setup(true);
            v.Fires.Add(fire);
            SphereCollider fc = fireGo.AddComponent<SphereCollider>();
            fc.radius = 1.8f;
            fc.center = Vector3.up * 0.4f;
            fc.isTrigger = true;
            v.SignalFire = fire;
        }

        static void BuildCrossing(Valley v)
        {
            float z = -30f;
            float rx = HeightField.RiverCenterX(z);
            v.CrossingPos = new Vector3(rx, HeightField.WaterLevel, z);

            MeshBuilder debris = new MeshBuilder();
            ProcMesh.Plank(debris, new Vector3(rx - 4f, HeightField.WaterLevel + 0.05f, z - 1f),
                         new Vector3(rx + 3f, HeightField.WaterLevel + 0.02f, z + 1.4f), 0.28f, 0.05f, new Color(0.34f, 0.27f, 0.18f));
            ProcMesh.Plank(debris, new Vector3(rx + 1f, HeightField.WaterLevel + 0.04f, z - 2f),
                         new Vector3(rx + 6f, HeightField.WaterLevel + 0.01f, z - 0.2f), 0.28f, 0.05f, new Color(0.30f, 0.24f, 0.16f));
            Mats.Make("BrokenBridge", debris.Build("debris"), Mats.Wood, v.Root, false);

            GameObject site = Go.New("Crossing", v.Root);
            site.transform.position = v.Ground(rx + 9f, z);
            RepairSite repair = site.AddComponent<RepairSite>();
            repair.RiverCenter = v.CrossingPos;
            BoxCollider bc = site.AddComponent<BoxCollider>();
            bc.isTrigger = true;
            bc.size = new Vector3(16f, 6f, 14f);
            bc.center = new Vector3(-6f, 1.5f, 0f);
            v.Crossing = repair;
        }

        static void BuildCairn(Valley v)
        {
            Vector3 p = v.FindHighPoint(65f, 135f, 60f, 80f);
            v.CairnPos = p;

            MeshBuilder mb = new MeshBuilder();
            ProcMesh.Cairn(mb, p, 21);
            Mats.Make("Cairn", mb.Build("cairn"), Mats.Rock, v.Root, true);

            GameObject site = Go.New("CairnSite", v.Root);
            site.transform.position = p;
            MarkerSite marker = site.AddComponent<MarkerSite>();
            SphereCollider sc = site.AddComponent<SphereCollider>();
            sc.radius = 2.2f;
            sc.center = Vector3.up * 0.9f;
            sc.isTrigger = true;
            v.Cairn = marker;
        }
    }
}
