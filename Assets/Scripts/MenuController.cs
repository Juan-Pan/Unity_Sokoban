using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MenuController : MonoBehaviour
{
    public LevelManager levelManager;
    private SokobanSolver solver;
    private SokobanUI ui;
    private bool solving = false;

    private void Start()
    {
        solver = gameObject.AddComponent<SokobanSolver>();
        solver.maxTime = 20f;
        solver.maxStates = 30000;
        
        ui = FindObjectOfType<SokobanUI>();
        
        if (levelManager == null)
            levelManager = FindObjectOfType<LevelManager>();
    }

    public void OnResetLevel()
    {
        if (solving)
        {
            StopAllCoroutines();
            solving = false;
        }
        
        levelManager.ReloadCurrentLevel();
        if (ui != null) ui.ResetCounters();
    }

    public void OnNextLevel()
    {
        if (solving)
        {
            StopAllCoroutines();
            solving = false;
        }
        
        levelManager.LoadNextLevel();
        if (ui != null) ui.ResetCounters();
    }

    public void OnPreviousLevel()
    {
        if (solving)
        {
            StopAllCoroutines();
            solving = false;
        }
        
        levelManager.LoadPreviousLevel();
        if (ui != null) ui.ResetCounters();
    }

    public void OnSolver()
    {
        if (solving)
        {
            Debug.LogWarning("Solver ya ejecutándose");
            return;
        }

        StartCoroutine(RunSolver());
    }

    private IEnumerator RunSolver()
    {
        solving = true;

        var data = levelManager.GetCurrentLevelData();
        var goals = levelManager.GetGoalPositions();

        if (data == null || goals == null)
        {
            Debug.LogError("No hay nivel");
            solving = false;
            yield break;
        }

        var player = GameObject.FindGameObjectWithTag("Player");
        var boxes = GameObject.FindGameObjectsWithTag("Box");

        if (player == null)
        {
            Debug.LogError("No hay jugador");
            solving = false;
            yield break;
        }

        Vector2Int pPos = WorldToGrid(player.transform.position);
        List<Vector2Int> bPos = new List<Vector2Int>();
        foreach (var box in boxes)
            bPos.Add(WorldToGrid(box.transform.position));

        Debug.Log($"Buscando solución...");
        
        solver.Init(data, goals);
        var solution = solver.Solve(pPos, bPos);

        if (solution == null || solution.Count == 0)
        {
            Debug.LogWarning("Sin solución");
            solving = false;
            yield break;
        }

        Debug.Log($"Ejecutando {solution.Count} movimientos");

        var pc = player.GetComponent<PlayerController>();
        
        foreach (var move in solution)
        {
            yield return StartCoroutine(ExecuteMove(pc, move));
            yield return new WaitForSeconds(0.15f);
        }

        Debug.Log("Solver completado");
        solving = false;
    }

    private IEnumerator ExecuteMove(PlayerController pc, Vector2Int dir)
    {
        Vector3 movement = new Vector3(dir.x, 0, dir.y);
        
        var tryMove = typeof(PlayerController).GetMethod("tryTomMove",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        
        var isMoving = typeof(PlayerController).GetField("ismoving", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        
        if (tryMove != null && isMoving != null)
        {
            tryMove.Invoke(pc, new object[] { movement });
            
            int wait = 0;
            while ((bool)isMoving.GetValue(pc) && wait < 100)
            {
                wait++;
                yield return null;
            }
        }
    }

    private Vector2Int WorldToGrid(Vector3 pos)
    {
        float cs = levelManager.cellSize;
        return new Vector2Int(
            Mathf.RoundToInt(pos.x / cs),
            Mathf.RoundToInt(-pos.z / cs)
        );
    }
}
