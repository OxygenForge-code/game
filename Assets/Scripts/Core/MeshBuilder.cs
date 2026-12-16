using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace VerdantHollow
{
    /// <summary>
    /// Small triangle-soup builder. Every mesh in the game is generated at runtime, so
    /// this is the only "model file" the project has.
    /// Normals are always supplied explicitly; all custom shaders render double sided.
    /// </summary>
    public class MeshBuilder
    {
        readonly List<Vector3> verts = new List<Vector3>(4096);
        readonly List<Vector3> norms = new List<Vector3>(4096);
        readonly List<Vector2> uvs = new List<Vector2>(4096);
        readonly List<Color> cols = new List<Color>(4096);
        readonly List<int> tris = new List<int>(8192);

        public int VertexCount { get { return verts.Count; } }
        public bool IsEmpty { get { return tris.Count == 0; } }

        public void Clear()
        {
            verts.Clear(); norms.Clear(); uvs.Clear(); cols.Clear(); tris.Clear();
        }

        public void Tri(Vector3 a, Vector3 b, Vector3 c, Vector3 na, Vector3 nb, Vector3 nc, Color col, Vector2 ua, Vector2 ub, Vector2 uc)
        {
            int i = verts.Count;
            verts.Add(a); verts.Add(b); verts.Add(c);
            norms.Add(na); norms.Add(nb); norms.Add(nc);
            uvs.Add(ua); uvs.Add(ub); uvs.Add(uc);
            cols.Add(col); cols.Add(col); cols.Add(col);
            tris.Add(i); tris.Add(i + 1); tris.Add(i + 2);
        }

        public void TriC(Vector3 a, Vector3 b, Vector3 c, Vector3 na, Vector3 nb, Vector3 nc, Color ca, Color cb, Color cc, Vector2 ua, Vector2 ub, Vector2 uc)
        {
            int i = verts.Count;
            verts.Add(a); verts.Add(b); verts.Add(c);
            norms.Add(na); norms.Add(nb); norms.Add(nc);
            uvs.Add(ua); uvs.Add(ub); uvs.Add(uc);
            cols.Add(ca); cols.Add(cb); cols.Add(cc);
            tris.Add(i); tris.Add(i + 1); tris.Add(i + 2);
        }

        public void TriAuto(Vector3 a, Vector3 b, Vector3 c, Color col)
        {
            Vector3 n = Vector3.Cross(b - a, c - a);
            if (n.sqrMagnitude < 1e-12f) return;
            n = n.normalized;
            Tri(a, b, c, n, n, n, col, Vector2.zero, Vector2.right, Vector2.up);
        }

        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color col)
        {
            Vector3 n = Vector3.Cross(b - a, c - a);
            if (n.sqrMagnitude < 1e-12f) n = Vector3.up;
            n = n.normalized;
            Tri(a, b, c, n, n, n, col, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f));
            Tri(a, c, d, n, n, n, col, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0f, 1f));
        }

        public void QuadN(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 na, Vector3 nb, Vector3 nc, Vector3 nd, Color col)
        {
            Tri(a, b, c, na, nb, nc, col, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f));
            Tri(a, c, d, na, nc, nd, col, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0f, 1f));
        }

        /// <summary>Tapered cylinder between two points. Used for trunks, branches and poles.</summary>
        public void Cylinder(Vector3 p0, Vector3 p1, float r0, float r1, int sides, Color col, bool cap)
        {
            Vector3 axis = (p1 - p0).normalized;
            Vector3 up = Mathf.Abs(axis.y) > 0.9f ? Vector3.forward : Vector3.up;
            Vector3 right = Vector3.Cross(up, axis).normalized;
            Vector3 fwd = Vector3.Cross(axis, right).normalized;

            for (int i = 0; i < sides; i++)
            {
                float a0 = i * Mathf.PI * 2f / sides;
                float a1 = (i + 1) * Mathf.PI * 2f / sides;
                Vector3 d0 = right * Mathf.Cos(a0) + fwd * Mathf.Sin(a0);
                Vector3 d1 = right * Mathf.Cos(a1) + fwd * Mathf.Sin(a1);

                Vector3 b0 = p0 + d0 * r0;
                Vector3 b1 = p0 + d1 * r0;
                Vector3 t0 = p1 + d0 * r1;
                Vector3 t1 = p1 + d1 * r1;

                Vector2 u0 = new Vector2(i / (float)sides, 0f);
                Vector2 u1 = new Vector2((i + 1) / (float)sides, 0f);
                Vector2 v0 = new Vector2(i / (float)sides, 1f);
                Vector2 v1 = new Vector2((i + 1) / (float)sides, 1f);

                Tri(b0, b1, t1, d0, d1, d1, col, u0, u1, v1);
                Tri(b0, t1, t0, d0, d1, d0, col, u0, v1, v0);

                if (cap && r1 > 0.0005f)
                {
                    Tri(p1, t1, t0, axis, axis, axis, col,
                        new Vector2(0.5f, 0.5f), new Vector2(0.5f + d1.x * 0.5f, 0.5f + d1.z * 0.5f),
                        new Vector2(0.5f + d0.x * 0.5f, 0.5f + d0.z * 0.5f));
                }
            }
        }

        /// <summary>Deformed octahedron. Cheap organic blob for canopies, rocks and bushes.</summary>
        public void Blob(Vector3 center, float radius, int seed, float squashY, Color colA, Color colB, float rough, int subdivisions)
        {
            Vector3[] dirs = OctahedronDirs();
            int[] idx = OctahedronTris();
            Vector3[] pts = dirs;
            int[] faces = idx;

            for (int s = 0; s < subdivisions; s++)
            {
                List<Vector3> np = new List<Vector3>(faces.Length * 2);
                List<int> nf = new List<int>(faces.Length * 4);
                Dictionary<long, int> mid = new Dictionary<long, int>();

                for (int f = 0; f < faces.Length; f += 3)
                {
                    int i0 = faces[f], i1 = faces[f + 1], i2 = faces[f + 2];
                    int m01 = Midpoint(np, mid, pts, i0, i1);
                    int m12 = Midpoint(np, mid, pts, i1, i2);
                    int m20 = Midpoint(np, mid, pts, i2, i0);
                    nf.Add(i0); nf.Add(m01); nf.Add(m20);
                    nf.Add(i1); nf.Add(m12); nf.Add(m01);
                    nf.Add(i2); nf.Add(m20); nf.Add(m12);
                    nf.Add(m01); nf.Add(m12); nf.Add(m20);
                }
                pts = np.ToArray();
                faces = nf.ToArray();
            }

            Vector3[] world = new Vector3[pts.Length];
            for (int i = 0; i < pts.Length; i++)
            {
                Vector3 d = pts[i];
                float n = Noise.Fbm(d.x * 2.2f + seed * 0.37f, d.z * 2.2f + d.y * 1.7f + seed * 0.11f, 2, seed);
                float r = radius * (1f + (n - 0.5f) * 2f * rough);
                world[i] = center + new Vector3(d.x * r, d.y * r * squashY, d.z * r);
            }

            for (int f = 0; f < faces.Length; f += 3)
            {
                int i0 = faces[f], i1 = faces[f + 1], i2 = faces[f + 2];
                Vector3 a = world[i0], b = world[i1], c = world[i2];
                Vector3 n0 = (a - center).normalized;
                Vector3 n1 = (b - center).normalized;
                Vector3 n2 = (c - center).normalized;
                float t0 = Mathf.Clamp01((pts[i0].y + 1f) * 0.5f);
                float t1 = Mathf.Clamp01((pts[i1].y + 1f) * 0.5f);
                float t2 = Mathf.Clamp01((pts[i2].y + 1f) * 0.5f);
                Tri(a, b, c, n0, n1, n2, Color.Lerp(colA, colB, (t0 + t1 + t2) / 3f),
                    SphereUV(pts[i0]), SphereUV(pts[i1]), SphereUV(pts[i2]));
            }
        }

        static Vector2 SphereUV(Vector3 d)
        {
            return new Vector2(Mathf.Atan2(d.z, d.x) / (Mathf.PI * 2f) + 0.5f, d.y * 0.5f + 0.5f);
        }

        static int Midpoint(List<Vector3> pts, Dictionary<long, int> cache, Vector3[] src, int a, int b)
        {
            long key = a < b ? ((long)a << 32) + b : ((long)b << 32) + a;
            int found;
            if (cache.TryGetValue(key, out found)) return found;
            Vector3 m = (src[a] + src[b]).normalized;
            pts.Add(m);
            int idx = pts.Count - 1;
            cache[key] = idx;
            return idx;
        }

        static Vector3[] OctahedronDirs()
        {
            return new Vector3[]
            {
                new Vector3(0f, 1f, 0f), new Vector3(1f, 0f, 0f), new Vector3(0f, 0f, 1f),
                new Vector3(-1f, 0f, 0f), new Vector3(0f, 0f, -1f), new Vector3(0f, -1f, 0f)
            };
        }

        static int[] OctahedronTris()
        {
            return new int[]
            {
                0, 1, 2, 0, 2, 3, 0, 3, 4, 0, 4, 1,
                5, 2, 1, 5, 3, 2, 5, 4, 3, 5, 1, 4
            };
        }

        public void Box(Vector3 center, Vector3 half, Quaternion rot, Color col)
        {
            Vector3[] p = new Vector3[8];
            int k = 0;
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sy = -1; sy <= 1; sy += 2)
                    for (int sz = -1; sz <= 1; sz += 2)
                        p[k++] = center + rot * new Vector3(half.x * sx, half.y * sy, half.z * sz);

            // 0:(-,-,-) 1:(-,-,+) 2:(-,+,-) 3:(-,+,+) 4:(+,-,-) 5:(+,-,+) 6:(+,+,-) 7:(+,+,+)
            QuadN(p[0], p[2], p[3], p[1], rot * Vector3.left, rot * Vector3.left, rot * Vector3.left, rot * Vector3.left, col);
            QuadN(p[5], p[7], p[6], p[4], rot * Vector3.right, rot * Vector3.right, rot * Vector3.right, rot * Vector3.right, col);
            QuadN(p[1], p[3], p[7], p[5], rot * Vector3.forward, rot * Vector3.forward, rot * Vector3.forward, rot * Vector3.forward, col);
            QuadN(p[4], p[6], p[2], p[0], rot * Vector3.back, rot * Vector3.back, rot * Vector3.back, rot * Vector3.back, col);
            QuadN(p[2], p[6], p[7], p[3], rot * Vector3.up, rot * Vector3.up, rot * Vector3.up, rot * Vector3.up, col);
            QuadN(p[0], p[1], p[5], p[4], rot * Vector3.down, rot * Vector3.down, rot * Vector3.down, rot * Vector3.down, col);
        }

        public void Append(Mesh mesh, Matrix4x4 m, Color tint)
        {
            Vector3[] mv = mesh.vertices;
            Vector3[] mn = mesh.normals;
            Vector2[] mu = mesh.uv;
            Color[] mc = mesh.colors;
            int[] mt = mesh.triangles;
            int offset = verts.Count;

            Matrix4x4 nm = m.inverse.transpose;
            for (int i = 0; i < mv.Length; i++)
            {
                verts.Add(m.MultiplyPoint3x4(mv[i]));
                norms.Add((nm.MultiplyVector(mn[i])).normalized);
                uvs.Add(mu.Length > i ? mu[i] : Vector2.zero);
                cols.Add(mc.Length > i ? mc[i] * tint : tint);
            }
            for (int i = 0; i < mt.Length; i++) tris.Add(offset + mt[i]);
        }

        public Mesh Build(string name)
        {
            Mesh mesh = new Mesh();
            mesh.name = name;
            if (verts.Count > 65000) mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(verts);
            mesh.SetNormals(norms);
            mesh.SetUVs(0, uvs);
            mesh.SetColors(cols);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
