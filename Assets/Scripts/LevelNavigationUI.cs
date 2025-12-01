using UnityEngine;
using TMPro;

/// <summary>
/// UI para navegación de niveles
/// </summary>
public class LevelNavigationUI : MonoBehaviour
{
    [Header("Referencias")]
    public LevelManager levelManager;
    
    [Header("UI - Textos")]
    public TextMeshProUGUI levelNameText;
    public TextMeshProUGUI levelProgressText;
    
    [Header("UI - Botones (Opcional)")]
    public UnityEngine.UI.Button nextButton;
    public UnityEngine.UI.Button previousButton;
    public UnityEngine.UI.Button resetButton;

    private void Start()
    {
        if (levelManager == null)
            levelManager = FindObjectOfType<LevelManager>();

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

    private void UpdateUI()
    {
        if (levelManager == null) return;

        if (levelNameText != null)
            levelNameText.text = levelManager.GetCurrentLevelName();

        if (levelProgressText != null)
        {
            int current = levelManager.GetCurrentLevelIndex() + 1;
            int total = levelManager.GetTotalLevelCount();
            levelProgressText.text = $"Nivel {current}/{total}";
        }
    }

    public void OnNextLevel()
    {
        if (levelManager != null)
            levelManager.LoadNextLevel();
    }

    public void OnPreviousLevel()
    {
        if (levelManager != null)
            levelManager.LoadPreviousLevel();
    }

    public void OnResetLevel()
    {
        if (levelManager != null)
            levelManager.ReloadCurrentLevel();
    }

    public void GoToLevel(int index)
    {
        if (levelManager != null)
            levelManager.LoadLevel(index);
    }
}
