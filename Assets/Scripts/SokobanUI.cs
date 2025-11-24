using UnityEngine;
using TMPro;

/// <summary>
/// UI Controller para mostrar información del solver y estadísticas del nivel
/// </summary>
public class SokobanUI : MonoBehaviour
{
    public TextMeshProUGUI movesText;
    public TextMeshProUGUI pushesText;
    public TextMeshProUGUI boxesOnGoalText;
    public TextMeshProUGUI levelStatusText;
    
    private int totalMoves = 0;
    private int totalPushes = 0;

    private void Update()
    {
        UpdateUI();
    }

    private void UpdateUI()
    {
        // Cuenta cajas en metas
        var boxes = GameObject.FindGameObjectsWithTag("Box");
        int boxesOnGoal = 0;
        
        foreach (var box in boxes)
        {
            var boxController = box.GetComponent<BoxController>();
            if (boxController != null && boxController.OnGoal)
            {
                boxesOnGoal++;
            }
        }

        // Actualiza textos
        if (movesText != null)
            movesText.text = $"Movimientos: {totalMoves}";
        
        if (pushesText != null)
            pushesText.text = $"Empujes: {totalPushes}";
        
        if (boxesOnGoalText != null)
            boxesOnGoalText.text = $"Cajas en meta: {boxesOnGoal}/{boxes.Length}";
        
        if (levelStatusText != null)
        {
            if (boxesOnGoal == boxes.Length && boxes.Length > 0)
                levelStatusText.text = "¡NIVEL COMPLETADO! ??";
            else
                levelStatusText.text = "Jugando...";
        }
    }

    public void IncrementMoves()
    {
        totalMoves++;
    }

    public void IncrementPushes()
    {
        totalPushes++;
    }

    public void ResetCounters()
    {
        totalMoves = 0;
        totalPushes = 0;
    }

    public void ShowSolverInfo(int moves, int pushes, int iterations)
    {
        if (levelStatusText != null)
        {
            levelStatusText.text = $"Solver: {moves} movimientos, {pushes} empujes, {iterations} iteraciones";
        }
    }
}
