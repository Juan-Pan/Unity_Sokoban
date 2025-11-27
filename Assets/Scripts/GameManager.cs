using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public static Color NormalColor = new Color(1f, 0.63f, 0f, 1f); // Naranja
    public static Color HighlightColor = new Color(0f, 1f, 0.17f, 1f); // Verde
    
    public LevelManager levelManager; // Referencia al LevelManager
    
    private void Awake()
    {
        // Patrón Singleton mejorado
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if(Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Busca el LevelManager si no está asignado
        if (levelManager == null)
        {
            levelManager = FindObjectOfType<LevelManager>();
            
            if (levelManager == null)
            {
                Debug.LogWarning("GameManager: No se encontró LevelManager en la escena");
            }
        }
    }
    
    public void CheckWinCondition()
    {
        // Validación de seguridad
        if (Instance == null)
        {
            Debug.LogError("GameManager.Instance es null en CheckWinCondition");
            return;
        }

        var boxArray = GameObject.FindGameObjectsWithTag("Box");
        var goalArray = GameObject.FindGameObjectsWithTag("Goal");
        
        if (boxArray.Length == 0)
        {
            Debug.LogWarning("No hay cajas en la escena");
            return;
        }
        
        if (goalArray.Length == 0)
        {
            Debug.LogWarning("No hay metas en la escena");
            return;
        }

        int boxesOnGoal = 0;
        
        foreach(var box in boxArray)
        {
            var boxController = box.GetComponent<BoxController>();
            if (boxController != null && boxController.OnGoal)
            {
                boxesOnGoal++;
            }
        }
        
        if (boxesOnGoal == goalArray.Length && boxesOnGoal == boxArray.Length)
        {
            Debug.Log($"?? ¡GANASTE el nivel {levelManager?.GetCurrentLevelName()}!");
            Debug.Log($"   Cajas en meta: {boxesOnGoal}/{boxArray.Length}");
            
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
            Debug.Log("Cargando siguiente nivel...");
            levelManager.LoadNextLevel();
        }
        else
        {
            Debug.LogWarning("LevelManager es null, no se puede cargar el siguiente nivel");
        }
    }
}
