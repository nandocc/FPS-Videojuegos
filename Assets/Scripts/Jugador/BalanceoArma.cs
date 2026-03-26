using UnityEngine;
using UnityEngine.InputSystem;

public class BalanceoArma : MonoBehaviour
{
    [Header("Sway (Rotación por Ratón)")]
    public float intensidadSway = 1.5f;
    public float suavizadoSway = 10f;
    public float maxSway = 5f;

    [Header("Bobbing (Movimiento por Caminar)")]
    public float intensidadBob = 0.05f;
    public float velocidadBob = 10f;
    public float suavizadoBob = 5f;

    [Header("Retroceso (Recoil Visual)")]
    public float intensidadRetroceso = 2f;
    public float suavizadoRetroceso = 5f;
    public float recuperacionRetroceso = 10f;

    [Header("Lanzamiento (Animación Procedural)")]
    public float intensidadLanzamiento = 0.2f;
    public float suavizadoLanzamiento = 8f;
    
    private Vector3 _posicionInicial;
    private Quaternion _rotacionInicial;
    private Vector2 _inputRaton;
    private float _timerBob;
    private float _recoilActual;
    private float _offsetLanzamiento;

    private CharacterController _pjs; // Para detectar si se mueve

    private void Start()
    {
        _posicionInicial = transform.localPosition;
        _rotacionInicial = transform.localRotation;
        _pjs = GetComponentInParent<CharacterController>();
    }

    private void Update()
    {
        // 1. Obtener Input
        if (Mouse.current != null)
        {
            _inputRaton = Mouse.current.delta.ReadValue();
        }

        // 2. Recuperar retroceso y lanzamiento gradualmente
        _recoilActual = Mathf.Lerp(_recoilActual, 0, Time.deltaTime * recuperacionRetroceso);
        _offsetLanzamiento = Mathf.Lerp(_offsetLanzamiento, 0, Time.deltaTime * suavizadoLanzamiento);

        AplicarSway();
        AplicarBobbing();
    }

    public void AplicarRetroceso()
    {
        _recoilActual += intensidadRetroceso;
    }

    public void RealizarAnimacionLanzamiento()
    {
        _offsetLanzamiento = intensidadLanzamiento;
    }

    private void AplicarSway()
    {
        // Calcular rotación basada en el movimiento del ratón + retroceso
        float rotX = (_inputRaton.y * intensidadSway) - _recoilActual;
        float rotY = -_inputRaton.x * intensidadSway;

        // Limitar (Clamp)
        rotX = Mathf.Clamp(rotX, -maxSway - 10f, maxSway);
        rotY = Mathf.Clamp(rotY, -maxSway, maxSway);

        Quaternion rotTarget = Quaternion.Euler(rotX, rotY, 0);
        transform.localRotation = Quaternion.Slerp(transform.localRotation, _rotacionInicial * rotTarget, Time.deltaTime * suavizadoSway);
    }

    private void AplicarBobbing()
    {
        Vector3 posicionFinal = _posicionInicial;

        // Aplicamos el offset de lanzamiento (empuje hacia adelante)
        posicionFinal += Vector3.forward * _offsetLanzamiento;

        // Solo hacer bobbing si el jugador se mueve en el suelo
        if (_pjs != null && _pjs.isGrounded && _pjs.velocity.magnitude > 0.1f)
        {
            _timerBob += Time.deltaTime * velocidadBob;
            
            // Calculamos desplazamiento en seno/coseno
            float offsetX = Mathf.Cos(_timerBob) * intensidadBob;
            float offsetY = Mathf.Sin(_timerBob * 2f) * intensidadBob;

            posicionFinal += new Vector3(offsetX, offsetY, 0);
        }
        else
        {
            _timerBob = 0; // Reset
        }

        transform.localPosition = Vector3.Lerp(transform.localPosition, posicionFinal, Time.deltaTime * suavizadoBob);
    }
}
