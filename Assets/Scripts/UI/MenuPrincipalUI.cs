using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuPrincipalUI : MonoBehaviour
{
    [Header("Botones")]
    [SerializeField] private Button botonJugar;
    [SerializeField] private Button botonGaleria;
    [SerializeField] private Button botonSalir;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (botonJugar != null) botonJugar.onClick.AddListener(Jugar);
        if (botonGaleria != null) botonGaleria.onClick.AddListener(Galeria);
        if (botonSalir != null) botonSalir.onClick.AddListener(Salir);
    }

    public void Jugar()
    {
        SceneManager.LoadScene("02 Nivel1");
    }

    public void Galeria()
    {
        SceneManager.LoadScene("01 Galeria de tiro");
    }

    public void Salir()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
