using UnityEditor;
using UnityEditor.AI;
using UnityEngine;

public static class BakeNavMeshAction
{
    [MenuItem("FPS/Bake NavMesh Now")]
    public static void Bake()
    {
        Debug.Log("Iniciando Setup de NavMesh automático...");
        
        // Buscar TODOS los MeshRenderers de la escena que no sean del jugador y marcarlos como estáticos
        var renders = Object.FindObjectsOfType<MeshRenderer>();
        int count = 0;
        foreach (var r in renders)
        {
            if (r.gameObject.CompareTag("Player") || r.GetComponentInParent<ControladorJugador>() != null) continue;
            
            GameObjectUtility.SetStaticEditorFlags(r.gameObject, StaticEditorFlags.NavigationStatic);
            count++;
        }
        Debug.Log($"Marcados {count} objetos como Navigation Static.");

        Debug.Log("Iniciando Bake...");
        NavMeshBuilder.ClearAllNavMeshes();
        NavMeshBuilder.BuildNavMesh();
        Debug.Log("¡Bake de NavMesh completado!");
        Debug.Log("¡Bake de NavMesh completado!");
    }
}
