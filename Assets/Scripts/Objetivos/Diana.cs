using System.Collections;
using UnityEngine;

public class Diana : MonoBehaviour
{
    [Tooltip("Puntos que otorga esta diana al ser destruida.")]
    public int puntosOtorgados = 50;

    private float _salud = 1f;
    private bool _destruida = false;
    private Collider _collider;
    private MeshRenderer _renderer;

    private void Awake()
    {
        _collider = GetComponent<Collider>();
        _renderer = GetComponent<MeshRenderer>();
    }

    public void RecibirDanio(float danio)
    {
        if (_destruida) return;

        _salud -= danio;
        if (_salud <= 0f)
        {
            Destruirse();
        }
    }

    private void Destruirse()
    {
        _destruida = true;

        if (GestorPuntuacion.Instancia != null)
        {
            GestorPuntuacion.Instancia.SumarPuntos(puntosOtorgados);
        }

        if (_collider != null) _collider.enabled = false;
        if (_renderer != null) _renderer.enabled = false;

        StartCoroutine(ReaparecerRutina());
    }

    private IEnumerator ReaparecerRutina()
    {
        yield return new WaitForSeconds(5f);

        _salud = 1f;
        _destruida = false;
        if (_collider != null) _collider.enabled = true;
        if (_renderer != null) _renderer.enabled = true;
    }
}
