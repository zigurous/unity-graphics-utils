using UnityEngine;

namespace Zigurous.Graphics
{
    /// <summary>
    /// Creates a procedural cone mesh based on a vision fov and applies it to a
    /// mesh filter.
    /// </summary>
    [AddComponentMenu("Zigurous/Graphics/Vision Cone Mesh")]
    [HelpURL("https://docs.zigurous.com/com.zigurous.graphics/api/Zigurous.Graphics/VisionConeMesh")]
    public sealed class VisionConeMesh : ProceduralMeshBehaviour
    {
        private const float TAU = 2f * Mathf.PI;

        [Delayed] public float length = 5f;
        [Delayed] public float fieldOfView = 45f;
        [Delayed] public int subdivisions = 16;

        /// <inheritdoc/>
        public override Mesh Create()
        {
            CombineInstance[] combine = new CombineInstance[] {
                new() { mesh = CreateSubmesh(false), transform = Matrix4x4.identity },
                new() { mesh = CreateSubmesh(true), transform = Matrix4x4.identity },
            };

            Mesh cone = new() { name = "Cone" };
            cone.CombineMeshes(combine, false);
            cone.RecalculateBounds();
            return cone;
        }

        private Mesh CreateSubmesh(bool flipped)
        {
            Mesh mesh = new();

            Vector3[] vertices = new Vector3[subdivisions + 1];
            Vector3[] normals = new Vector3[vertices.Length];
            Vector2[] uvs = new Vector2[vertices.Length];

            int topApexIndex = vertices.Length - 1;
            vertices[topApexIndex] = Vector3.up * length;
            normals[topApexIndex] = Vector3.up;
            uvs[topApexIndex] = new Vector2(0.5f, 1f);

            float halfAngle = fieldOfView * 0.5f * Mathf.Deg2Rad;
            float radius = Mathf.Tan(halfAngle) * length;
            float angleStep = TAU / subdivisions;

            for (int i = 0; i < subdivisions; i++)
            {
                float angle = i * angleStep;
                float x = Mathf.Cos(angle) * radius;
                float z = Mathf.Sin(angle) * radius;

                vertices[i] = new Vector3(x, 0f, z);
                normals[i] = new Vector3(x, 0f, z).normalized;
                uvs[i] = new Vector2((float)i / subdivisions, 0f);

                if (flipped) {
                    normals[i] = -normals[i];
                }
            }

            int[] triangles = new int[subdivisions * 3];
            int triIndex = 0;

            for (int i = 0; i < subdivisions; i++)
            {
                // Clockwise winding
                triangles[triIndex++] = topApexIndex;
                triangles[triIndex++] = (i + 1) % subdivisions;
                triangles[triIndex++] = i;
            }

            if (flipped) {
                ReverseTriangles(triangles);
            }

            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.uv = uvs;
            mesh.triangles = triangles;

            return mesh;
        }

        private void ReverseTriangles(int[] triangles)
        {
            for (int i = 0; i < triangles.Length; i += 3)
            {
                int temp = triangles[i];
                triangles[i] = triangles[i + 1];
                triangles[i + 1] = temp;
            }
        }

    }

}
