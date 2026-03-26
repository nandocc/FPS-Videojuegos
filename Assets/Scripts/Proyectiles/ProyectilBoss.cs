using UnityEngine;

public class ProyectilBoss : MonoBehaviour
{
    public float danio = 20f;
    public float vidaUtil = 5f;
    public GameObject efectoImpacto;

    private void Start()
    {
        // Se destruye automáticamente después de cierto tiempo para no llenar la memoria
        Destroy(gameObject, vidaUtil);
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Si golpea al jugador, le hace daño
        if (collision.gameObject.CompareTag("Player"))
        {
            SaludJugador salud = collision.gameObject.GetComponent<SaludJugador>();
            if (salud != null)
            {
                salud.RecibirDanio(danio);
            }
        }

        // Crear efecto de impacto si existe
        if (efectoImpacto != null)
        {
            Instantiate(efectoImpacto, transform.position, Quaternion.identity);
        }

        // Destruir el proyectil al chocar con cualquier cosa
        Destroy(gameObject);
    }
}
