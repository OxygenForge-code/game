using UnityEngine;

namespace VerdantHollow
{
    /// <summary>Shared materials. Built once from generated textures.</summary>
    public static class Mats
    {
        public static Material Terrain;
        public static Material Bark;
        public static Material Rock;
        public static Material Wood;
        public static Material Foliage;
        public static Material Grass;
        public static Material Water;
        public static Material Rain;
        public static Material Flame;
        public static Material Cloth;
        public static Material Animal;

        public static void Init(HeightField hf, int seed)
        {
            if (Terrain != null) return;

            Texture2D albedo = ProcTexture.TerrainAlbedo(hf, 1024, seed);
            Texture2D normal = ProcTexture.TerrainNormal(hf, 1024, 3.2f);
            Texture2D detail = ProcTexture.Detail(512, seed + 5);
            Texture2D bark = ProcTexture.Bark(512, seed + 7);
            Texture2D rock = ProcTexture.Rock(512, seed + 9);

            Terrain = new Material(Shader.Find("Verdant/Terrain"));
            Terrain.SetTexture("_MainTex", albedo);
            Terrain.SetTexture("_BumpMap", normal);
            Terrain.SetTexture("_DetailTex", detail);
            Terrain.SetFloat("_DetailScale", 120f);
            Terrain.SetFloat("_BumpStrength", 1.35f);
            Terrain.EnableKeyword("_NORMALMAP");

            Bark = Lit(bark, new Color(0.86f, 0.84f, 0.80f), 0.10f);
            Rock = Lit(rock, new Color(0.92f, 0.92f, 0.90f), 0.14f);
            Wood = Lit(bark, new Color(1.35f, 1.25f, 1.05f), 0.12f);
            Cloth = Lit(null, new Color(0.42f, 0.38f, 0.30f), 0.08f);

            Foliage = new Material(Shader.Find("Verdant/Foliage"));
            Foliage.SetFloat("_SwayAmount", 0.05f);
            Foliage.SetFloat("_SwaySpeed", 0.9f);
            Foliage.SetFloat("_Smoothness", 0.10f);

            Animal = new Material(Shader.Find("Verdant/Foliage"));
            Animal.SetFloat("_SwayAmount", 0f);
            Animal.SetFloat("_Smoothness", 0.18f);

            Grass = new Material(Shader.Find("Verdant/Foliage"));
            Grass.SetFloat("_SwayAmount", 0.16f);
            Grass.SetFloat("_SwaySpeed", 1.6f);
            Grass.SetFloat("_Smoothness", 0.08f);

            Water = new Material(Shader.Find("Verdant/Water"));
            Water.SetColor("_Color", new Color(0.13f, 0.21f, 0.23f, 0.80f));

            Rain = new Material(Shader.Find("Verdant/Rain"));
            Flame = new Material(Shader.Find("Verdant/Flame"));
        }

        static Material Lit(Texture2D tex, Color tint, float smoothness)
        {
            Material m = new Material(Shader.Find("Verdant/Lit"));
            if (tex != null) m.SetTexture("_MainTex", tex);
            m.SetColor("_Color", tint);
            m.SetFloat("_Smoothness", smoothness);
            return m;
        }

        public static GameObject Make(string name, Mesh mesh, Material mat, Transform parent, bool castShadows)
        {
            GameObject go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            MeshFilter mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = mesh;
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = castShadows
                ? UnityEngine.Rendering.ShadowCastingMode.On
                : UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = true;
            return go;
        }
    }
}
