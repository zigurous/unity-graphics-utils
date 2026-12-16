using UnityEngine;

namespace Zigurous.Graphics
{
    /// <summary>
    /// Creates a procedural ramp mesh and applies it to a mesh filter.
    /// </summary>
    [AddComponentMenu("Zigurous/Graphics/Ramp Mesh")]
    [HelpURL("https://docs.zigurous.com/com.zigurous.graphics/api/Zigurous.Graphics/RampMesh")]
    public sealed class RampMesh : ProceduralMeshBehaviour
    {
        [Delayed] public float length = 1f;

        /// <inheritdoc/>
        public override Mesh Create()
        {
            Vector3[] corners = {
                new Vector3( 0.5f, -0.5f,  0.5f),
                new Vector3(-0.5f, -0.5f,  0.5f),
                new Vector3( 0.5f,  0.5f,  0.5f) - (Vector3.up * (1f - length)),
                new Vector3(-0.5f,  0.5f,  0.5f) - (Vector3.up * (1f - length)),
                new Vector3( 0.5f,  0.5f, -0.5f) +  Vector3.down,
                new Vector3(-0.5f,  0.5f, -0.5f) +  Vector3.down,
                new Vector3( 0.5f, -0.5f, -0.5f),
                new Vector3(-0.5f, -0.5f, -0.5f),
            };

            Mesh mesh = CubeMesh.shared.Copy();
            mesh.name = "Ramp";
            mesh.subMeshCount = 5;

            mesh.vertices = new Vector3[] {
                corners[0], corners[1], corners[2], corners[3], // Front
                corners[4], corners[5], corners[6], corners[7], // Back
                corners[2], corners[3], corners[4], corners[5], // Top
                corners[6], corners[0], corners[1], corners[7], // Bottom
                corners[1], corners[3], corners[5], corners[7], // Left
                corners[6], corners[4], corners[2], corners[0], // Right
            };

            mesh.SetTriangles(CubeMesh6.trianglesRight, 0, false);
            mesh.SetTriangles(CubeMesh6.trianglesLeft, 1, false);
            mesh.SetTriangles(CubeMesh6.trianglesTop, 2, false);
            mesh.SetTriangles(CubeMesh6.trianglesBottom, 3, false);
            mesh.SetTriangles(CubeMesh6.trianglesFront, 4, false);

            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            return mesh;
        }

    }

}
