using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Componente opcional para ejecutar el solver de forma más controlada
/// y con mejor visualización del proceso
/// </summary>
public class SolverVisualizer : MonoBehaviour
{
    public LevelManager levelManager; // Cambiado de ProceduralLevelGenerator a LevelManager
    public float moveDelay = 0.3f; // Delay entre movimientos
    public bool showDebugPath = true;
    
    private LineRenderer pathRenderer;
    private List<Vector3> currentPath = new List<Vector3>();

    private void Start()
    {
        // Busca el LevelManager si no está asignado
        if (levelManager == null)
        {
            levelManager = FindObjectOfType<LevelManager>();
        }

        // Crea un LineRenderer para visualizar el camino
        if (showDebugPath)
        {
            GameObject pathObj = new GameObject("SolutionPath");
            pathRenderer = pathObj.AddComponent<LineRenderer>();
            pathRenderer.startWidth = 0.1f;
            pathRenderer.endWidth = 0.1f;
            pathRenderer.material = new Material(Shader.Find("Sprites/Default"));
            pathRenderer.startColor = Color.yellow;
            pathRenderer.endColor = Color.green;
            pathRenderer.positionCount = 0;
        }
    }

    // Método público para usar en OnClick del Inspector
    public void VisualizeSolution()
    {
        StartCoroutine(ShowSolutionPath());
    }

    private IEnumerator ShowSolutionPath()
    {
        if (levelManager == null)
        {
            Debug.LogError("SolverVisualizer: levelManager no está asignado");
            yield break;
        }

        var levelData = levelManager.GetCurrentLevelData();
        var goalPositions = levelManager.GetGoalPositions();
        
        if (levelData == null || goalPositions == null)
        {
            Debug.LogError("SolverVisualizer: No hay datos de nivel válidos");
            yield break;
        }

        var player = GameObject.FindGameObjectWithTag("Player");
        var boxes = GameObject.FindGameObjectsWithTag("Box");

        if (player == null)
        {
            Debug.LogError("SolverVisualizer: No se encontró el jugador");
            yield break;
        }

        Vector2Int playerPos = WorldToGrid(player.transform.position);
        List<Vector2Int> boxPositions = new List<Vector2Int>();

        foreach (var box in boxes)
        {
            boxPositions.Add(WorldToGrid(box.transform.position));
        }

        var solver = gameObject.AddComponent<SokobanSolver>();
        solver.Init(levelData, goalPositions); // ? CORREGIDO: Init en lugar de Initialize
        
        Debug.Log("Calculando solución...");
        var solution = solver.Solve(playerPos, boxPositions);
        
        Destroy(solver);

        if (solution == null || solution.Count == 0)
        {
            Debug.LogWarning("No hay solución para visualizar");
            yield break;
        }

        // Construye el camino
        currentPath.Clear();
        currentPath.Add(player.transform.position);

        Vector3 currentPos = player.transform.position;
        foreach (var move in solution)
        {
            Vector3 movement = new Vector3(move.x, 0, move.y) * levelManager.cellSize;
            currentPos += movement;
            currentPath.Add(currentPos);
        }

        // Dibuja el camino
        if (pathRenderer != null)
        {
            pathRenderer.positionCount = currentPath.Count;
            for (int i = 0; i < currentPath.Count; i++)
            {
                pathRenderer.SetPosition(i, currentPath[i] + Vector3.up * 0.1f);
            }
        }

        Debug.Log($"Camino visualizado: {solution.Count} movimientos");
        
        // Oculta el camino después de 5 segundos
        yield return new WaitForSeconds(5f);
        
        if (pathRenderer != null)
        {
            pathRenderer.positionCount = 0;
        }
    }

    private Vector2Int WorldToGrid(Vector3 worldPos)
    {
        float cellSize = levelManager.cellSize;
        int x = Mathf.RoundToInt(worldPos.x / cellSize);
        int y = Mathf.RoundToInt(-worldPos.z / cellSize);
        return new Vector2Int(x, y);
    }

    public void ClearPath()
    {
        if (pathRenderer != null)
        {
            pathRenderer.positionCount = 0;
        }
        currentPath.Clear();
    }
}
