using UnityEngine;
using UnityEngine.InputSystem;

public class LanzadorGranadas : MonoBehaviour
{
    [Header("Configuración de Lanzamiento")]
    public GameObject prefabGranada;
    public Transform puntoLanzamiento;
    public float fuerzaLanzamiento = 35f; // Rango aumentado
    public int cantidadGranadas = 0; // Inicia sin granadas

    private BalanceoArma _balanceo;

    private void Start()
    {
        cantidadGranadas = 0;
        _balanceo = GetComponentInChildren<BalanceoArma>();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.gKey.wasPressedThisFrame)
        {
            if (cantidadGranadas > 0)
            {
                Lanzar();
            }
            else
            {
                Debug.Log("Sin granadas!");
            }
        }
    }

    private void Lanzar()
    {
        if (prefabGranada == null || puntoLanzamiento == null) return;

        // Trigger de animación procedural
        if (_balanceo != null) _balanceo.RealizarAnimacionLanzamiento();

        cantidadGranadas--;
        
        GameObject granadaObj = Instantiate(prefabGranada, puntoLanzamiento.position, puntoLanzamiento.rotation);
        
        Rigidbody rb = granadaObj.GetComponent<Rigidbody>();
        if (rb == null)
        {
            // Si el prefab no tiene RB, se lo añadimos o damos error
            rb = granadaObj.AddComponent<Rigidbody>();
        }

        // Aplicamos fuerza hacia adelante de la cámara (puntoLanzamiento suele ser hijo de la cámara)
        rb.AddForce(puntoLanzamiento.forward * fuerzaLanzamiento, ForceMode.Impulse);
        
        // Añadimos un poco de rotación aleatoria para que se vea más natural
        rb.AddTorque(new Vector3(Random.Range(0, 500), Random.Range(0, 500), Random.Range(0, 500)));

        Debug.Log($"Granada lanzada! Quedan: {cantidadGranadas}");
    }
}
