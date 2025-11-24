using UnityEngine;
using UnityEngine.SceneManagement;

public class Mainmenu : MonoBehaviour
{
    public GameObject MainMenuUI;

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("¡Juego cerrado!");
    }
    public void PlayGame()
    {
        Debug.Log("Botón presionado");
        SceneManager.LoadScene("Game");  // Usa exactamente el mismo nombre que en Build Settings
    }

}
