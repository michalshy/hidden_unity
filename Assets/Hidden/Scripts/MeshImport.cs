using Scopa;
using UnityEngine;

public class MeshImport : MonoBehaviour, IScopaEntityImport
{
    public void OnEntityImport( ScopaEntityData entityData )
    {
        var meshFilter = GetComponent<MeshFilter>();
        var actual = meshFilter.sharedMesh;
        var collider = gameObject.AddComponent<MeshCollider>();
        collider.sharedMesh = actual;
    }
}
