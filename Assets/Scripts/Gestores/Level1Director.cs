using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Level1Director : MonoBehaviour
{
    [Header("Escena objetivo")]
    public string nombreEscenaObjetivo = "Woodland_Cabin";

    [Header("Objetivo")]
    public float tiempoSupervivencia = 60f;

    [Header("Jugador")]
    public SaludJugador saludJugador;
    public Transform puntoRespawnJugador;
    public float retrasoRespawn = 2f;

    [Header("Preparación")]
    public float tiempoPreparacion = 5f;

    [Header("Enemigos")]
    public SistemaOlaZombies sistemaOlas;

    [Header("Sonidos")]
    public AudioClip clipBackground;
    public AudioClip clipCambioFase;
    public AudioClip clipNivelCompletado;

    public static Level1Director Instancia { get; private set; }

    private AudioSource _audioAmbiente;
    private AudioSource _audioEfectos;
    private float _tiempoRestante;
    private float _timerPreparacion;
    private bool _preparacionTerminada = false;
    private bool _retoCompletado = false;
    private bool _respawnEnCurso = false;

    // Control de Fases
    private int _faseActual = 0;
    
    // Almacenar el tiempo de inicio de la supervivencia para calcular el tiempo transcurrido
    private float _tiempoTranscurrido = 0f;

    // Mensajes UI de Fase
    public string mensajeFaseActual { get; private set; } = "";
    private float _timerMensajeFase = 0f;

    private void Awake()
    {
        Instancia = this;
        
        _audioAmbiente = gameObject.AddComponent<AudioSource>();
        _audioAmbiente.loop = true;
        _audioAmbiente.volume = 0.4f;

        _audioEfectos = gameObject.AddComponent<AudioSource>();
        _audioEfectos.playOnAwake = false;

        Debug.Log("Level1Director iniciado. Instancia asignada.");
    }

    private void Start()
    {
        if (!EsEscenaObjetivo()) return;

        _tiempoRestante = tiempoSupervivencia;
        _timerPreparacion = tiempoPreparacion;
        _preparacionTerminada = false;

        if (saludJugador == null)
        {
            GameObject jugador = GameObject.FindGameObjectWithTag("Player");
            if (jugador != null) saludJugador = jugador.GetComponent<SaludJugador>();
        }

        if (sistemaOlas == null) sistemaOlas = FindObjectOfType<SistemaOlaZombies>();

        if (saludJugador != null && puntoRespawnJugador == null)
        {
            GameObject respawn = new GameObject("PlayerRespawn");
            respawn.transform.position = saludJugador.transform.position;
            respawn.transform.rotation = saludJugador.transform.rotation;
            puntoRespawnJugador = respawn.transform;
        }
    }

    private void Update()
    {
        if (!EsEscenaObjetivo() || _retoCompletado) return;

        // Limpiar mensaje de fase después de un tiempo
        if (_timerMensajeFase > 0f)
        {
            _timerMensajeFase -= Time.deltaTime;
            if (_timerMensajeFase <= 0f) mensajeFaseActual = "";
        }

        // Fase 1: Preparación
        if (!_preparacionTerminada)
        {
            _timerPreparacion -= Time.deltaTime;
            if (_timerPreparacion <= 0f)
            {
                _timerPreparacion = 0f;
                _preparacionTerminada = true;
                
                if (clipBackground != null)
                {
                    _audioAmbiente.clip = clipBackground;
                    _audioAmbiente.Play();
                }

                // Iniciar Fase 1 (Segundos 0-15)
                DispararFase(1);
            }
            return;
        }

        // Fase 2: Supervivencia
        _tiempoRestante -= Time.deltaTime;
        _tiempoTranscurrido += Time.deltaTime;

        // Comprobar hitos de fase
        if (_tiempoTranscurrido >= 15f && _faseActual == 1)
        {
            // Iniciar Fase 2 (Segundos 15-30)
            DispararFase(2);
        }
        else if (_tiempoTranscurrido >= 30f && _faseActual == 2)
        {
            // Iniciar Fase 3 (Segundos 30-50, pero dura hasta el minuto 60)
            DispararFase(3);
        }

        if (_tiempoRestante <= 0f)
        {
            _tiempoRestante = 0f;
            _retoCompletado = true;
            Debug.Log("Nivel 1 completado: sobreviviste 60 segundos.");
            
            _audioAmbiente.Stop();
            if (clipNivelCompletado != null) _audioEfectos.PlayOneShot(clipNivelCompletado);
            
            CompletarNivel();
            return;
        }

        if (saludJugador != null && saludJugador.EstaMuerto && !_respawnEnCurso)
        {
            StartCoroutine(RespawnJugadorRutina());
        }
    }

    public float ObtenerTiempoRestante()
    {
        return Mathf.Max(0f, _tiempoRestante);
    }

    public float ObtenerTimerPreparacion()
    {
        return Mathf.Max(0f, _timerPreparacion);
    }

    public bool EstaEnPreparacion()
    {
        return !_preparacionTerminada;
    }

    public bool ObjetivoCompletado()
    {
        return _retoCompletado;
    }

    private IEnumerator RespawnJugadorRutina()
    {
        _respawnEnCurso = true;
        yield return new WaitForSeconds(retrasoRespawn);

        if (saludJugador != null && puntoRespawnJugador != null)
        {
            CharacterController cc = saludJugador.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            saludJugador.transform.SetPositionAndRotation(puntoRespawnJugador.position, puntoRespawnJugador.rotation);

            if (cc != null) cc.enabled = true;

            ControladorJugador controlador = saludJugador.GetComponent<ControladorJugador>();
            if (controlador != null) controlador.ReiniciarEstadoMovimiento();

            saludJugador.RevivirCompleto();
        }

        _respawnEnCurso = false;
    }

    private bool EsEscenaObjetivo()
    {
        Scene actual = SceneManager.GetActiveScene();
        return actual.name == nombreEscenaObjetivo;
    }

    private void DispararFase(int fase)
    {
        _faseActual = fase;
        if (sistemaOlas == null) return;

        switch (fase)
        {
            case 1:
                Debug.Log("INICIANDO FASE 1");
                sistemaOlas.ConfigurarYEmpezarOla(10, 0.5f, 5.0f, 0); // Solo usar prefab[0]
                mensajeFaseActual = "¡COMIENZA LA SUPERVIVENCIA!";
                _timerMensajeFase = 3f;
                if (clipCambioFase != null) _audioEfectos.PlayOneShot(clipCambioFase);
                break;
            case 2:
                Debug.Log("INICIANDO FASE 2");
                sistemaOlas.ConfigurarYEmpezarOla(15, 0.4f, 6.5f, 1); // Indice 1 o todos
                mensajeFaseActual = "¡INICIA LA FASE 2, PREPÁRATE PARA ENEMIGOS MÁS FUERTES!";
                _timerMensajeFase = 4f;
                if (clipCambioFase != null) _audioEfectos.PlayOneShot(clipCambioFase);
                break;
            case 3:
                Debug.Log("INICIANDO FASE 3 (FINAL)");
                sistemaOlas.ConfigurarYEmpezarOla(25, 0.25f, 7.5f, 2); // Indice 2 o todos
                mensajeFaseActual = "¡ÚLTIMA FASE INICIADA! ¡AGUANTA!";
                _timerMensajeFase = 4f;
                if (clipCambioFase != null) _audioEfectos.PlayOneShot(clipCambioFase);
                break;
        }
    }

    private void CompletarNivel()
    {
        // Avisar al jugador y matar a todos los enemigos activos
        EnemigoZombie[] enemigos = FindObjectsOfType<EnemigoZombie>();
        foreach(EnemigoZombie z in enemigos)
        {
            Destroy(z.gameObject);
        }

        // Mostrar HUD de victoria (temporalmente usaremos un log, o se puede conectar a UI)
        Debug.Log("¡NIVEL 1 COMPLETADO! TODOS LOS ENEMIGOS ELIMINADOS.");
    }
}
