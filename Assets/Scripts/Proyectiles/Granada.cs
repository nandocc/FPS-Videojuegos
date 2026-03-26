using UnityEngine;

public class Granada : MonoBehaviour
{
    [Header("Ajustes de explosion")]
    public float delayExplosion = 3f;
    public float radioExplosion = 5f;
    public float fuerzaExplosion = 700f;
    public float danoMaximo = 100f;
    public GameObject efectoExplosion;

    private float _cuentaAtras;
    private bool _haExplotado = false;

    private void Start()
    {
        _cuentaAtras = delayExplosion;
    }

    private void Update()
    {
        _cuentaAtras -= Time.deltaTime;
        if (_cuentaAtras <= 0f && !_haExplotado)
        {
            Explotar();
        }
    }

    private void Explotar()
    {
        _haExplotado = true;

        if (efectoExplosion != null)
        {
            Instantiate(efectoExplosion, transform.position, transform.rotation);
        }

        Collider[] colliders = Physics.OverlapSphere(transform.position, radioExplosion);
        foreach (Collider cercano in colliders)
        {
            Rigidbody rb = cercano.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddExplosionForce(fuerzaExplosion, transform.position, radioExplosion);
            }

            float distancia = Vector3.Distance(transform.position, cercano.transform.position);
            float factorDano = Mathf.Clamp01(1f - (distancia / radioExplosion));
            float danoFinal = danoMaximo * factorDano;

            Diana diana = cercano.GetComponentInParent<Diana>();
            if (diana != null)
            {
                diana.RecibirDanio(danoFinal);
            }

            EnemigoZombie enemigo = cercano.GetComponentInParent<EnemigoZombie>();
            if (enemigo != null)
            {
                enemigo.RecibirDanio(danoFinal);
            }


        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radioExplosion);
    }
}
