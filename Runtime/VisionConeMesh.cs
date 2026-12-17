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
            Mesh mesh = new()
            {
                name = "Cone",
                subMeshCount = 2,
            };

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

            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.uv = uvs;
            mesh.SetTriangles(triangles, 0, false);
            mesh.SetTriangles(ReversedTriangles(triangles), 1, false);
            mesh.RecalculateBounds();

            return mesh;
        }

        private int[] ReversedTriangles(int[] triangles)
        {
            int[] reversed = new int[triangles.Length];
            System.Array.Copy(triangles, reversed, triangles.Length);

            for (int i = 0; i < reversed.Length; i += 3)
            {
                int temp = reversed[i];
                reversed[i] = reversed[i + 1];
                reversed[i + 1] = temp;
            }

            return reversed;
        }

    }

}
