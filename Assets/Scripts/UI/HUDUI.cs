using UnityEngine;

public class HUDUI : MonoBehaviour
{
    private void OnGUI()
    {
        // Si estamos en el nivel del boss, dejar que BossHUDUI maneje la interfaz
        if (BossLevelDirector.Instancia != null) return;

        DibujarMira();
        DibujarPuntuacion();
        DibujarSalud();
        DibujarStamina();
        DibujarEfectoDanio();
        DibujarTemporizadorSupervivencia();
    }

    private void DibujarEfectoDanio()
    {
        if (SaludJugador.efectoDanioUI > 0f)
        {
            // Interpolar alfa: cuando es 0.5s el alfa es max, bajando a 0
            float alpha = Mathf.Clamp01(SaludJugador.efectoDanioUI / 0.5f) * 0.4f;
            GUI.color = new Color(1f, 0f, 0f, alpha);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        }
    }

    private void DibujarMira()
    {
        float size = 10f;
        float thickness = 2.5f;
        Vector2 center = new Vector2(Screen.width / 2f, Screen.height / 2f);

        GUI.color = new Color(0f, 1f, 0f, 0.8f);
        GUI.DrawTexture(new Rect(center.x - size, center.y - thickness / 2f, size * 2f, thickness), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(center.x - thickness / 2f, center.y - size, thickness, size * 2f), Texture2D.whiteTexture);
    }

    private void DibujarPuntuacion()
    {
        if (GestorPuntuacion.Instancia == null) return;

        GUI.color = Color.white;
        GUIStyle estilo = new GUIStyle(GUI.skin.label)
        {
            fontSize = 24,
            fontStyle = FontStyle.Bold
        };
        estilo.normal.textColor = Color.yellow;

        int puntos = GestorPuntuacion.Instancia.ObtenerPuntuacion();
        GUI.Label(new Rect(20, 20, 320, 40), "PUNTUACION: " + puntos, estilo);
    }

    private void DibujarSalud()
    {
        SaludJugador salud = SaludJugador.Instancia;
        if (salud == null) return;

        float x = 20f;
        float y = 100f; // Bajado de 60 para evitar solapamiento con Puntuación
        float width = 240f;
        float height = 18f;

        GUI.color = Color.black;
        GUI.DrawTexture(new Rect(x, y, width, height), Texture2D.whiteTexture);

        float porcentaje = Mathf.Clamp01(salud.ObtenerPorcentajeSalud());
        GUI.color = Color.Lerp(Color.red, Color.green, porcentaje);
        GUI.DrawTexture(new Rect(x + 2f, y + 2f, (width - 4f) * porcentaje, height - 4f), Texture2D.whiteTexture);

        GUIStyle estilo = new GUIStyle(GUI.skin.label)
        {
            fontSize = 16,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleLeft
        };
        estilo.normal.textColor = Color.white;

        GUI.Label(new Rect(x, y - 22f, 240f, 20f), "SALUD: " + Mathf.CeilToInt(salud.saludActual), estilo);
    }

    private void DibujarStamina()
    {
        ControladorJugador jugador = ControladorJugador.Instancia;
        if (jugador == null) return;

        float x = 20f;
        float y = 145f; // Bajado de 100 para seguir a la salud
        float width = 240f;
        float height = 12f;

        GUI.color = Color.black;
        GUI.DrawTexture(new Rect(x, y, width, height), Texture2D.whiteTexture);

        float porcentaje = Mathf.Clamp01(jugador.staminaActual / jugador.staminaMaxima);
        
        // Naranja/Amarillo parpadeante si está agotado
        if (jugador.agotado && Mathf.FloorToInt(Time.time * 4) % 2 == 0)
        {
            GUI.color = new Color(1f, 0.5f, 0f); // Naranja
        }
        else
        {
            GUI.color = Color.yellow;
        }

        GUI.DrawTexture(new Rect(x + 2f, y + 2f, (width - 4f) * porcentaje, height - 4f), Texture2D.whiteTexture);

        GUIStyle estilo = new GUIStyle(GUI.skin.label)
        {
            fontSize = 12,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleLeft
        };
        estilo.normal.textColor = Color.white;

        GUI.Label(new Rect(x, y - 18f, 240f, 20f), "STAMINA", estilo);
    }

    private void DibujarTemporizadorSupervivencia()
    {
        if (Level1Director.Instancia == null) return;

        GUIStyle estilo = new GUIStyle(GUI.skin.label)
        {
            fontSize = 28,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.UpperCenter
        };

        if (Level1Director.Instancia != null && Level1Director.Instancia.EstaEnPreparacion())
        {
            float prep = Level1Director.Instancia.ObtenerTimerPreparacion();
            
            // Debug para consola para ver si está entrando aquí
            if (Time.frameCount % 60 == 0) Debug.Log("Dibujando HUD de navegación: " + prep);

            // Fondo oscuro para contraste (usamos un Rect un poco más grande)
            GUI.color = Color.white; 
            GUI.backgroundColor = Color.black;
            GUI.Box(new Rect(Screen.width * 0.5f - 300f, 40f, 600f, 80f), "Fase de Preparación");
            
            estilo.fontSize = 32;
            estilo.normal.textColor = Color.yellow;
            GUI.Label(new Rect(Screen.width * 0.5f - 250f, 60f, 500f, 50f), "¡PREPÁRATE! Horda en: " + Mathf.CeilToInt(prep) + "s", estilo);
            return;
        }

        float tiempo = Level1Director.Instancia.ObtenerTiempoRestante();
        bool completado = Level1Director.Instancia.ObjetivoCompletado();
        
        if (completado)
        {
            GUI.color = Color.white; 
            GUI.backgroundColor = Color.black;
            GUI.Box(new Rect(Screen.width * 0.5f - 300f, Screen.height * 0.5f - 40f, 600f, 80f), "Victoria");
            
            estilo.fontSize = 36;
            estilo.normal.textColor = Color.green;
            GUI.Label(new Rect(Screen.width * 0.5f - 300f, Screen.height * 0.5f - 20f, 600f, 50f), "⭐ ¡NIVEL 1 COMPLETADO! ⭐", estilo);
            return;
        }

        estilo.normal.textColor = Color.white;
        string texto = "SOBREVIVE: " + Mathf.CeilToInt(tiempo) + "s";
        GUI.Label(new Rect(Screen.width * 0.5f - 180f, 20f, 360f, 40f), texto, estilo);

        // --- Mensaje de Cambio de Fase ---
        string msjFase = Level1Director.Instancia.mensajeFaseActual;
        if (!string.IsNullOrEmpty(msjFase))
        {
            GUIStyle estiloFase = new GUIStyle(estilo) { fontSize = 24, normal = { textColor = new Color(1f, 0.6f, 0f) } }; // Naranja
            GUI.Label(new Rect(Screen.width * 0.5f - 400f, 80f, 800f, 40f), msjFase, estiloFase);
        }

        // --- Estado de Arma y Munición ---
        if (Level1Director.Instancia.saludJugador != null)
        {
            GestorArmas gestorArmas = Level1Director.Instancia.saludJugador.GetComponent<GestorArmas>();
            if (gestorArmas != null)
            {
                var armaActual = gestorArmas.ObtenerArmaActual();
                if (armaActual != null)
                {
                    GUIStyle estAmmo = new GUIStyle(estilo) { fontSize = 32, alignment = TextAnchor.MiddleRight };
                    
                    // Si queda poca munición (<= 25%) o está recargando, mostrar en rojo
                    if ((float)armaActual.municionActual / armaActual.municionMaxima <= 0.25f || gestorArmas.estadoActual == GestorArmas.EstadoArma.Reloading)
                        estAmmo.normal.textColor = Color.red;

                    string txtAmmo = $"{armaActual.municionActual} / {armaActual.municionMaxima}";
                    GUI.Label(new Rect(Screen.width - 320f, Screen.height - 80f, 300f, 50f), txtAmmo, estAmmo);
                }
            }
        }

        // --- Aviso de Recarga Manual ---
        if (DisparoJugador.tiempoAvisoRecarga > 0f)
        {
            GUIStyle estAvisoR = new GUIStyle(estilo) { fontSize = 32, normal = { textColor = Color.yellow } };
            GUI.Label(new Rect(Screen.width * 0.5f - 300f, Screen.height * 0.5f + 40f, 600f, 40f), "¡Presione R para Recargar!", estAvisoR);
        }
    }
}
