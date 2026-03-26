using UnityEngine;
using UnityEngine.InputSystem;

public class DisparoJugador : MonoBehaviour
{
    private GameObject _prefabBala;
    private Transform _puntoDisparo;
    private float _cadencia = 0.5f;
    private int _balasPorTiro = 1;
    private float _dispersion = 0f;
    private bool _esAutomatico = false;
    private float _ultimoDisparo = 0f;

    public static float tiempoAvisoRecarga = 0f;

    [Header("Sonidos")]
    public AudioClip clipDisparo;
    private AudioSource _audioSource;

    private GestorArmas.ArmaConfig _armaActual;

    private GestorArmas _gestorArmas;
    private BalanceoArma _balanceo;

    private void Awake()
    {
        _gestorArmas = GetComponent<GestorArmas>();
        _balanceo = GetComponentInChildren<BalanceoArma>();
        
        _audioSource = gameObject.AddComponent<AudioSource>();
        _audioSource.playOnAwake = false;
        _audioSource.spatialBlend = 0f; // 2D (se oye en toda la pantalla)
    }

    /// <summary>
    /// Configura las estadísticas de disparo desde el Gestor de Armas (Desacoplamiento Pro).
    /// </summary>
    public void ConfigurarArma(GestorArmas.ArmaConfig config)
    {
        _armaActual = config;
        
        _prefabBala = config.prefabBala;
        _puntoDisparo = config.puntoDisparo;
        _cadencia = config.cadencia;
        _balasPorTiro = config.balasPorTiro;
        _dispersion = config.dispersion;
        _esAutomatico = config.esAutomatico;

        // Reset de tiempo con delay extra para simular el cambio (PRO)
        // Esto evita que puedas disparar INSTANTÁNEAMENTE al cambiar, dando tiempo a la animación
        float switchingDelay = 0.4f; 
        _ultimoDisparo = Time.time + (switchingDelay - _cadencia);
    }

    private void Update()
    {
        if (Time.timeScale <= 0.01f) return;

        if (tiempoAvisoRecarga > 0f) tiempoAvisoRecarga -= Time.deltaTime;

        // Bloqueo Pro: Si el gestor de armas está cambiando o recargando, no dispara
        if (_gestorArmas != null && _gestorArmas.estadoActual != GestorArmas.EstadoArma.Idle) return;

        if (Mouse.current != null)
        {
            bool intentarDisparo = _esAutomatico 
                ? Mouse.current.leftButton.isPressed 
                : Mouse.current.leftButton.wasPressedThisFrame;

            if (intentarDisparo)
            {
                Disparar();
            }
        }
    }

    public void Disparar()
    {
        if (Time.time >= _ultimoDisparo + _cadencia)
        {
            // Bloqueo si no hay ammo: exigir recarga manual
            if (_armaActual != null)
            {
                if (_armaActual.municionActual <= 0)
                {
                    MostrarAvisoRecarga();
                    return;
                }
                _armaActual.municionActual--;
            }

            if (_prefabBala != null && _puntoDisparo != null)
            {
                Transform cam = Camera.main.transform;
                Vector3 dest = cam.position + cam.forward * 100f; 

                if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, 100f))
                {
                    dest = hit.point; 
                }

                Vector3 direccionTiro = (dest - _puntoDisparo.position).normalized;

                // Bucle para disparar múltiples balas a la vez (por defecto 1, escopeta > 1)
                Collider[] collidersGenerados = new Collider[_balasPorTiro];

                for (int i = 0; i < _balasPorTiro; i++)
                {
                    Vector3 direccionFinal = direccionTiro;
                    if (_dispersion > 0f)
                    {
                        // Agrega una rotación aleatoria leve para simular inexactitud/spread
                        float rndX = Random.Range(-_dispersion, _dispersion);
                        float rndY = Random.Range(-_dispersion, _dispersion);
                        float rndZ = Random.Range(-_dispersion, _dispersion);
                        direccionFinal = Quaternion.Euler(rndX, rndY, rndZ) * direccionTiro;
                    }

                    GameObject nuevaBala = Instantiate(_prefabBala, _puntoDisparo.position, Quaternion.LookRotation(direccionFinal));
                    collidersGenerados[i] = nuevaBala.GetComponent<Collider>();
                }

                // Aplicar retroceso visual (Sway/Bob)
                if (_balanceo != null) _balanceo.AplicarRetroceso();

                // Sonido de disparo (con volumen reducido para oler los impactos)
                if (clipDisparo != null)
                {
                    _audioSource.pitch = Random.Range(0.9f, 1.1f);
                    _audioSource.PlayOneShot(clipDisparo, 0.15f); // Reducido aún más (15%) para que no moleste
                }

                // Hacer que todos los perdigones del mismo disparo se ignoren físicamente entre sí
                if (_balasPorTiro > 1)
                {
                    for (int i = 0; i < _balasPorTiro; i++)
                    {
                        for (int j = i + 1; j < _balasPorTiro; j++)
                        {
                            if (collidersGenerados[i] != null && collidersGenerados[j] != null)
                            {
                                Physics.IgnoreCollision(collidersGenerados[i], collidersGenerados[j]);
                            }
                        }
                    }
                }
            }
            _ultimoDisparo = Time.time;
        }
    }

    public static void MostrarAvisoRecarga()
    {
        tiempoAvisoRecarga = 2f;
    }
}
