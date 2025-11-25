using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MenuController : MonoBehaviour
{
    public LevelManager levelManager; // Cambiado de ProceduralLevelGenerator a LevelManager
    private SokobanSolver solver;
    private SokobanUI uiController;
    private bool isSolving = false;

    private void Start()
    {
        solver = gameObject.AddComponent<SokobanSolver>();
        uiController = FindObjectOfType<SokobanUI>();
        
        // Busca el LevelManager si no está asignado
        if (levelManager == null)
        {
            levelManager = FindObjectOfType<LevelManager>();
        }
    }

    public void OnResetLevel()
    {
        if (isSolving)
        {
            StopAllCoroutines();
            isSolving = false;
        }
        
        levelManager.ReloadCurrentLevel();
        
        // Resetea contadores de UI
        if (uiController != null)
        {
            uiController.ResetCounters();
        }
    }

    public void OnNextLevel()
    {
        if (isSolving)
        {
            StopAllCoroutines();
            isSolving = false;
        }
        
        levelManager.LoadNextLevel();
        
        if (uiController != null)
        {
            uiController.ResetCounters();
        }
    }

    public void OnPreviousLevel()
    {
        if (isSolving)
        {
            StopAllCoroutines();
            isSolving = false;
        }
        
        levelManager.LoadPreviousLevel();
        
        if (uiController != null)
        {
            uiController.ResetCounters();
        }
    }

    public void OnSolver()
    {
        if (isSolving)
        {
            Debug.Log("El solver ya está ejecutándose");
            return;
        }

        Debug.Log("Activando solver...");
        StartCoroutine(SolveAndExecute());
    }

    private IEnumerator SolveAndExecute()
    {
        isSolving = true;

        // Obtiene el estado actual del nivel
        var levelData = levelManager.GetCurrentLevelData();
        var goalPositions = levelManager.GetGoalPositions();

        if (levelData == null || goalPositions == null)
        {
            Debug.LogError("No hay nivel cargado");
            isSolving = false;
            yield break;
        }

        // Encuentra el jugador y las cajas actuales
        var player = GameObject.FindGameObjectWithTag("Player");
        var boxes = GameObject.FindGameObjectsWithTag("Box");

        if (player == null)
        {
            Debug.LogError("No se encontró el jugador");
            isSolving = false;
            yield break;
        }

        Vector2Int playerPos = WorldToGrid(player.transform.position);
        List<Vector2Int> boxPositions = new List<Vector2Int>();

        foreach (var box in boxes)
        {
            boxPositions.Add(WorldToGrid(box.transform.position));
        }

        // Inicializa y ejecuta el solver
        solver.Initialize(levelData, goalPositions);
        var solution = solver.Solve(playerPos, boxPositions);

        if (solution == null || solution.Count == 0)
        {
            Debug.LogWarning("No se encontró solución para el nivel actual");
            isSolving = false;
            yield break;
        }

        Debug.Log($"¡Solución encontrada! Ejecutando {solution.Count} movimientos...");

        // Ejecuta la solución
        var playerController = player.GetComponent<PlayerController>();
        
        foreach (var move in solution)
        {
            // Simula la pulsación de tecla correspondiente
            yield return StartCoroutine(ExecuteMove(playerController, move));
            
            // Pequeña pausa entre movimientos para visualización
            yield return new WaitForSeconds(0.3f);
        }

        Debug.Log("¡Solver completado!");
        isSolving = false;
    }

    private IEnumerator ExecuteMove(PlayerController playerController, Vector2Int direction)
    {
        // Convierte la dirección a Vector3 y ejecuta el movimiento
        Vector3 movement = new Vector3(direction.x, 0, -direction.y);
        
        // Accede al método privado mediante reflexión
        var isMovingField = typeof(PlayerController).GetField("ismoving", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        
        var tryMoveMethod = typeof(PlayerController).GetMethod("tryTomMove",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        
        if (tryMoveMethod != null)
        {
            tryMoveMethod.Invoke(playerController, new object[] { movement });
            
            // Espera a que termine el movimiento
            while ((bool)isMovingField.GetValue(playerController))
            {
                yield return null;
            }
        }
    }

    private Vector2Int WorldToGrid(Vector3 worldPos)
    {
        float cellSize = levelManager.cellSize;
        int x = Mathf.RoundToInt(worldPos.x / cellSize);
        int y = Mathf.RoundToInt(-worldPos.z / cellSize);
        return new Vector2Int(x, y);
    }
}
