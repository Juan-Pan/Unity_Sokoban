using UnityEngine;
using TMPro;

/// <summary>
/// Ejemplo de cómo usar el LevelManager para cargar niveles desde archivo
/// Adjunta este script a un GameObject con botones UI
/// </summary>
public class LevelNavigationUI : MonoBehaviour
{
    [Header("Referencias")]
    public LevelManager levelManager;
    
    [Header("UI - Textos")]
    public TextMeshProUGUI levelNameText;
    public TextMeshProUGUI levelInfoText;
    public TextMeshProUGUI levelProgressText;
    
    [Header("UI - Botones (Opcional)")]
    public UnityEngine.UI.Button nextButton;
    public UnityEngine.UI.Button previousButton;
    public UnityEngine.UI.Button resetButton;

    private void Start()
    {
        // Busca el LevelManager si no está asignado
        if (levelManager == null)
        {
            levelManager = FindObjectOfType<LevelManager>();
        }

        // Configura botones si están asignados
        if (nextButton != null)
            nextButton.onClick.AddListener(OnNextLevel);
        
        if (previousButton != null)
            previousButton.onClick.AddListener(OnPreviousLevel);
        
        if (resetButton != null)
            resetButton.onClick.AddListener(OnResetLevel);

        UpdateUI();
    }

    private void Update()
    {
        UpdateUI();
    }

    /// <summary>
    /// Actualiza los textos de la UI con información del nivel actual
    /// </summary>
    private void UpdateUI()
    {
        if (levelManager == null)
            return;

        // Nombre del nivel
        if (levelNameText != null)
        {
            levelNameText.text = levelManager.GetCurrentLevelName();
        }

        // Información del nivel
        if (levelInfoText != null)
        {
            string difficulty = levelManager.GetCurrentLevelDifficulty();
            var currentLevel = levelManager.GetCurrentLevel();
            
            if (currentLevel != null)
            {
                levelInfoText.text = $"{difficulty} - {currentLevel.boxPositions.Count} cajas - {currentLevel.author}";
            }
        }

        // Progreso de niveles
        if (levelProgressText != null)
        {
            int current = levelManager.GetCurrentLevelIndex() + 1;
            int total = levelManager.GetTotalLevelCount();
            levelProgressText.text = $"Nivel {current}/{total}";
        }
    }

    // Métodos públicos para botones
    public void OnNextLevel()
    {
        if (levelManager != null)
        {
            levelManager.LoadNextLevel();
            Debug.Log("? Siguiente nivel");
        }
    }

    public void OnPreviousLevel()
    {
        if (levelManager != null)
        {
            levelManager.LoadPreviousLevel();
            Debug.Log("? Nivel anterior");
        }
    }

    public void OnResetLevel()
    {
        if (levelManager != null)
        {
            levelManager.ReloadCurrentLevel();
            Debug.Log("? Nivel reiniciado");
        }
    }

    // Método para ir a un nivel específico
    public void GoToLevel(int levelIndex)
    {
        if (levelManager != null)
        {
            levelManager.LoadLevel(levelIndex);
            Debug.Log($"Cargando nivel {levelIndex + 1}");
        }
    }

    // Método para mostrar información completa en Console
    [ContextMenu("Mostrar Info del Nivel")]
    public void ShowLevelInfo()
    {
        if (levelManager == null)
        {
            Debug.LogWarning("LevelManager no asignado");
            return;
        }

        var level = levelManager.GetCurrentLevel();
        if (level == null)
        {
            Debug.LogWarning("No hay nivel cargado");
            return;
        }

        Debug.Log("???????????????????????????????????");
        Debug.Log($"Nivel: {level.levelName} (#{level.levelNumber})");
        Debug.Log($"Autor: {level.author}");
        Debug.Log($"Dificultad: {level.difficulty}");
        Debug.Log($"Tamaño: {level.width}x{level.height}");
        Debug.Log($"Cajas: {level.boxPositions.Count}");
        Debug.Log($"Metas: {level.goalPositions.Count}");
        Debug.Log($"Progreso: {levelManager.GetCurrentLevelIndex() + 1}/{levelManager.GetTotalLevelCount()}");
        Debug.Log("???????????????????????????????????");
    }

    // Método para listar todos los niveles cargados
    [ContextMenu("Listar Todos los Niveles")]
    public void ListAllLevels()
    {
        if (levelManager == null)
        {
            Debug.LogWarning("LevelManager no asignado");
            return;
        }

        int totalLevels = levelManager.GetTotalLevelCount();
        
        Debug.Log($"???????????????????????????????????");
        Debug.Log($"TOTAL DE NIVELES CARGADOS: {totalLevels}");
        Debug.Log($"???????????????????????????????????");
        
        // Guarda el nivel actual
        int currentIndex = levelManager.GetCurrentLevelIndex();
        
        // Itera por todos los niveles
        for (int i = 0; i < totalLevels; i++)
        {
            levelManager.LoadLevel(i);
            var level = levelManager.GetCurrentLevel();
            
            if (level != null)
            {
                string marker = (i == currentIndex) ? "? " : "  ";
                Debug.Log($"{marker}{i + 1:00}. {level.levelName,-20} | {level.difficulty,-8} | {level.boxPositions.Count} cajas | {level.author}");
            }
        }
        
        // Restaura el nivel actual
        levelManager.LoadLevel(currentIndex);
        
        Debug.Log($"???????????????????????????????????");
    }
}
