using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

/// <summary>
/// Gestiona las armas del jugador mediante habilitado/deshabilitado de prefabs completos.
/// Nota Técnica: Desactivar un GameObject evita rendering y updates, pero tiene un pequeño costo (OnDisable, Animator, etc.).
/// Es una solución equilibrada para un arsenal de este tamaño donde cada arma tiene su propio rig.
/// </summary>
public class GestorArmas : MonoBehaviour
{
    [System.Serializable]
    public class ArmaConfig
    {
        public string nombre;
        public GameObject prefabArmaBase; // Instancia completa con brazos y arma
        public Transform puntoDisparo;
        public GameObject prefabBala;
        public float cadencia = 0.5f;
        public float tiempoCambio = 0.3f; // Tiempo que tarda en estar lista esta arma
        public int balasPorTiro = 1;
        public float dispersion = 0f;
        public bool esAutomatico = false;
        public int municionMaxima = 30;
        [HideInInspector] public int municionActual;
    }

    [Header("Arsenal (Configurado en Inspector)")]
    public List<ArmaConfig> arsenal = new List<ArmaConfig>();
    public enum EstadoArma { Idle, Switching, Reloading }

    [SerializeField] private Transform puntoArma; // Asignable en inspector para evitar strings frágiles

    [Header("Sonidos")]
    public AudioClip clipRecarga;
    private AudioSource _audioSource;

    private DisparoJugador _disparoJugador;
    private int _indiceArmaActual = -1;
    private EstadoArma _estadoActual = EstadoArma.Idle;
    private Coroutine _rutinaCambio;

    public EstadoArma estadoActual => _estadoActual; // Propiedad para que DisparoJugador consulte el estado
    
    public ArmaConfig ObtenerArmaActual()
    {
        if (_indiceArmaActual >= 0 && _indiceArmaActual < arsenal.Count) return arsenal[_indiceArmaActual];
        return null;
    }

    private void Awake()
    {
        _disparoJugador = GetComponent<DisparoJugador>();
        
        _audioSource = gameObject.AddComponent<AudioSource>();
        _audioSource.spatialBlend = 0f;

        // Fallback si no se asignó en el Inspector
        if (puntoArma == null) puntoArma = transform.Find("Main_Camera/Punto_Arma");

        InicializarArsenal();
        ConfigurarEstadisticas();
        PrepararFisicasYVisibilidad();
    }

    private void InicializarArsenal()
    {
        // Asegurar que el arsenal tenga 10 slots
        while (arsenal.Count < 10) arsenal.Add(new ArmaConfig());

        if (puntoArma == null) return;

        string[] nombres = { "Arma_Pistol", "Arma_Pistol2", "Arma_Shotgun", "Arma_Shotgun2", "Arma_AR", "Arma_AR2", "Arma_SMG", "Arma_SMG2", "Arma_Sniper", "Arma_Sniper2" };

        for (int i = 0; i < nombres.Length; i++)
        {
            Transform tArma = puntoArma.Find(nombres[i]);
            if (tArma != null)
            {
                arsenal[i].nombre = nombres[i].Replace("Arma_", "");
                arsenal[i].prefabArmaBase = tArma.gameObject;
                
                // Buscar o CREAR Muzzle si no existe
                Transform muzzle = tArma.Find("Muzzle_" + arsenal[i].nombre);
                if (muzzle == null) muzzle = tArma.Find("Muzzle");
                
                if (muzzle == null)
                {
                    GameObject newMuzzle = new GameObject("Muzzle_Auto");
                    newMuzzle.transform.SetParent(tArma);
                    newMuzzle.transform.localPosition = new Vector3(0, 0.05f, 0.5f);
                    newMuzzle.transform.localRotation = Quaternion.identity;
                    muzzle = newMuzzle.transform;
                }
                arsenal[i].puntoDisparo = muzzle;
            }
        }
    }

    private void ConfigurarEstadisticas()
    {
        // Auto-asignar la bala de la pistola a todas por defecto
        if (arsenal.Count > 0 && arsenal[0].prefabBala != null)
        {
            GameObject balaBase = arsenal[0].prefabBala;
            foreach (var arma in arsenal)
            {
                if (arma.prefabBala == null) arma.prefabBala = balaBase;
            }
        }

        // Stats: (Index, Projectiles, Spread, FireRate, Auto, SwitchDelay, MaxAmmo)
        ConfigurarArma(0, 1, 0f, 0.2f, false, 0.2f, 8);      // Pistola 1
        ConfigurarArma(1, 1, 0f, 0.15f, false, 0.25f, 8);    // Pistola 2
        ConfigurarArma(2, 8, 2.5f, 0.8f, false, 0.5f, 8);    // Shotgun 1
        ConfigurarArma(3, 10, 3.2f, 0.6f, false, 0.5f, 8);   // Shotgun 2
        ConfigurarArma(4, 1, 0.05f, 0.1f, true, 0.35f, 30);  // AR 1 (AUTO)
        ConfigurarArma(5, 1, 0.03f, 0.08f, true, 0.35f, 30); // AR 2 (AUTO)
        ConfigurarArma(6, 1, 0.02f, 0.05f, true, 0.3f, 20);  // SMG 1 (AUTO)
        ConfigurarArma(7, 1, 0.02f, 0.04f, true, 0.3f, 20);  // SMG 2 (AUTO)
        ConfigurarArma(8, 1, 0f, 1.2f, false, 0.6f, 5);      // Sniper 1
        ConfigurarArma(9, 1, 0f, 1.0f, false, 0.6f, 5);      // Sniper 2
    }

    private void PrepararFisicasYVisibilidad()
    {
        foreach (var arma in arsenal)
        {
            if (arma.prefabArmaBase != null)
            {
                arma.prefabArmaBase.SetActive(false);
                Collider[] colliders = arma.prefabArmaBase.GetComponentsInChildren<Collider>(true);
                foreach (Collider c in colliders) c.enabled = false;
            }
        }
    }

    private void ConfigurarArma(int index, int perdigones, float spread, float rate, bool auto, float switchDelay, int ammmoMax)
    {
        if (index < arsenal.Count)
        {
            arsenal[index].balasPorTiro = perdigones;
            arsenal[index].dispersion = spread;
            arsenal[index].cadencia = rate;
            arsenal[index].esAutomatico = auto;
            arsenal[index].tiempoCambio = switchDelay; // Establecer delay por arma
            arsenal[index].municionMaxima = ammmoMax;
            arsenal[index].municionActual = ammmoMax;
        }
    }

    private void Start()
    {
        if (arsenal.Count > 0)
        {
            _indiceArmaActual = -1; 
            EquiparArma(0);
        }
    }

    private void Update()
    {
        if (Time.timeScale <= 0.01f) return;

        if (Keyboard.current == null || _estadoActual != EstadoArma.Idle) return;

        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            ArmaConfig arma = ObtenerArmaActual();
            if (arma != null && arma.municionActual < arma.municionMaxima)
            {
                EmpezarRecarga();
                return;
            }
        }

        for (int i = 0; i < 10; i++)
        {
            Key k = (i == 9) ? Key.Digit0 : (Key)((int)Key.Digit1 + i);
            if (Keyboard.current[k].wasPressedThisFrame)
            {
                EquiparArma(i);
                break;
            }
        }
    }

    public void EquiparArma(int indice)
    {
        if (indice < 0 || indice >= arsenal.Count || indice == _indiceArmaActual || _estadoActual != EstadoArma.Idle) return;

        // Gestión segura de corrutinas (Previene ejecuciones paralelas si el estado fallara)
        if (_rutinaCambio != null) StopCoroutine(_rutinaCambio);
        _rutinaCambio = StartCoroutine(RutinaCambioArma(indice));
    }

    private System.Collections.IEnumerator RutinaCambioArma(int indice)
    {
        int anteriorIndice = _indiceArmaActual;
        _estadoActual = EstadoArma.Switching;

        ArmaConfig datos = arsenal[indice];
        float delay = datos.tiempoCambio;

        // Micro-optimización: Cache de esperas para evitar GC por cada cambio
        WaitForSeconds waitHolster = new WaitForSeconds(delay * 0.4f);
        WaitForSeconds waitEquip = new WaitForSeconds(delay * 0.2f);
        WaitForSeconds waitReady = new WaitForSeconds(delay * 0.4f);

        if (anteriorIndice != -1)
        {
            // 1. Simular animación de guardado (Ej. 40% del tiempo total)
            yield return waitHolster;
            
            GameObject anterior = arsenal[anteriorIndice].prefabArmaBase;
            if (anterior != null) anterior.SetActive(false);
        }

        // 2. Transición instantánea (Pausa técnica)
        yield return waitEquip;

        // 3. Activar nueva arma y actualizar índice REAL ahora que es visible
        _indiceArmaActual = indice; 
        if (datos.prefabArmaBase != null) datos.prefabArmaBase.SetActive(true);

        if (_disparoJugador != null)
        {
            _disparoJugador.ConfigurarArma(datos);
        }

        // 4. Simular la animación de "desenfunder" total
        yield return waitReady;

        _estadoActual = EstadoArma.Idle;
        _rutinaCambio = null;
        
        Debug.Log($"Arma '{datos.nombre}' lista");
    }

    public void EmpezarRecarga()
    {
        if (_estadoActual == EstadoArma.Idle)
        {
            if (_rutinaCambio != null) StopCoroutine(_rutinaCambio);
            _rutinaCambio = StartCoroutine(RutinaRecargaArma());
        }
    }

    private System.Collections.IEnumerator RutinaRecargaArma()
    {
        _estadoActual = EstadoArma.Reloading;
        
        ArmaConfig arma = ObtenerArmaActual();
        Transform armaTransform = (arma != null && arma.prefabArmaBase != null) ? arma.prefabArmaBase.transform : null;
        Quaternion rotacionOriginal = Quaternion.identity;
        
        if (armaTransform != null)
        {
            rotacionOriginal = armaTransform.localRotation;
        }

        if (clipRecarga != null)
        {
            _audioSource.PlayOneShot(clipRecarga);
        }

        float duracion = 1.5f;
        float tiempo = 0f;
        
        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            float progreso = tiempo / duracion;
            
            // Animación procedural: Bajar el arma (rotar en X) y luego subirla
            // Mathf.Sin devolverá 0 -> 1 -> 0 conforme progreso va de 0 -> 0.5 -> 1
            if (armaTransform != null)
            {
                float anguloX = Mathf.Sin(progreso * Mathf.PI) * 45f;
                armaTransform.localRotation = rotacionOriginal * Quaternion.Euler(anguloX, 0, 0);
            }
            
            yield return null;
        }
        
        if (arma != null)
        {
            // Seguro final: restaurar rotación exacta
            if (armaTransform != null) armaTransform.localRotation = rotacionOriginal;
            arma.municionActual = arma.municionMaxima;
        }
        
        _estadoActual = EstadoArma.Idle;
        _rutinaCambio = null;
    }
}