using System.Collections;
using UnityEngine;

public class SistemaOlaZombies : MonoBehaviour
{
    [Header("Configuracion de ola")]
    public int cantidadEnemigos = 10;
    public float tiempoEntreSpawns = 0.35f;
    public float retrasoInicial = 11.5f; // 10s prep + 1.5s delay

    [Header("Referencias")]
    public GameObject[] prefabsZombie;
    public Transform[] puntosSpawn;
    public Transform contenedorEnemigos;

    private int _enemigosVivos = 0;
    private bool _olaTerminada = false;

    private void Start()
    {
        // Ya no se inicia automáticamente en Start()
        // El Director llamará a IniciarOla() cuando termine la preparación.
    }

    public void IniciarOla()
    {
        if (!_olaTerminada) StartCoroutine(SpawnearOla(cantidadEnemigos, tiempoEntreSpawns, 6.0f, null));
    }

    public void ConfigurarYEmpezarOla(int cantidad, float tiempoSpawn, float velocidadZombies, int indiceLimitePrefabs = 0)
    {
        _olaTerminada = false;
        StartCoroutine(SpawnearOla(cantidad, tiempoSpawn, velocidadZombies, indiceLimitePrefabs));
    }

    private IEnumerator SpawnearOla(int cantidad, float tiempoSpawn, float velocidadZombies, int? indicePrefab)
    {
        if (prefabsZombie == null || prefabsZombie.Length == 0)
        {
            Debug.LogWarning("SistemaOlaZombies: no hay prefabs de zombie asignados.");
            yield break;
        }

        if (puntosSpawn == null || puntosSpawn.Length == 0)
        {
            Debug.LogWarning("SistemaOlaZombies: no hay puntos de spawn asignados.");
            yield break;
        }

        // Ya no esperamos aquí, el Director ya esperó la preparación.

        for (int i = 0; i < cantidad; i++)
        {
            int rndIndex = 0;
            if (indicePrefab.HasValue) 
            {
                // Usar min para evitar OutOfRange si el inspector no tiene suficientes prefabs.
                // En la fase 1 damos rndIndex=0.
                // En fase 2 damos índice 0 o 1 aleatorio. (rango superior exclusivo en Unity Random.Range(int, int))
                int limit = Mathf.Min(indicePrefab.Value + 1, prefabsZombie.Length);
                rndIndex = Random.Range(0, limit);
            }
            else
            {
                rndIndex = Random.Range(0, prefabsZombie.Length);
            }

            GameObject prefab = prefabsZombie[rndIndex];
            Transform punto = puntosSpawn[Random.Range(0, puntosSpawn.Length)];

            GameObject enemigo = Instantiate(prefab, punto.position, punto.rotation, contenedorEnemigos);
            EnemigoZombie zombie = enemigo.GetComponent<EnemigoZombie>();
            if (zombie == null) zombie = enemigo.AddComponent<EnemigoZombie>();
            zombie.velocidad = velocidadZombies; // Asignar velocidad de la fase actual
            zombie.ConfigurarGestorOla(this);
            AsegurarColisionador(enemigo);

            _enemigosVivos++;
            yield return new WaitForSeconds(tiempoEntreSpawns);
        }
    }

    public void NotificarMuerteEnemigo()
    {
        _enemigosVivos = Mathf.Max(0, _enemigosVivos - 1);

        if (!_olaTerminada && _enemigosVivos == 0)
        {
            _olaTerminada = true;
            Debug.Log("Ola de zombies completada.");
        }
    }

    private void AsegurarColisionador(GameObject enemigo)
    {
        if (enemigo.GetComponentInChildren<Collider>() != null) return;

        CapsuleCollider capsule = enemigo.AddComponent<CapsuleCollider>();
        capsule.height = 1.9f;
        capsule.radius = 0.35f;
        capsule.center = new Vector3(0f, 0.95f, 0f);
    }
}
