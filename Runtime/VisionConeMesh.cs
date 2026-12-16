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

        [Delayed] public float length = 10f;
        [Delayed] public float fieldOfView = 45f;
        [Delayed] public int subdivisions = 16;

        /// <inheritdoc/>
        public override Mesh Create()
        {
            Mesh mesh = new() { name = "Cone" };

            Vector3[] vertices = new Vector3[subdivisions + 2];
            Vector3[] normals = new Vector3[vertices.Length];
            Vector2[] uvs = new Vector2[vertices.Length];

            int bottomCenterIndex = subdivisions;
            int topApexIndex = subdivisions + 1;

            vertices[bottomCenterIndex] = Vector3.zero;
            normals[bottomCenterIndex] = Vector3.down;
            uvs[bottomCenterIndex] = new Vector2(0.5f, 0.5f);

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
            }

            int[] triangles = new int[subdivisions * 6];
            int triIndex = 0;

            for (int i = 0; i < subdivisions; i++)
            {
                int next = (i + 1) % subdivisions;

                // Side triangle (clockwise winding)
                triangles[triIndex++] = topApexIndex;
                triangles[triIndex++] = next;
                triangles[triIndex++] = i;

                // Bottom cap triangle (clockwise winding facing down)
                triangles[triIndex++] = bottomCenterIndex;
                triangles[triIndex++] = i;
                triangles[triIndex++] = next;
            }

            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.uv = uvs;
            mesh.triangles = triangles;
            mesh.RecalculateBounds();

            return mesh;
        }

    }

}
