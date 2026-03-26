using UnityEngine;
using UnityEngine.AI;
using System.Collections;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemigoZombie : MonoBehaviour
{
    [Header("Vida")]
    public float saludMaxima = 3f;
    public float saludActual = 3f;
    public int puntosAlMorir = 100;

    [Header("Ataque")]
    public float danioPorGolpe = 10f;
    public float distanciaAtaque = 1.8f;
    public float tiempoEntreGolpes = 1.1f;
    
    [Header("Movimiento")]
    public float velocidad = 5.0f;
    public float distanciaFrenado = 1.2f;

    [Header("Animacion")]
    public float velocidadAnimacion = 6f;
    public float amplitudCaminata = 15f;

    [HideInInspector] public NavMeshAgent _agente;
    [HideInInspector] public Transform _objetivo;
    [HideInInspector] public float _animTimer = 0f;
    
    public System.Action onMorir;

    private float _siguienteGolpe = 0f;
    private SistemaOlaZombies _gestorOla;

    [Header("Sonidos")]
    public AudioClip clipZombi;
    public AudioClip clipDanioZombi;
    private AudioSource _audioSource;

    private float _tiempoDanio = -2f;
    private Renderer[] _renderers;
    private MaterialPropertyBlock _propBlock;
    
    private Transform _hips, _spine01, _shoulderL, _shoulderR, _elbowL, _elbowR, _upperLegL, _upperLegR, _lowerLegL, _lowerLegR;
    private Quaternion _shoulderLBase, _shoulderRBase, _elbowLBase, _elbowRBase, _upperLegLBase, _upperLegRBase, _lowerLegLBase, _lowerLegRBase, _spine01Base, _hipsBase;

    private void Awake()
    {
        _agente = GetComponent<NavMeshAgent>();
        if(_agente != null)
        {
            _agente.speed = velocidad;
            _agente.stoppingDistance = distanciaFrenado;
        }
        saludActual = saludMaxima;
        _audioSource = gameObject.AddComponent<AudioSource>();
        _audioSource.spatialBlend = 0.4f;
    }

    private void Start()
    {
        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador != null) _objetivo = jugador.transform;
        _renderers = GetComponentsInChildren<Renderer>();
        _propBlock = new MaterialPropertyBlock();
        BuscarHuesos();
    }

    private void BuscarHuesos()
    {
        Transform root = BuscarHijo(transform, "Root");
        if (root == null) return;
        _hips = BuscarHijo(root, "Hips");
        if (_hips == null) return;
        _spine01 = BuscarHijo(_hips, "Spine_01");
        Transform spine03 = BuscarHijo(_hips, "Spine_03");
        if (spine03 == null) { Transform s2 = BuscarHijo(_hips, "Spine_02"); if (s2 != null) spine03 = BuscarHijo(s2, "Spine_03"); }
        if (spine03 != null) {
            Transform clavL = BuscarHijo(spine03, "Clavicle_L"); Transform clavR = BuscarHijo(spine03, "Clavicle_R");
            if (clavL != null) _shoulderL = BuscarHijo(clavL, "Shoulder_L"); if (clavR != null) _shoulderR = BuscarHijo(clavR, "Shoulder_R");
            if (_shoulderL != null) _elbowL = BuscarHijo(_shoulderL, "Elbow_L"); if (_shoulderR != null) _elbowR = BuscarHijo(_shoulderR, "Elbow_R");
        }
        _upperLegL = BuscarHijo(_hips, "UpperLeg_L"); _upperLegR = BuscarHijo(_hips, "UpperLeg_R");
        if (_upperLegL != null) _lowerLegL = BuscarHijo(_upperLegL, "LowerLeg_L"); if (_upperLegR != null) _lowerLegR = BuscarHijo(_upperLegR, "LowerLeg_R");
        if (_shoulderL != null) _shoulderLBase = _shoulderL.localRotation; if (_shoulderR != null) _shoulderRBase = _shoulderR.localRotation;
        if (_elbowL != null) _elbowLBase = _elbowL.localRotation; if (_elbowR != null) _elbowRBase = _elbowR.localRotation;
        if (_upperLegL != null) _upperLegLBase = _upperLegL.localRotation; if (_upperLegR != null) _upperLegRBase = _upperLegR.localRotation;
        if (_lowerLegL != null) _lowerLegLBase = _lowerLegL.localRotation; if (_lowerLegR != null) _lowerLegRBase = _lowerLegR.localRotation;
        if (_spine01 != null) _spine01Base = _spine01.localRotation; if (_hips != null) _hipsBase = _hips.localRotation;
    }

    private Transform BuscarHijo(Transform padre, string nombre) { foreach (Transform hijo in padre) { if (hijo.name == nombre) return hijo; Transform res = BuscarHijo(hijo, nombre); if (res != null) return res; } return null; }

    private void Update()
    {
        if (_objetivo == null || saludActual <= 0) return;
        bool mov = false;
        if (_agente != null && _agente.enabled && _agente.isOnNavMesh) {
            float dist = Vector3.Distance(transform.position, _objetivo.position);
            if (dist <= distanciaAtaque) {
                _agente.isStopped = true;
                if (Time.time >= _siguienteGolpe && !SaludJugador.Instancia.EstaMuerto) {
                    SaludJugador s = _objetivo.GetComponent<SaludJugador>();
                    if (s != null) s.RecibirDanio(danioPorGolpe);
                    _siguienteGolpe = Time.time + tiempoEntreGolpes;
                }
            } else { _agente.isStopped = false; _agente.SetDestination(_objetivo.position); }
            mov = _agente.velocity.sqrMagnitude > 0.1f;
        }
        if (mov) _animTimer += Time.deltaTime * 8f;
    }

    private void LateUpdate() { AnimarHuesos(); }

    private void AnimarHuesos()
    {
        float sin = Mathf.Sin(_animTimer); float cos = Mathf.Cos(_animTimer);
        if (_spine01 != null) _spine01.localRotation = _spine01Base * Quaternion.Euler(20f, sin * 3f, cos * 2f);
        if (_shoulderL != null) _shoulderL.localRotation = _shoulderLBase * Quaternion.Euler(0f, 0f, 40f + sin * 5f);
        if (_shoulderR != null) _shoulderR.localRotation = _shoulderRBase * Quaternion.Euler(0f, 0f, -40f - cos * 5f);
        if (_elbowL != null) _elbowL.localRotation = _elbowLBase * Quaternion.Euler(0f, 0f, -25f);
        if (_elbowR != null) _elbowR.localRotation = _elbowRBase * Quaternion.Euler(0f, 0f, 25f);
        float sw = sin * 25f;
        if (_upperLegL != null) _upperLegL.localRotation = _upperLegLBase * Quaternion.Euler(sw, 0f, 0f);
        if (_upperLegR != null) _upperLegR.localRotation = _upperLegRBase * Quaternion.Euler(-sw, 0f, 0f);
        if (_lowerLegL != null) _lowerLegL.localRotation = _lowerLegLBase * Quaternion.Euler(-Mathf.Max(0, -sin) * 30f, 0f, 0f);
        if (_lowerLegR != null) _lowerLegR.localRotation = _lowerLegRBase * Quaternion.Euler(-Mathf.Max(0, sin) * 30f, 0f, 0f);
        if (_hips != null) _hips.localRotation = _hipsBase * Quaternion.Euler(0f, 0f, sin * 3f);
        if (_tiempoDanio > 0f) {
            _tiempoDanio -= Time.deltaTime; float i = Mathf.Clamp01(_tiempoDanio / 0.3f);
            if (_spine01 != null) _spine01.localRotation *= Quaternion.Euler(-50f * i, 0, 0);
            if (_renderers != null && _propBlock != null) {
                Color c = Color.Lerp(Color.white, Color.red, i);
                _propBlock.SetColor("_BaseColor", c); _propBlock.SetColor("_Color", c);
                foreach (var r in _renderers) r.SetPropertyBlock(_propBlock);
            }
        } else if (_tiempoDanio <= 0f && _tiempoDanio > -1f) { if (_renderers != null) foreach (var r in _renderers) r.SetPropertyBlock(null); _tiempoDanio = -2f; }
    }

    public void RecibirDanio(float c) { if (c <= 0f || saludActual <= 0) return; saludActual -= c; _tiempoDanio = 0.3f; if (clipDanioZombi != null) _audioSource.PlayOneShot(clipDanioZombi); else if (clipZombi != null) _audioSource.PlayOneShot(clipZombi); if (saludActual <= 0f) Morir(); }
    private void Morir() { if (GestorPuntuacion.Instancia != null) GestorPuntuacion.Instancia.SumarPuntos(puntosAlMorir); if (_gestorOla != null) _gestorOla.NotificarMuerteEnemigo(); onMorir?.Invoke(); Destroy(gameObject); }
    public void ConfigurarGestorOla(SistemaOlaZombies g) { _gestorOla = g; }
}
