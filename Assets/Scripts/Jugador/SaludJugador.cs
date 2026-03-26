using UnityEngine;

public class SaludJugador : MonoBehaviour
{
    [Header("Salud")]
    public float saludMaxima = 100f;
    public float saludActual = 100f;

    [Header("Regeneracion")]
    public float segundosSinDanioParaRegenerar = 4f;
    public float intervaloRegeneracion = 1f;
    public float saludPorTick = 3f;

    [Header("Sonidos")]
    public AudioClip clipDanio;
    public AudioClip clipMuerte;

    public static SaludJugador Instancia { get; private set; }
    public bool EstaMuerto => _muerto;
    public static float efectoDanioUI = 0f;

    private AudioSource _audioSource;
    private float _ultimoTiempoDanio = -999f;
    private float _siguienteTickRegeneracion = 0f;
    private bool _muerto = false;

    private void Awake()
    {
        if (Instancia == null)
        {
            Instancia = this;
        }
        else if (Instancia != this)
        {
            Destroy(this);
            return;
        }

        _audioSource = gameObject.AddComponent<AudioSource>();
        _audioSource.playOnAwake = false;

        saludActual = Mathf.Clamp(saludActual, 0f, saludMaxima);
    }

    private void Update()
    {
        if (efectoDanioUI > 0f) efectoDanioUI -= Time.deltaTime;
        
        if (_muerto) return;
        IntentarRegenerar();
    }

    public void RecibirDanio(float cantidad)
    {
        if (_muerto || cantidad <= 0f) return;

        saludActual = Mathf.Max(0f, saludActual - cantidad);
        _ultimoTiempoDanio = Time.time;
        _siguienteTickRegeneracion = Time.time + intervaloRegeneracion;
        efectoDanioUI = 0.5f; // Screen flash timer

        if (clipDanio != null) _audioSource.PlayOneShot(clipDanio);

        if (saludActual <= 0f)
        {
            Morir();
        }
    }

    public float ObtenerPorcentajeSalud()
    {
        if (saludMaxima <= 0f) return 0f;
        return saludActual / saludMaxima;
    }

    public void RevivirCompleto()
    {
        _muerto = false;
        saludActual = saludMaxima;
        _ultimoTiempoDanio = Time.time;
        _siguienteTickRegeneracion = Time.time + intervaloRegeneracion;
    }

    private void IntentarRegenerar()
    {
        if (saludActual >= saludMaxima) return;
        if (Time.time < _ultimoTiempoDanio + segundosSinDanioParaRegenerar) return;
        if (Time.time < _siguienteTickRegeneracion) return;

        saludActual = Mathf.Min(saludMaxima, saludActual + saludPorTick);
        _siguienteTickRegeneracion = Time.time + intervaloRegeneracion;
    }

    private void Morir()
    {
        _muerto = true;
        Debug.Log("El jugador ha sido derrotado.");
        if (clipMuerte != null) _audioSource.PlayOneShot(clipMuerte);
    }
}
