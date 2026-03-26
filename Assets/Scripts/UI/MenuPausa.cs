using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class MenuPausa : MonoBehaviour
{
    private bool estaPausado = false;
    
    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (estaPausado) ResumirJuego();
            else PausarJuego();
        }
    }

    private void PausarJuego()
    {
        estaPausado = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumirJuego()
    {
        estaPausado = false;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnGUI()
    {
        if (!estaPausado) return;

        // Fondo semi-transparente
        GUI.color = new Color(0, 0, 0, 0.8f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);

        GUI.color = Color.white;
        float btnWidth = 280f;
        float btnHeight = 50f;
        float padding = 20f;
        
        string nombreEscena = SceneManager.GetActiveScene().name;
        bool esNivelJuego = nombreEscena.Contains("Galeria") || nombreEscena.Contains("Nivel1") || nombreEscena.Contains("Boss");
        bool esNivelExtra = nombreEscena.Contains("Nivel1") || nombreEscena.Contains("Boss");

        float numButtons = 1f; // "Salir" siempre está
        if (esNivelJuego) numButtons += 2f; // "Resumir" y "Menú Principal"
        if (esNivelExtra) numButtons += 1f; // "Ir a Galería"

        float totalHeight = (numButtons * btnHeight) + ((numButtons - 1) * padding);
        float startY = (Screen.height - totalHeight) / 2f;
        float currentY = startY;

        GUIStyle btnStyle = new GUIStyle(GUI.skin.button) { fontSize = 18, fontStyle = FontStyle.Bold };

        // 1. Resumir (si estamos en juego)
        if (esNivelJuego)
        {
            if (GUI.Button(new Rect(Screen.width / 2f - btnWidth / 2f, currentY, btnWidth, btnHeight), "Resumir Juego", btnStyle))
            {
                ResumirJuego();
            }
            currentY += btnHeight + padding;
        }

        // 2. Galería de Tiro (solo desde un nivel)
        if (esNivelExtra)
        {
            if (GUI.Button(new Rect(Screen.width / 2f - btnWidth / 2f, currentY, btnWidth, btnHeight), "Ir a Galeria de Tiro", btnStyle))
            {
                Time.timeScale = 1f;
                // Asegurarse de quitar espacios o usar el string exacto si varía.
                SceneManager.LoadScene("01 Galeria de tiro");
            }
            currentY += btnHeight + padding;
        }

        // 3. Menú Principal (si estamos en juego)
        if (esNivelJuego)
        {
            if (GUI.Button(new Rect(Screen.width / 2f - btnWidth / 2f, currentY, btnWidth, btnHeight), "Regresar al Menu Principal", btnStyle))
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene("MenuPrincipal"); // Regresa a la primera escena construida (presumiblemente Menú)
            }
            currentY += btnHeight + padding;
        }

        // 4. Salir
        if (GUI.Button(new Rect(Screen.width / 2f - btnWidth / 2f, currentY, btnWidth, btnHeight), "Salir del Juego", btnStyle))
        {
            Application.Quit();
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #endif
        }
    }
}
