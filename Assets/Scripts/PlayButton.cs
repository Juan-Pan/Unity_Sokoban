using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayButton : MonoBehaviour
{
    public void OnClickPlay()
    {
        Debug.Log("PlayButton presionado");
        SceneManager.LoadScene("Game"); // Cambia "Game" por el nombre exacto de tu escena
    }
    public void OnClickQuit()
    {
        Debug.Log("¡Juego cerrado desde PlayButton!");
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
