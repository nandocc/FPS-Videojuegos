using UnityEditor;
using UnityEngine;
using UnityEditor.AI;

public class AutoBakeNavMesh
{
    [MenuItem("Tools/Bake NavMesh")]
    public static void Bake()
    {
        NavMeshBuilder.BuildNavMesh();
        Debug.Log("NavMesh baked successfully via script.");
    }
}
