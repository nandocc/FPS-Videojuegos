using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class ControladorJugador : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidadCaminar = 3.5f;
    public float velocidadCorrer = 6.0f;

    [Header("Salto y Gravedad")]
    public float alturaSalto = 1.0f;         // Altura en metros del salto
    public float tiempoHastaApice = 0.35f;    // Segundos hasta el punto más alto
    public float multiplicadorCaida = 2.5f;   // Caída más rápida que la subida
    public float tiempoCoyote = 0.12f;        // Gracia después de salir del borde

    [Header("Energía (Sprint)")]
    public float staminaMaxima = 2.0f; // Reducido de 4s a 2s
    public float staminaActual = 2.0f;
    public float recuperacionStamina = 1.0f; // Ligeramente más lento
    [HideInInspector] public bool agotado = false;

    [Header("Cámara")]
    public float sensibilidadRaton = 0.5f;
    public Camera camaraJugador;

    [Header("Sonidos")]
    public AudioClip clipSalto;
    private AudioSource _audioSource;

    private CharacterController _cc;
    private Vector2 _moveInput;
    private Vector2 _lookInput;
    private float _xRotation = 0f;

    // Físicas verticales calculadas
    private float _gravedad;
    private float _gravedadCaida;
    private float _velocidadSalto;
    private float _velocidadVertical;

    // Coyote time
    private float _tiempoDesdeUltimoSuelo;
    private bool _saltoSolicitado;

    public static ControladorJugador Instancia;

    private void Awake()
    {
        Instancia = this;
        _cc = GetComponent<CharacterController>();
        
        _audioSource = gameObject.AddComponent<AudioSource>();
        _audioSource.spatialBlend = 0f;

        Cursor.lockState = CursorLockMode.Locked;

        // Calcular gravedad y velocidad de salto a partir de la altura y el tiempo deseados
        // Fórmula: g = 2h / t^2,  v0 = 2h / t
        _gravedad = -(2f * alturaSalto) / (tiempoHastaApice * tiempoHastaApice);
        _gravedadCaida = _gravedad * multiplicadorCaida;
        _velocidadSalto = (2f * alturaSalto) / tiempoHastaApice;
    }

    private void Update()
    {
        if (Time.timeScale <= 0.01f) return;

        // --- Detección de suelo ---
        bool enSuelo = _cc.isGrounded;

        if (enSuelo)
        {
            _tiempoDesdeUltimoSuelo = 0f;

            // Pegar al suelo suavemente cuando no se está saltando
            if (_velocidadVertical < 0f)
                _velocidadVertical = -2f;
        }
        else
        {
            _tiempoDesdeUltimoSuelo += Time.deltaTime;
        }

        // --- Sprint con Stamina ---
        float velocidadActual = velocidadCaminar;
        bool intentandoCorrer = Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed && _moveInput.y > 0;

        if (intentandoCorrer && !agotado)
        {
            velocidadActual = velocidadCorrer;
            staminaActual -= Time.deltaTime;
            if (staminaActual <= 0f)
            {
                staminaActual = 0f;
                agotado = true; // Se cansó, no puede correr hasta recuperarse
            }
        }
        else
        {
            staminaActual += Time.deltaTime * recuperacionStamina;
            if (staminaActual > staminaMaxima) staminaActual = staminaMaxima;
            
            // Si estaba agotado, debe recuperar al menos un 20% para volver a correr
            if (agotado && staminaActual >= staminaMaxima * 0.2f)
            {
                agotado = false;
            }
        }

        // --- Movimiento horizontal ---
        Vector3 move = transform.right * _moveInput.x + transform.forward * _moveInput.y;
        _cc.Move(move * velocidadActual * Time.deltaTime);

        // --- Salto con coyote time ---
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            _saltoSolicitado = true;

        bool puedeSaltar = _tiempoDesdeUltimoSuelo <= tiempoCoyote;

        if (_saltoSolicitado && puedeSaltar)
        {
            _velocidadVertical = _velocidadSalto;
            _tiempoDesdeUltimoSuelo = tiempoCoyote + 1f; // Consumir coyote
            _saltoSolicitado = false;

            if (clipSalto != null)
            {
                _audioSource.pitch = Random.Range(0.9f, 1.1f);
                _audioSource.PlayOneShot(clipSalto, 0.7f);
            }
        }
        else
        {
            _saltoSolicitado = false;
        }

        // --- Gravedad asimétrica (subida lenta, bajada rápida) ---
        float g = (_velocidadVertical > 0f) ? _gravedad : _gravedadCaida;
        _velocidadVertical += g * Time.deltaTime;

        // Limitar velocidad de caída para evitar glitches
        _velocidadVertical = Mathf.Max(_velocidadVertical, -50f);

        _cc.Move(Vector3.up * _velocidadVertical * Time.deltaTime);

        // --- Rotación de cámara ---
        _xRotation -= _lookInput.y * sensibilidadRaton;
        _xRotation = Mathf.Clamp(_xRotation, -90f, 90f);
        if (camaraJugador != null)
            camaraJugador.transform.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * _lookInput.x * sensibilidadRaton);
    }

    public void OnMove(InputValue value) => _moveInput = value.Get<Vector2>();
    public void OnLook(InputValue value) => _lookInput = value.Get<Vector2>();

    public void ReiniciarEstadoMovimiento()
    {
        _velocidadVertical = 0f;
    }
}
