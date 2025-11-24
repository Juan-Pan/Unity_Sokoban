using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Ejemplos de código para casos de uso avanzados del sistema Sokoban
/// Este archivo es solo para referencia, no necesitas añadirlo a tu proyecto
/// </summary>
public class SokobanAdvancedExamples : MonoBehaviour
{
    // EJEMPLO 1: Generar nivel de dificultad específica
    public void GenerateLevelByDifficulty(string difficulty)
    {
        var generator = FindObjectOfType<ProceduralLevelGenerator>();
        
        switch (difficulty.ToLower())
        {
            case "easy":
                generator.width = 6;
                generator.height = 5;
                generator.boxCount = 2;
                break;
            case "medium":
                generator.width = 8;
                generator.height = 6;
                generator.boxCount = 3;
                break;
            case "hard":
                generator.width = 10;
                generator.height = 8;
                generator.boxCount = 4;
                break;
            case "expert":
                generator.width = 12;
                generator.height = 10;
                generator.boxCount = 5;
                break;
        }
        
        generator.GenerateProceduralLevel();
    }

    // EJEMPLO 2: Obtener hint (siguiente mejor movimiento)
    public Vector2Int GetNextBestMove()
    {
        var generator = FindObjectOfType<ProceduralLevelGenerator>();
        var player = GameObject.FindGameObjectWithTag("Player");
        var boxes = GameObject.FindGameObjectsWithTag("Box");
        
        if (player == null) return Vector2Int.zero;

        // Obtiene estado actual
        Vector2Int playerPos = WorldToGrid(player.transform.position, generator.cellSize);
        List<Vector2Int> boxPositions = new List<Vector2Int>();
        
        foreach (var box in boxes)
        {
            boxPositions.Add(WorldToGrid(box.transform.position, generator.cellSize));
        }

        // Resuelve y obtiene primer movimiento
        var solver = gameObject.AddComponent<SokobanSolver>();
        solver.Initialize(generator.GetCurrentLevelData(), generator.GetGoalPositions());
        var solution = solver.Solve(playerPos, boxPositions);
        Destroy(solver);

        if (solution != null && solution.Count > 0)
        {
            return solution[0]; // Primer movimiento de la solución óptima
        }

        return Vector2Int.zero;
    }

    // EJEMPLO 3: Guardar y cargar niveles
    [System.Serializable]
    public class LevelData
    {
        public int width;
        public int height;
        public int[] levelArray; // Matriz serializada
        public Vector2Int playerPos;
        public List<Vector2Int> boxes;
        public List<Vector2Int> goals;
    }

    public void SaveCurrentLevel(string filename)
    {
        var generator = FindObjectOfType<ProceduralLevelGenerator>();
        var levelMatrix = generator.GetCurrentLevelData();
        
        var levelData = new LevelData
        {
            width = levelMatrix.GetLength(1),
            height = levelMatrix.GetLength(0),
            levelArray = new int[levelMatrix.Length],
            playerPos = generator.GetPlayerStartPosition(),
            boxes = generator.GetBoxStartPositions(),
            goals = generator.GetGoalPositions()
        };

        // Serializa matriz 2D a 1D
        int index = 0;
        for (int y = 0; y < levelData.height; y++)
        {
            for (int x = 0; x < levelData.width; x++)
            {
                levelData.levelArray[index++] = levelMatrix[y, x];
            }
        }

        string json = JsonUtility.ToJson(levelData, true);
        System.IO.File.WriteAllText(Application.persistentDataPath + "/" + filename + ".json", json);
        Debug.Log($"Nivel guardado en: {Application.persistentDataPath}/{filename}.json");
    }

    public void LoadLevel(string filename)
    {
        string path = Application.persistentDataPath + "/" + filename + ".json";
        
        if (!System.IO.File.Exists(path))
        {
            Debug.LogError($"Archivo no encontrado: {path}");
            return;
        }

        string json = System.IO.File.ReadAllText(path);
        LevelData levelData = JsonUtility.FromJson<LevelData>(json);

        // Reconstruye matriz 2D
        int[,] levelMatrix = new int[levelData.height, levelData.width];
        int index = 0;
        for (int y = 0; y < levelData.height; y++)
        {
            for (int x = 0; x < levelData.width; x++)
            {
                levelMatrix[y, x] = levelData.levelArray[index++];
            }
        }

        // Aquí instanciarías el nivel usando levelMatrix, levelData.playerPos, etc.
        Debug.Log($"Nivel cargado desde: {path}");
    }

    // EJEMPLO 4: Calcular dificultad estimada de un nivel
    public float EstimateLevelDifficulty()
    {
        var generator = FindObjectOfType<ProceduralLevelGenerator>();
        var solver = gameObject.AddComponent<SokobanSolver>();
        
        solver.Initialize(generator.GetCurrentLevelData(), generator.GetGoalPositions());
        var solution = solver.Solve(
            generator.GetPlayerStartPosition(), 
            generator.GetBoxStartPositions()
        );
        
        Destroy(solver);

        if (solution == null) return 100f; // Nivel imposible

        // Factores de dificultad:
        // - Número de movimientos totales
        // - Número de empujes
        // - Tamaño del mapa
        // - Número de cajas

        int totalMoves = solution.Count;
        int pushCount = CountPushes(solution);
        int mapSize = generator.width * generator.height;
        int boxCount = generator.boxCount;

        float difficulty = (totalMoves * 0.3f) + 
                          (pushCount * 2f) + 
                          (mapSize * 0.1f) + 
                          (boxCount * 5f);

        return difficulty;
    }

    private int CountPushes(List<Vector2Int> solution)
    {
        // Simplificado: en la solución real necesitarías verificar
        // si cada movimiento empuja una caja
        return solution.Count / 3; // Estimación aproximada
    }

    // EJEMPLO 5: Sistema de estrellas basado en eficiencia
    public int CalculateStars(int playerMoves, int optimalMoves)
    {
        float efficiency = (float)optimalMoves / playerMoves;

        if (efficiency >= 1.0f) return 3; // Perfecto
        if (efficiency >= 0.8f) return 2; // Bueno
        if (efficiency >= 0.6f) return 1; // Aceptable
        return 0; // Mejorable
    }

    // EJEMPLO 6: Undo/Redo System
    [System.Serializable]
    public class GameStateSnapshot
    {
        public Vector3 playerPosition;
        public List<Vector3> boxPositions;
    }

    private Stack<GameStateSnapshot> undoStack = new Stack<GameStateSnapshot>();
    private Stack<GameStateSnapshot> redoStack = new Stack<GameStateSnapshot>();

    public void SaveStateForUndo()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        var boxes = GameObject.FindGameObjectsWithTag("Box");

        var snapshot = new GameStateSnapshot
        {
            playerPosition = player.transform.position,
            boxPositions = new List<Vector3>()
        };

        foreach (var box in boxes)
        {
            snapshot.boxPositions.Add(box.transform.position);
        }

        undoStack.Push(snapshot);
        redoStack.Clear(); // Limpia redo al hacer nuevo movimiento
    }

    public void Undo()
    {
        if (undoStack.Count == 0) return;

        // Guarda estado actual para redo
        SaveStateForRedo();

        var snapshot = undoStack.Pop();
        RestoreState(snapshot);
    }

    public void Redo()
    {
        if (redoStack.Count == 0) return;

        var snapshot = redoStack.Pop();
        RestoreState(snapshot);
        undoStack.Push(snapshot);
    }

    private void SaveStateForRedo()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        var boxes = GameObject.FindGameObjectsWithTag("Box");

        var snapshot = new GameStateSnapshot
        {
            playerPosition = player.transform.position,
            boxPositions = new List<Vector3>()
        };

        foreach (var box in boxes)
        {
            snapshot.boxPositions.Add(box.transform.position);
        }

        redoStack.Push(snapshot);
    }

    private void RestoreState(GameStateSnapshot snapshot)
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        var boxes = GameObject.FindGameObjectsWithTag("Box");

        player.transform.position = snapshot.playerPosition;

        for (int i = 0; i < boxes.Length && i < snapshot.boxPositions.Count; i++)
        {
            boxes[i].transform.position = snapshot.boxPositions[i];
        }
    }

    // EJEMPLO 7: Timer y record de tiempo
    private float levelStartTime;
    private Dictionary<string, float> levelRecords = new Dictionary<string, float>();

    public void StartLevelTimer()
    {
        levelStartTime = Time.time;
    }

    public float GetCurrentTime()
    {
        return Time.time - levelStartTime;
    }

    public void SaveRecord(string levelId)
    {
        float completionTime = GetCurrentTime();
        
        if (!levelRecords.ContainsKey(levelId) || completionTime < levelRecords[levelId])
        {
            levelRecords[levelId] = completionTime;
            Debug.Log($"¡Nuevo record! Tiempo: {completionTime:F2}s");
        }
    }

    // EJEMPLO 8: Tutorial interactivo
    public void ShowTutorial()
    {
        // Genera un nivel tutorial simple
        var generator = FindObjectOfType<ProceduralLevelGenerator>();
        generator.width = 6;
        generator.height = 5;
        generator.boxCount = 1;
        generator.GenerateProceduralLevel();

        // Aquí mostrarías UI con instrucciones
        Debug.Log("Tutorial: Usa WASD para mover, empuja la caja a la meta verde");
    }

    // EJEMPLO 9: Replay system
    public class ReplayData
    {
        public List<Vector2Int> moves = new List<Vector2Int>();
        public float[] timestamps;
    }

    private ReplayData currentReplay = new ReplayData();

    public void RecordMove(Vector2Int move)
    {
        currentReplay.moves.Add(move);
    }

    public void PlayReplay()
    {
        StartCoroutine(PlayReplayCoroutine());
    }

    private System.Collections.IEnumerator PlayReplayCoroutine()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        var playerController = player.GetComponent<PlayerController>();

        foreach (var move in currentReplay.moves)
        {
            // Ejecuta movimiento
            Vector3 movement = new Vector3(move.x, 0, -move.y);
            // Aquí ejecutarías el movimiento...
            
            yield return new WaitForSeconds(0.3f);
        }
    }

    // EJEMPLO 10: Verificar si un nivel es imposible desde el estado actual
    public bool IsCurrentStateWinnable()
    {
        var generator = FindObjectOfType<ProceduralLevelGenerator>();
        var player = GameObject.FindGameObjectWithTag("Player");
        var boxes = GameObject.FindGameObjectsWithTag("Box");

        Vector2Int playerPos = WorldToGrid(player.transform.position, generator.cellSize);
        List<Vector2Int> boxPositions = new List<Vector2Int>();

        foreach (var box in boxes)
        {
            boxPositions.Add(WorldToGrid(box.transform.position, generator.cellSize));
        }

        var solver = gameObject.AddComponent<SokobanSolver>();
        solver.Initialize(generator.GetCurrentLevelData(), generator.GetGoalPositions());
        var solution = solver.Solve(playerPos, boxPositions);
        Destroy(solver);

        return solution != null;
    }

    // Utilidad: Convertir posición del mundo a grid
    private Vector2Int WorldToGrid(Vector3 worldPos, float cellSize)
    {
        int x = Mathf.RoundToInt(worldPos.x / cellSize);
        int y = Mathf.RoundToInt(-worldPos.z / cellSize);
        return new Vector2Int(x, y);
    }
}
