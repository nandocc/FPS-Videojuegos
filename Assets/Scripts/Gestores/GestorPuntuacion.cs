using UnityEngine;

/// <summary>
/// Gestiona la puntuación global del jugador usando un patrón Singleton.
/// </summary>
public class GestorPuntuacion : MonoBehaviour
{
    public static GestorPuntuacion Instancia;

    private int _puntuacionActual = 0;

    private void Awake()
    {
        if (Instancia == null)
        {
            Instancia = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Añade puntos a la puntuación actual.
    /// </summary>
    /// <param name="puntos">Cantidad de puntos a sumar.</param>
    public void SumarPuntos(int puntos)
    {
        _puntuacionActual += puntos;
        Debug.Log($"¡Puntos añadidos! Puntuación actual: {_puntuacionActual}");
        
        // Aquí conectaremos con la UI más adelante
    }

    public int ObtenerPuntuacion()
    {
        return _puntuacionActual;
    }
}
