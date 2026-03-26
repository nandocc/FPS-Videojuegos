using UnityEngine;

public class Bala : MonoBehaviour
{
    public float velocidad = 400f;
    public float vidaUtil = 2f;
    public int danio = 1;

    private void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.useGravity = false;
            rb.isKinematic = false;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.linearVelocity = transform.forward * velocidad;
        }

        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador != null)
        {
            Collider colJugador = jugador.GetComponent<Collider>();
            Collider colBala = GetComponent<Collider>();
            if (colJugador != null && colBala != null)
            {
                Physics.IgnoreCollision(colBala, colJugador);
            }
        }

        Destroy(gameObject, vidaUtil);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player")) return;

        Bala otraBala = collision.gameObject.GetComponent<Bala>();
        if (otraBala != null)
        {
            Collider colBala = GetComponent<Collider>();
            if (colBala != null && collision.collider != null)
            {
                Physics.IgnoreCollision(colBala, collision.collider);
            }
            return;
        }

        Diana diana = collision.gameObject.GetComponentInParent<Diana>();
        if (diana != null)
        {
            diana.RecibirDanio(danio);
            Destroy(gameObject);
            return;
        }

        EnemigoZombie enemigo = collision.gameObject.GetComponentInParent<EnemigoZombie>();
        if (enemigo != null)
        {
            enemigo.RecibirDanio(danio);
            Destroy(gameObject);
            return;
        }



        Destroy(gameObject);
    }
}
