using UnityEngine;

namespace VerdantHollow
{
    /// <summary>
    /// Rain streaks. The mesh is rebuilt around the camera every frame and wraps inside a
    /// box, so the rain follows you without any particle system.
    /// </summary>
    public class RainFx : MonoBehaviour
    {
        const int Drops = 1500;
        const float BoxXZ = 26f;
        const float BoxY = 18f;

        Mesh mesh;
        MeshFilter filter;
        MeshRenderer meshRenderer;
        Vector3[] drops;
        Vector3[] verts;
        Color[] cols;
        int[] tris;
        float intensity;
        float wind;
        System.Random rnd;
        Transform cam;

        public void Setup()
        {
            rnd = new System.Random(4711);
            drops = new Vector3[Drops];
            for (int i = 0; i < Drops; i++)
                drops[i] = new Vector3(Rand(-BoxXZ, BoxXZ), Rand(0f, BoxY), Rand(-BoxXZ, BoxXZ));

            verts = new Vector3[Drops * 4];
            cols = new Color[Drops * 4];
            tris = new int[Drops * 6];
            for (int i = 0; i < Drops; i++)
            {
                int v = i * 4;
                int t = i * 6;
                tris[t] = v; tris[t + 1] = v + 1; tris[t + 2] = v + 2;
                tris[t + 3] = v; tris[t + 4] = v + 2; tris[t + 5] = v + 3;
            }

            mesh = new Mesh();
            mesh.name = "rain";
            mesh.MarkDynamic();
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.vertices = verts;
            mesh.colors = cols;
            mesh.triangles = tris;
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 400f);

            GameObject go = new GameObject("RainMesh");
            go.transform.SetParent(transform, false);
            filter = go.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;
            meshRenderer = go.AddComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = Mats.Rain;
            meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            meshRenderer.receiveShadows = false;
        }

        float Rand(float a, float b)
        {
            return a + (float)rnd.NextDouble() * (b - a);
        }

        public void SetIntensity(float value, float windAmount)
        {
            intensity = value;
            wind = windAmount;
        }

        void Update()
        {
            if (mesh == null) return;
            bool visible = intensity > 0.03f && Camera.main != null;
            if (meshRenderer != null && meshRenderer.enabled != visible) meshRenderer.enabled = visible;
            if (!visible) return;

            if (cam == null) cam = Camera.main.transform;
            Vector3 origin = cam.position;
            float dt = Time.deltaTime;
            float fall = 15f + wind * 8f;
            float drift = (wind - 0.3f) * 7f;
            Vector3 right = cam.right;
            float length = 0.42f + intensity * 0.25f;
            float halfWidth = 0.008f + intensity * 0.006f;
            Color baseColor = new Color(0.80f, 0.86f, 0.92f, 0.16f + intensity * 0.30f);

            for (int i = 0; i < Drops; i++)
            {
                Vector3 d = drops[i];
                d.y -= fall * dt;
                d.x += drift * dt;
                if (d.y < 0f) { d.y += BoxY; d.x = Rand(-BoxXZ, BoxXZ); d.z = Rand(-BoxXZ, BoxXZ); }
                if (d.x > BoxXZ) d.x -= BoxXZ * 2f;
                if (d.x < -BoxXZ) d.x += BoxXZ * 2f;
                drops[i] = d;

                Vector3 p = origin + new Vector3(d.x, d.y - BoxY * 0.45f, d.z);
                Vector3 vel = new Vector3(drift, -fall, 0f).normalized;
                Vector3 a = p;
                Vector3 b = p - vel * length;
                Vector3 side = right * halfWidth;

                int v = i * 4;
                verts[v] = a - side; verts[v + 1] = a + side;
                verts[v + 2] = b + side; verts[v + 3] = b - side;
                cols[v] = baseColor; cols[v + 1] = baseColor;
                cols[v + 2] = new Color(baseColor.r, baseColor.g, baseColor.b, 0.02f);
                cols[v + 3] = cols[v + 2];
            }

            mesh.vertices = verts;
            mesh.colors = cols;
        }
    }
}
