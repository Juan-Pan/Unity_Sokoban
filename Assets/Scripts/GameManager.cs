using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public static Color NormalColor = new Color(1f, 0.63f, 0f, 1f); // Naranja
    public static Color HighlightColor = new Color(0f, 1f, 0.17f, 1f); // Verde
    
    public LevelManager levelManager; // Referencia al LevelManager
    
    public void Awake()
    {
        if(Instance == null)
        {
            DontDestroyOnLoad(gameObject);
            Instance = this;
        }
        else if(Instance != this)
        {
            Destroy(gameObject);
        }

        // Busca el LevelManager si no está asignado
        if (levelManager == null)
        {
            levelManager = FindObjectOfType<LevelManager>();
        }
    }
    
    public void CheckWinCondition()
    {
        var num = 0;
        var boxArray = GameObject.FindGameObjectsWithTag("Box");
        var goalArray = GameObject.FindGameObjectsWithTag("Goal");
        
        foreach(var box in boxArray)
        {
            if(box.GetComponent<BoxController>().OnGoal)
            {
                num++;
            }
        }
        
        if (num == goalArray.Length)
        {
            Debug.Log($"¡GANASTE el nivel {levelManager?.GetCurrentLevelName()}!");
            
            // Auto-carga el siguiente nivel después de 2 segundos
            if (levelManager != null)
            {
                Invoke(nameof(LoadNextLevel), 2f);
            }
        }
    }

    private void LoadNextLevel()
    {
        if (levelManager != null)
        {
            levelManager.LoadNextLevel();
        }
    }
}
