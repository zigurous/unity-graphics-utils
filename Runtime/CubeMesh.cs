using UnityEngine;

namespace Zigurous.Graphics
{
    /// <summary>
    /// Creates a procedural cube mesh and applies it to a mesh filter.
    /// </summary>
    [AddComponentMenu("Zigurous/Graphics/Cube Mesh")]
    [HelpURL("https://docs.zigurous.com/com.zigurous.graphics/api/Zigurous.Graphics/CubeMesh")]
    public sealed class CubeMesh : ProceduralMeshBehaviour
    {
        private static Mesh m_SharedMesh;

        /// <summary>
        /// A cube mesh that can be shared across many objects (Read only).
        /// </summary>
        /// <returns>A shared cube mesh instance.</returns>
        public static Mesh shared
        {
            get
            {
                if (m_SharedMesh == null)
                {
                    GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);

                    if (Application.isPlaying) {
                        m_SharedMesh = cube.GetComponent<MeshFilter>().mesh.Copy();
                    } else {
                        m_SharedMesh = cube.GetComponent<MeshFilter>().sharedMesh.Copy();
                    }

                    DestroyImmediate(cube);
                }

                return m_SharedMesh;
            }
        }

        /// <summary>
        /// The triangles of the cube (Read only).
        /// </summary>
        public static readonly int[] triangles = {
             0,  2,  3,
             0,  3,  1,
             8,  4,  5,
             8,  5,  9,
            10,  6,  7,
            10,  7, 11,
            12, 13, 14,
            12, 14, 15,
            16, 17, 18,
            16, 18, 19,
            20, 21, 22,
            20, 22, 23,
        };

        /// <summary>
        /// The corners of the cube (Read only).
        /// </summary>
        public static readonly Vector3[] corners = {
            new( 0.5f, -0.5f,  0.5f),
            new(-0.5f, -0.5f,  0.5f),
            new( 0.5f,  0.5f,  0.5f),
            new(-0.5f,  0.5f,  0.5f),
            new( 0.5f,  0.5f, -0.5f),
            new(-0.5f,  0.5f, -0.5f),
            new( 0.5f, -0.5f, -0.5f),
            new(-0.5f, -0.5f, -0.5f),
        };

        /// <summary>
        /// The verticies of the cube (Read only).
        /// </summary>
        public static readonly Vector3[] vertices = {
            corners[0], corners[1], corners[2], corners[3], // Front
            corners[4], corners[5], corners[6], corners[7], // Back
            corners[2], corners[3], corners[4], corners[5], // Top
            corners[6], corners[0], corners[1], corners[7], // Bottom
            corners[1], corners[3], corners[5], corners[7], // Left
            corners[6], corners[4], corners[2], corners[0], // Right
        };

        /// <summary>
        /// The UV coordinates of the cube (Read only).
        /// </summary>
        public static readonly Vector2[] uv = {
            new(0, 0), new(1, 0), new(0, 1), new(1, 1), // Front
            new(0, 1), new(1, 1), new(0, 1), new(1, 1), // Back
            new(0, 0), new(1, 0), new(0, 0), new(1, 0), // Top
            new(0, 0), new(0, 1), new(1, 1), new(1, 0), // Bottom
            new(0, 0), new(0, 1), new(1, 1), new(1, 0), // Left
            new(0, 0), new(0, 1), new(1, 1), new(1, 0), // Right
        };

        /// <inheritdoc/>
        public override Mesh Create()
        {
            Mesh mesh = CubeMesh.shared.Copy();
            mesh.name = "Cube";
            return mesh;
        }

    }

}
