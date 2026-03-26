using UnityEngine;

public class GranadaPickup : MonoBehaviour
{
    public int cantidadGranadas = 2;
    public float velocidadRotacion = 100f;
    public float amplitudFlote = 0.25f;
    public float frecuenciaFlote = 2f;

    private Vector3 _posInicial;

    private void Start()
    {
        _posInicial = transform.position;
    }

    private void Update()
    {
        // Hacer que rote y flote para que sea visible (feedback visual)
        transform.Rotate(Vector3.up * velocidadRotacion * Time.deltaTime);
        
        float nuevoY = _posInicial.y + Mathf.Sin(Time.time * frecuenciaFlote) * amplitudFlote;
        transform.position = new Vector3(transform.position.x, nuevoY, transform.position.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            LanzadorGranadas lanzador = other.GetComponentInChildren<LanzadorGranadas>();
            if (lanzador != null)
            {
                lanzador.cantidadGranadas += cantidadGranadas;
                Debug.Log($"¡Granadas recolectadas! +{cantidadGranadas}");
                
                // Podríamos añadir un sonido aquí
                Destroy(gameObject);
            }
        }
    }
}
