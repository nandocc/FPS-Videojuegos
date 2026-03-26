using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class BossLevelDirector : MonoBehaviour
{
    public static BossLevelDirector Instancia { get; private set; }

    [Header("Referencias")]
    public EnemigoZombie bossEnemigo;
    public BossHabilidades habilidadesBoss;
    public GameObject prefabBoss;
    public Transform puntoSpawnBoss;
    public Transform puntoRespawnJugador;

    [Header("Configuracion")]
    public float tiempoPreparacion = 10f;
    public int vidasIniciales = 2;

    [Header("Recompensas y Audios")]
    public float danioParaGranada = 50f; // Cada 50 de daño recibe 1 granada
    [Tooltip("Asignar el audio de bossdebilitado.mp3 aquí o en el Boss")]
    public AudioClip clipBossDebilitado;
    [Tooltip("Asignar música de fondo del nivel")]
    public AudioClip clipMusicaFondo;

    private float _timerPreparacion;
    private bool _preparacionTerminada = false;
    private int _vidasRestantes;
    private bool _bossDerrotado = false;
    private bool _gameOver = false;
    private bool _procesandoMuerte = false; // Guard against re-entry
    private bool _esperandoReintento = false;
    
    private float _siguienteGranadaSalud;
    private bool _alertaDebilitadoMostrada = false;
    private float _timerMsgGranada = 0f;
    private float _timerMsgDebilitado = 0f;

    public bool EsperandoReintento() => _esperandoReintento;
    public bool MostrarMsgGranada() => _timerMsgGranada > 0f;
    public bool MostrarMsgDebilitado() => _timerMsgDebilitado > 0f;

    public static int VidasGlobales = -1; // -1 significa que es primer inicio

    private void Awake()
    {
        if (Instancia == null) Instancia = this;
        else Destroy(gameObject);
        
        if (VidasGlobales == -1) VidasGlobales = vidasIniciales;
        _vidasRestantes = VidasGlobales;
        _timerPreparacion = tiempoPreparacion;
    }

    private void Start()
    {
        if (bossEnemigo != null)
        {
            bossEnemigo._agente.enabled = false;
            bossEnemigo.onMorir += AlMorirBoss;
            _siguienteGranadaSalud = bossEnemigo.saludMaxima - danioParaGranada;
        }

        if (clipMusicaFondo != null)
        {
            AudioSource bgm = gameObject.AddComponent<AudioSource>();
            bgm.clip = clipMusicaFondo;
            bgm.loop = true;
            bgm.volume = 0.4f;
            bgm.Play();
        }
    }

    private void Update()
    {
        if (_timerMsgGranada > 0f) _timerMsgGranada -= Time.deltaTime;
        if (_timerMsgDebilitado > 0f) _timerMsgDebilitado -= Time.deltaTime;

        if (bossEnemigo != null && !_bossDerrotado && bossEnemigo.saludActual > 0)
        {
            // Recompensar Granada
            if (bossEnemigo.saludActual <= _siguienteGranadaSalud)
            {
                _siguienteGranadaSalud -= danioParaGranada;
                if (_siguienteGranadaSalud >= bossEnemigo.saludActual)
                    _siguienteGranadaSalud = bossEnemigo.saludActual - danioParaGranada;

                LanzadorGranadas lg = FindObjectOfType<LanzadorGranadas>();
                if (lg != null) lg.cantidadGranadas++;
                _timerMsgGranada = 3f; // Mostrar mensaje por 3 segundos
            }

            // Alerta Debilitado (20% salud)
            if (!_alertaDebilitadoMostrada && bossEnemigo.saludActual <= (bossEnemigo.saludMaxima * 0.2f))
            {
                _alertaDebilitadoMostrada = true;
                _timerMsgDebilitado = 5f; 
                if (clipBossDebilitado != null)
                {
                    AudioSource asource = gameObject.AddComponent<AudioSource>();
                    asource.PlayOneShot(clipBossDebilitado);
                }
            }
        }

        if (_gameOver)
        {
            if (UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.enterKey.wasPressedThisFrame)
            {
                Time.timeScale = 1f;
                VidasGlobales = -1; // Resetear vidas para la proxima vez que entre desde el menú
                SceneManager.LoadScene(0); // Regresar al menu principal
            }
            return;
        }

        if (_esperandoReintento)
        {
            Time.timeScale = 0f; // Pausar todo el juego mientras esperan
            if (UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.enterKey.wasPressedThisFrame)
            {
                _esperandoReintento = false;
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // Recarga TODA LA ESCENA
            }
            return;
        }

        if (!_preparacionTerminada)
        {
            _timerPreparacion -= Time.deltaTime;
            if (_timerPreparacion <= 0)
            {
                _preparacionTerminada = true;
                if (bossEnemigo != null) bossEnemigo._agente.enabled = true;
            }
        }

        // Only trigger death handling once per death
        if (SaludJugador.Instancia != null && SaludJugador.Instancia.EstaMuerto && !_gameOver && !_procesandoMuerte && !_esperandoReintento)
            ManejarMuerteJugador();
    }

    private void ManejarMuerteJugador()
    {
        _procesandoMuerte = true;
        _vidasRestantes--;
        VidasGlobales = _vidasRestantes; // Actualizar globalmente
        
        if (_vidasRestantes <= 0)
        {
            _gameOver = true;
            Time.timeScale = 0.1f;
        }
        else
        {
            // En vez de respawn automático, esperamos a que el usuario presione tecla
            _esperandoReintento = true;
        }
    }

    private void EjecutarRespawnAhora()
    {
        if (SaludJugador.Instancia != null)
        {
            SaludJugador salud = SaludJugador.Instancia;
            
            // Use RevivirCompleto to reset _muerto flag
            salud.RevivirCompleto();
            
            // Teleport player to respawn point
            if (puntoRespawnJugador != null)
            {
                CharacterController cc = salud.GetComponent<CharacterController>();
                if (cc != null) cc.enabled = false;
                salud.transform.position = puntoRespawnJugador.position;
                if (cc != null) cc.enabled = true;
            }
        }
        
        _procesandoMuerte = false; // Allow next death detection
    }

    private void AlMorirBoss()
    {
        _bossDerrotado = true;
    }

    public bool EstaEnPreparacion() => !_preparacionTerminada;
    public float ObtenerTimerPreparacion() => Mathf.Max(0, _timerPreparacion);
    public bool BossDerrotado() => _bossDerrotado;
    public bool EsGameOver() => _gameOver;
    public int VidasRestantes() => _vidasRestantes;
}
