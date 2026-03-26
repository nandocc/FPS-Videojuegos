using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SetupLevel1WoodlandEditor
{
    private const string ScenePath = "Assets/Small Hearth Studios/Low_Poly_Winter_Cabin/Scenes/Woodland_Cabin.unity";

    [MenuItem("FPS/Level1/Configurar Woodland Cabin")]
    public static void ConfigurarLevel1()
    {
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            player = Object.FindObjectOfType<ControladorJugador>()?.gameObject;
        }

        if (player == null)
        {
            Debug.Log("No se encontró Player. Creando uno básico...");
            player = new GameObject("Player");
            player.tag = "Player";
            player.transform.position = new Vector3(0, 1.5f, 0);
            
            player.AddComponent<CharacterController>();
            player.AddComponent<ControladorJugador>();
            player.AddComponent<DisparoJugador>();
            player.AddComponent<GestorArmas>();
            
            GameObject mainCam = GameObject.Find("Main Camera");
            if (mainCam != null)
            {
                mainCam.transform.SetParent(player.transform);
                mainCam.transform.localPosition = new Vector3(0, 0.6f, 0);
                player.GetComponent<ControladorJugador>().camaraJugador = mainCam.GetComponent<Camera>();
            }
        }

        SaludJugador salud = player.GetComponent<SaludJugador>();
        if (salud == null) salud = player.AddComponent<SaludJugador>();

        GameObject root = ObtenerOCrear("Level1_AutoSetup");
        GameObject contenedorEnemigos = ObtenerOCrear("Level1_Enemies");
        contenedorEnemigos.transform.SetParent(root.transform);

        GameObject respawn = ObtenerOCrear("PlayerRespawn");
        respawn.transform.position = player.transform.position;
        respawn.transform.rotation = player.transform.rotation;
        respawn.transform.SetParent(root.transform);

        GameObject spawnsRoot = ObtenerOCrear("SpawnPoints_Level1");
        spawnsRoot.transform.SetParent(root.transform);

        Transform[] puntosSpawn = CrearPuntosSpawnEnCirculo(player.transform.position, spawnsRoot.transform, 8, 18f);

        SistemaOlaZombies sistema = root.GetComponent<SistemaOlaZombies>();
        if (sistema == null) sistema = root.AddComponent<SistemaOlaZombies>();
        sistema.cantidadEnemigos = 15;
        sistema.tiempoEntreSpawns = 0.35f;
        sistema.retrasoInicial = 1.5f;
        sistema.puntosSpawn = puntosSpawn;
        sistema.contenedorEnemigos = contenedorEnemigos.transform;
        sistema.prefabsZombie = CargarPrefabsZombie();

        Level1Director director = root.GetComponent<Level1Director>();
        if (director == null) director = root.AddComponent<Level1Director>();
        director.nombreEscenaObjetivo = "Woodland_Cabin";
        director.tiempoSupervivencia = 60f;
        director.retrasoRespawn = 2f;
        director.saludJugador = salud;
        director.puntoRespawnJugador = respawn.transform;
        director.sistemaOlas = sistema;

        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();

        Debug.Log("Level1 configurado en Woodland_Cabin: ola de 15, respawn y supervivencia 60s.");
    }

    private static Transform[] CrearPuntosSpawnEnCirculo(Vector3 centro, Transform parent, int cantidad, float radio)
    {
        List<Transform> puntos = new List<Transform>(cantidad);
        for (int i = 0; i < cantidad; i++)
        {
            float angulo = (Mathf.PI * 2f / cantidad) * i;
            Vector3 plano = new Vector3(Mathf.Cos(angulo), 0f, Mathf.Sin(angulo)) * radio;
            Vector3 candidato = centro + plano + Vector3.up * 25f;

            if (Physics.Raycast(candidato, Vector3.down, out RaycastHit hit, 100f))
            {
                candidato = hit.point + Vector3.up * 0.1f;
            }
            else
            {
                candidato = centro + plano;
            }

            GameObject punto = ObtenerOCrear("Spawn_" + (i + 1).ToString("00"));
            punto.transform.position = candidato;
            punto.transform.rotation = Quaternion.identity;
            punto.transform.SetParent(parent);
            puntos.Add(punto.transform);
        }

        return puntos.ToArray();
    }

    private static GameObject[] CargarPrefabsZombie()
    {
        string[] rutas =
        {
            "Assets/Synty/PolygonStarter/Prefabs/Characters/SM_Chr_Male_01.prefab",
            "Assets/Synty/PolygonStarter/Prefabs/Characters/SM_Chr_Female_01.prefab",
            "Assets/Synty/PolygonStarter/Prefabs/Characters/SM_Bean_Cop_01.prefab",
            "Assets/Synty/PolygonStarter/Prefabs/Characters/SM_Bean_Cowboy_01.prefab"
        };

        List<GameObject> prefabs = new List<GameObject>();
        foreach (string ruta in rutas)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ruta);
            if (prefab != null) prefabs.Add(prefab);
        }

        if (prefabs.Count == 0)
        {
            Debug.LogWarning("No se cargaron prefabs de zombie desde Synty.");
        }

        return prefabs.ToArray();
    }

    private static GameObject ObtenerOCrear(string nombre)
    {
        GameObject existente = GameObject.Find(nombre);
        return existente != null ? existente : new GameObject(nombre);
    }
}
