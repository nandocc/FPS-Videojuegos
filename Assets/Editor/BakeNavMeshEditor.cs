using UnityEditor;
using UnityEngine;
using Unity.AI.Navigation;

public class BakeNavMeshEditor
{
    [MenuItem("Tools/Bake NavMesh Now")]
    public static void BakeNavMesh()
    {
        var surfaces = Object.FindObjectsOfType<NavMeshSurface>();
        if (surfaces.Length == 0)
        {
            Debug.LogError("No NavMeshSurface found in scene!");
            return;
        }
        foreach (var surface in surfaces)
        {
            surface.BuildNavMesh();
            Debug.Log("NavMesh baked on: " + surface.gameObject.name);
        }
        Debug.Log("NavMesh bake complete!");
    }
}
