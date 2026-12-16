using UnityEngine;

namespace Zigurous.Graphics
{
    /// <summary>
    /// Creates a procedural mesh at runtime and applies it to a mesh filter.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(MeshFilter))]
    public abstract class ProceduralMeshBehaviour : MonoBehaviour
    {
        private void Awake()
        {
            Apply();
        }

        private void OnValidate()
        {
            Apply();
        }

        /// <summary>
        /// Creates a new instance of the procedural mesh and applies it to the
        /// mesh filter.
        /// </summary>
        public void Apply()
        {
            MeshFilter filter = GetComponent<MeshFilter>();

            if (Application.isPlaying) {
                filter.mesh = Create();
            } else {
                filter.sharedMesh = Create();
            }
        }

        /// <summary>
        /// Creates a new instance of the procedural mesh.
        /// </summary>
        /// <returns>The new mesh object.</returns>
        public abstract Mesh Create();

    }

}
