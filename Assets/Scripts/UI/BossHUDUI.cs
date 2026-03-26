using UnityEngine;

public class BossHUDUI : MonoBehaviour
{
    private void OnGUI()
    {
        GUI.color = Color.white;
        DibujarMira();
        DibujarEfectoDanio();
        
        if (BossLevelDirector.Instancia != null)
        {
            if (BossLevelDirector.Instancia.EsGameOver())
            {
                DibujarGameOver();
                return;
            }
            else if (BossLevelDirector.Instancia.EsperandoReintento())
            {
                DibujarReintento();
                return;
            }
            else if (BossLevelDirector.Instancia.EstaEnPreparacion())
            {
                DibujarPreparacion();
                DibujarHUDJugador();
                return;
            }
            else if (BossLevelDirector.Instancia.BossDerrotado())
            {
                DibujarVictoria();
                return;
            }
            
            // Combat HUD
            DibujarVidaBoss();
            DibujarHUDJugador();
            DibujarMensajesTemporales();
        }
    }

    // ==================== MENSAJES TEMPORALES (RECOMPENSAS Y ALERTAS) ====================
    private void DibujarMensajesTemporales()
    {
        if (BossLevelDirector.Instancia == null) return;
        
        if (BossLevelDirector.Instancia.MostrarMsgGranada())
        {
            GUIStyle estiloG = new GUIStyle(GUI.skin.label) { fontSize = 32, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            estiloG.normal.textColor = new Color(0, 1, 0, 0.9f); // Verde
            GUI.Label(new Rect(0, Screen.height * 0.65f, Screen.width, 50), "+1 GRANADA OBTENIDA!", estiloG);
        }

        if (BossLevelDirector.Instancia.MostrarMsgDebilitado())
        {
            GUIStyle estiloD = new GUIStyle(GUI.skin.label) { fontSize = 42, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            estiloD.normal.textColor = new Color(1, 0.5f, 0, 0.9f); // Naranja
            GUI.Label(new Rect(0, Screen.height * 0.25f, Screen.width, 80), "¡EL BOSS SE ESTA DEBILITANDO!", estiloD);
        }
    }

    // ==================== CROSSHAIR ====================
    private void DibujarMira()
    {
        if (BossLevelDirector.Instancia != null && BossLevelDirector.Instancia.EsGameOver()) return;
        float size = 10f;
        float thickness = 2.5f;
        Vector2 center = new Vector2(Screen.width / 2f, Screen.height / 2f);
        GUI.color = new Color(0f, 1f, 0f, 0.8f);
        GUI.DrawTexture(new Rect(center.x - size, center.y - thickness / 2f, size * 2f, thickness), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(center.x - thickness / 2f, center.y - size, thickness, size * 2f), Texture2D.whiteTexture);
    }

    // ==================== ALL PLAYER HUD (single method, no duplicates) ====================
    private void DibujarHUDJugador()
    {
        GUI.color = Color.white;
        
        // ---- TOP LEFT: Score ----
        if (GestorPuntuacion.Instancia != null)
        {
            GUIStyle estiloPts = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold };
            estiloPts.normal.textColor = Color.yellow;
            GUI.Label(new Rect(25, 15, 350, 35), "PUNTOS: " + GestorPuntuacion.Instancia.ObtenerPuntuacion(), estiloPts);
        }

        // ---- BOTTOM LEFT: Health bar + Stamina bar + Lives + Grenades ----
        float x = 25f;
        
        // -- HEALTH BAR --
        SaludJugador salud = SaludJugador.Instancia;
        if (salud != null)
        {
            float yHP = Screen.height - 100f;
            float wHP = 220f;
            float hHP = 18f;
            
            // Label
            GUIStyle estiloHP = new GUIStyle(GUI.skin.label) { fontSize = 14, fontStyle = FontStyle.Bold };
            estiloHP.normal.textColor = Color.white;
            GUI.Label(new Rect(x, yHP - 18, 220, 18), "SALUD  " + Mathf.CeilToInt(salud.saludActual) + "/" + Mathf.CeilToInt(salud.saludMaxima), estiloHP);
            
            // Bar background
            GUI.color = new Color(0, 0, 0, 0.7f);
            GUI.DrawTexture(new Rect(x, yHP, wHP, hHP), Texture2D.whiteTexture);
            // Bar fill
            float p = salud.ObtenerPorcentajeSalud();
            GUI.color = Color.Lerp(Color.red, Color.green, p);
            GUI.DrawTexture(new Rect(x + 2, yHP + 2, (wHP - 4) * p, hHP - 4), Texture2D.whiteTexture);

            // Lives (next to health bar)
            if (BossLevelDirector.Instancia != null)
            {
                GUIStyle estiloV = new GUIStyle(GUI.skin.label) { fontSize = 14, fontStyle = FontStyle.Bold };
                estiloV.normal.textColor = Color.cyan;
                GUI.Label(new Rect(x + wHP + 10, yHP, 120, 18), "VIDAS: " + BossLevelDirector.Instancia.VidasRestantes(), estiloV);
            }
        }
        
        // -- STAMINA BAR --
        ControladorJugador jugador = ControladorJugador.Instancia;
        if (jugador != null)
        {
            float yST = Screen.height - 55f;
            float wST = 220f;
            float hST = 10f;
            
            GUIStyle estiloST = new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold };
            estiloST.normal.textColor = Color.white;
            GUI.Label(new Rect(x, yST - 15, 220, 15), "STAMINA", estiloST);
            
            GUI.color = new Color(0, 0, 0, 0.7f);
            GUI.DrawTexture(new Rect(x, yST, wST, hST), Texture2D.whiteTexture);
            float pST = jugador.staminaActual / jugador.staminaMaxima;
            GUI.color = jugador.agotado && Mathf.FloorToInt(Time.time * 4) % 2 == 0 ? new Color(1, 0.5f, 0) : Color.yellow;
            GUI.DrawTexture(new Rect(x + 2, yST + 2, (wST - 4) * pST, hST - 4), Texture2D.whiteTexture);
        }

        // -- GRENADES (bottom left, below stamina) --
        LanzadorGranadas lg = FindObjectOfType<LanzadorGranadas>();
        if (lg != null)
        {
            GUIStyle estiloG = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold };
            estiloG.normal.textColor = Color.cyan;
            GUI.Label(new Rect(x, Screen.height - 30, 250, 25), "GRANADAS: " + lg.cantidadGranadas, estiloG);
        }

        // ---- BOTTOM RIGHT: Ammo ----
        GestorArmas ga = FindObjectOfType<GestorArmas>();
        if (ga != null)
        {
            var arma = ga.ObtenerArmaActual();
            if (arma != null)
            {
                GUIStyle estiloA = new GUIStyle(GUI.skin.label) { fontSize = 28, fontStyle = FontStyle.Bold, alignment = TextAnchor.LowerRight };
                estiloA.normal.textColor = Color.white;
                GUI.Label(new Rect(Screen.width - 280, Screen.height - 70, 250, 50), $"{arma.municionActual} / {arma.municionMaxima}", estiloA);
            }
        }
    }

    // ==================== DAMAGE FLASH ====================
    private void DibujarEfectoDanio()
    {
        if (BossLevelDirector.Instancia != null && BossLevelDirector.Instancia.EsGameOver()) return;
        if (SaludJugador.efectoDanioUI > 0f)
        {
            float alpha = Mathf.Clamp01(SaludJugador.efectoDanioUI / 0.5f) * 0.4f;
            GUI.color = new Color(1f, 0f, 0f, alpha);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        }
    }

    // ==================== PREPARATION SCREEN ====================
    private void DibujarPreparacion()
    {
        float prep = BossLevelDirector.Instancia.ObtenerTimerPreparacion();
        GUI.color = new Color(0, 0, 0, 0.6f);
        GUI.DrawTexture(new Rect(0, Screen.height / 2 - 100, Screen.width, 200), Texture2D.whiteTexture);
        
        GUIStyle estiloTitulo = new GUIStyle(GUI.skin.label) { fontSize = 40, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, wordWrap = true };
        estiloTitulo.normal.textColor = Color.red;
        GUI.Label(new Rect(0, Screen.height / 2 - 80, Screen.width, 60), "PREPARATE PARA EL BOSS!", estiloTitulo);
        
        GUIStyle estiloTimer = new GUIStyle(GUI.skin.label) { fontSize = 30, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, wordWrap = true };
        estiloTimer.normal.textColor = Color.yellow;
        GUI.Label(new Rect(0, Screen.height / 2 - 10, Screen.width, 50), "COMBATE EN: " + Mathf.CeilToInt(prep) + "s", estiloTimer);
    }

    // ==================== REINTENTO ====================
    private void DibujarReintento()
    {
        GUI.color = new Color(0.1f, 0, 0, 0.7f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        
        GUIStyle estiloTitulo = new GUIStyle(GUI.skin.label) { fontSize = 54, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        estiloTitulo.normal.textColor = Color.yellow;
        GUI.Label(new Rect(0, Screen.height / 2 - 80, Screen.width, 80), "HAS PERDIDO UNA VIDA", estiloTitulo);
        
        GUIStyle estiloSub = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Normal, alignment = TextAnchor.MiddleCenter };
        estiloSub.normal.textColor = Color.white;
        GUI.Label(new Rect(0, Screen.height / 2, Screen.width, 40), "Presiona ENTER para reintentar la pelea", estiloSub);
    }

    // ==================== GAME OVER ====================
    private void DibujarGameOver()
    {
        GUI.color = new Color(0.15f, 0, 0, 0.85f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        
        GUIStyle estiloTitulo = new GUIStyle(GUI.skin.label) { fontSize = 64, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        estiloTitulo.normal.textColor = Color.red;
        GUI.Label(new Rect(0, Screen.height / 2 - 100, Screen.width, 80), "HAS MUERTO", estiloTitulo);
        
        GUIStyle estiloSub = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Normal, alignment = TextAnchor.MiddleCenter };
        estiloSub.normal.textColor = Color.white;
        GUI.Label(new Rect(0, Screen.height / 2 + 10, Screen.width, 40), "Presiona ENTER para volver al Menu Principal", estiloSub);
    }

    // ==================== VICTORY ====================
    private void DibujarVictoria()
    {
        GUIStyle estilo = new GUIStyle(GUI.skin.label) { fontSize = 42, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        estilo.normal.textColor = Color.green;
        GUI.Label(new Rect(0, Screen.height / 2 - 50, Screen.width, 100), "BOSS DERROTADO!\nVICTORIA", estilo);
    }

    // ==================== BOSS HEALTH BAR ====================
    private void DibujarVidaBoss()
    {
        EnemigoZombie boss = BossLevelDirector.Instancia.bossEnemigo;
        BossHabilidades habs = BossLevelDirector.Instancia.habilidadesBoss;
        if (boss == null || habs == null) return;
        
        float w = Screen.width * 0.6f;
        float h = 25f;
        float xB = (Screen.width - w) / 2f;
        float yB = 50f;
        
        // Boss name
        GUIStyle estiloNombre = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        estiloNombre.normal.textColor = Color.white;
        GUI.Label(new Rect(xB, yB - 30, w, 25), habs.nombreBoss, estiloNombre);
        
        // Bar background
        GUI.color = new Color(0, 0, 0, 0.8f);
        GUI.DrawTexture(new Rect(xB, yB, w, h), Texture2D.whiteTexture);
        // Bar fill
        float p = boss.saludActual / boss.saludMaxima;
        GUI.color = new Color(0.85f, 0.1f, 0.1f);
        GUI.DrawTexture(new Rect(xB + 3, yB + 3, (w - 6) * p, h - 6), Texture2D.whiteTexture);
    }
}
