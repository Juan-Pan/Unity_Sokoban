using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class ProceduralLevelGenerator : MonoBehaviour
{
    public GameObject wallPrefab, playerPrefab, boxPrefab, goalPrefab;
    public float cellSize = 1f;
    public int width = 8;
    public int height = 6;
    public int boxCount = 3;
    public int maxGenerationAttempts = 50; // Intentos para generar nivel solucionable

    private List<GameObject> spawnedObjects = new List<GameObject>();
    private int[,] currentLevelData;
    private Vector2Int playerStartPos;
    private List<Vector2Int> boxStartPositions;
    private List<Vector2Int> goalPositions;

    void Start()
    {
        GenerateProceduralLevel();
        CenterCameraOnLevel();
    }

    public void GenerateProceduralLevel()
    {
        // Limpia nivel anterior
        foreach (var obj in spawnedObjects)
            Destroy(obj);
        spawnedObjects.Clear();

        bool levelGenerated = false;
        int attempts = 0;

        while (!levelGenerated && attempts < maxGenerationAttempts)
        {
            attempts++;
            Debug.Log($"Intento de generación #{attempts}");

            // Genera nivel candidato
            if (GenerateLevelCandidate())
            {
                // Verifica si es solucionable
                if (VerifyLevelIsSolvable())
                {
                    levelGenerated = true;
                    Debug.Log($"¡Nivel solucionable generado en intento #{attempts}!");
                }
                else
                {
                    Debug.Log($"Nivel no solucionable, reintentando...");
                }
            }
        }

        if (!levelGenerated)
        {
            Debug.LogWarning("No se pudo generar nivel solucionable, usando nivel simple");
            GenerateSimpleSolvableLevel();
        }

        // Instancia el nivel
        InstantiateLevel();
    }

    // Genera un nivel candidato con reverse solving (método más confiable)
    private bool GenerateLevelCandidate()
    {
        currentLevelData = new int[height, width];
        boxStartPositions = new List<Vector2Int>();
        goalPositions = new List<Vector2Int>();

        // Crea bordes
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                if (y == 0 || y == height - 1 || x == 0 || x == width - 1)
                    currentLevelData[y, x] = 1;

        // Añade algunas paredes internas aleatorias para más complejidad
        int internalWalls = Random.Range(1, 4);
        for (int i = 0; i < internalWalls; i++)
        {
            int x = Random.Range(2, width - 2);
            int y = Random.Range(2, height - 2);
            if (currentLevelData[y, x] == 0)
                currentLevelData[y, x] = 1;
        }

        // Obtiene posiciones libres válidas
        List<Vector2Int> freePositions = GetValidFreePositions();

        if (freePositions.Count < boxCount * 2 + 1)
        {
            Debug.LogWarning("No hay suficientes posiciones libres");
            return false;
        }

        // MÉTODO REVERSE SOLVING: Genera nivel desde la solución
        // 1. Coloca metas en posiciones válidas
        for (int i = 0; i < boxCount && freePositions.Count > 0; i++)
        {
            int idx = Random.Range(0, freePositions.Count);
            var pos = freePositions[idx];
            
            if (IsValidGoalPosition(pos))
            {
                goalPositions.Add(pos);
                currentLevelData[pos.y, pos.x] = 4;
                freePositions.RemoveAt(idx);
            }
        }

        if (goalPositions.Count < boxCount)
        {
            Debug.LogWarning("No se pudieron colocar todas las metas");
            return false;
        }

        // 2. Coloca cajas inicialmente EN las metas (estado ganador)
        boxStartPositions = new List<Vector2Int>(goalPositions);

        // 3. "Retrocede" las cajas desde las metas (esto garantiza solución)
        int movesBack = Random.Range(3, 8); // Número de movimientos hacia atrás
        for (int move = 0; move < movesBack; move++)
        {
            // Selecciona una caja aleatoria para mover
            int boxIdx = Random.Range(0, boxStartPositions.Count);
            Vector2Int currentBoxPos = boxStartPositions[boxIdx];

            // Intenta moverla en una dirección aleatoria válida
            var directions = new List<Vector2Int>
            {
                new Vector2Int(0, -1), new Vector2Int(1, 0),
                new Vector2Int(0, 1), new Vector2Int(-1, 0)
            };

            // Mezcla direcciones
            for (int i = 0; i < directions.Count; i++)
            {
                int randomIdx = Random.Range(i, directions.Count);
                var temp = directions[i];
                directions[i] = directions[randomIdx];
                directions[randomIdx] = temp;
            }

            bool moved = false;
            foreach (var dir in directions)
            {
                Vector2Int newBoxPos = currentBoxPos - dir; // Retrocede la caja
                Vector2Int playerPosNeeded = currentBoxPos + dir; // Jugador del otro lado

                if (IsValidMoveBack(newBoxPos, playerPosNeeded, boxIdx))
                {
                    boxStartPositions[boxIdx] = newBoxPos;
                    moved = true;
                    break;
                }
            }

            if (!moved)
            {
                // Si no se pudo mover, está bien, seguimos con otra caja
                continue;
            }
        }

        // 4. Coloca jugador en posición válida
        List<Vector2Int> playerPositions = GetValidPlayerPositions();
        if (playerPositions.Count == 0)
        {
            Debug.LogWarning("No hay posición válida para el jugador");
            return false;
        }

        playerStartPos = playerPositions[Random.Range(0, playerPositions.Count)];
        currentLevelData[playerStartPos.y, playerStartPos.x] = 2;

        // Marca cajas en el mapa
        foreach (var box in boxStartPositions)
        {
            currentLevelData[box.y, box.x] = 3;
        }

        return true;
    }

    private bool IsValidMoveBack(Vector2Int newBoxPos, Vector2Int playerPos, int movingBoxIdx)
    {
        // Verifica que la nueva posición de la caja sea válida
        if (newBoxPos.x <= 0 || newBoxPos.x >= width - 1 || 
            newBoxPos.y <= 0 || newBoxPos.y >= height - 1)
            return false;

        if (currentLevelData[newBoxPos.y, newBoxPos.x] == 1) // Pared
            return false;

        // Verifica que no haya otra caja en la nueva posición
        for (int i = 0; i < boxStartPositions.Count; i++)
        {
            if (i != movingBoxIdx && boxStartPositions[i] == newBoxPos)
                return false;
        }

        // Verifica que la posición del jugador sea válida
        if (playerPos.x <= 0 || playerPos.x >= width - 1 || 
            playerPos.y <= 0 || playerPos.y >= height - 1)
            return false;

        if (currentLevelData[playerPos.y, playerPos.x] == 1) // Pared
            return false;

        // No debe haber otra caja donde iría el jugador
        if (boxStartPositions.Any(b => b == playerPos))
            return false;

        return true;
    }

    private List<Vector2Int> GetValidFreePositions()
    {
        List<Vector2Int> positions = new List<Vector2Int>();
        
        for (int y = 1; y < height - 1; y++)
        {
            for (int x = 1; x < width - 1; x++)
            {
                if (currentLevelData[y, x] == 0)
                {
                    Vector2Int pos = new Vector2Int(x, y);
                    if (IsValidBoxPosition(pos, currentLevelData))
                    {
                        positions.Add(pos);
                    }
                }
            }
        }
        
        return positions;
    }

    private List<Vector2Int> GetValidPlayerPositions()
    {
        List<Vector2Int> positions = new List<Vector2Int>();
        
        for (int y = 1; y < height - 1; y++)
        {
            for (int x = 1; x < width - 1; x++)
            {
                Vector2Int pos = new Vector2Int(x, y);
                
                if (currentLevelData[y, x] == 0 && !boxStartPositions.Contains(pos))
                {
                    positions.Add(pos);
                }
            }
        }
        
        return positions;
    }

    private bool IsValidGoalPosition(Vector2Int pos)
    {
        // La meta no debe estar en esquinas completamente bloqueadas
        int wallCount = 0;
        Vector2Int[] dirs = { 
            new Vector2Int(0, -1), new Vector2Int(1, 0), 
            new Vector2Int(0, 1), new Vector2Int(-1, 0) 
        };
        
        foreach (var dir in dirs)
        {
            Vector2Int check = pos + dir;
            if (check.x < 0 || check.x >= width || check.y < 0 || check.y >= height)
                continue;
            if (currentLevelData[check.y, check.x] == 1)
                wallCount++;
        }
        
        return wallCount < 2; // Al menos 3 lados libres
    }

    // Checa si la posición es válida para una caja/meta (no esquinas, no rodeada)
    bool IsValidBoxPosition(Vector2Int pos, int[,] matrix)
    {
        int w = matrix.GetLength(1);
        int h = matrix.GetLength(0);

        // Evita esquinas del mapa
        if ((pos.x == 1 && pos.y == 1) ||
            (pos.x == 1 && pos.y == h - 2) ||
            (pos.x == w - 2 && pos.y == 1) ||
            (pos.x == w - 2 && pos.y == h - 2))
            return false;

        // Evita posiciones rodeadas por paredes
        int wallCount = 0;
        Vector2Int[] dirs = { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };
        foreach (var dir in dirs)
        {
            Vector2Int check = pos + dir;
            if (check.x < 0 || check.x >= w || check.y < 0 || check.y >= h) continue;
            if (matrix[check.y, check.x] == 1) wallCount++;
        }
        
        if (wallCount >= 2) return false;

        return true;
    }

    // Verifica que el nivel sea solucionable usando el solver
    private bool VerifyLevelIsSolvable()
    {
        var solver = gameObject.AddComponent<SokobanSolver>();
        solver.Initialize(currentLevelData, goalPositions);
        
        var solution = solver.Solve(playerStartPos, new List<Vector2Int>(boxStartPositions));
        
        Destroy(solver);
        
        return solution != null && solution.Count > 0;
    }

    // Genera un nivel simple garantizado solucionable
    private void GenerateSimpleSolvableLevel()
    {
        currentLevelData = new int[height, width];
        boxStartPositions = new List<Vector2Int>();
        goalPositions = new List<Vector2Int>();

        // Bordes
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                if (y == 0 || y == height - 1 || x == 0 || x == width - 1)
                    currentLevelData[y, x] = 1;

        // Configuración simple en línea
        int centerY = height / 2;
        
        playerStartPos = new Vector2Int(1, centerY);
        currentLevelData[playerStartPos.y, playerStartPos.x] = 2;

        for (int i = 0; i < boxCount; i++)
        {
            Vector2Int boxPos = new Vector2Int(2 + i, centerY);
            Vector2Int goalPos = new Vector2Int(width - 2 - boxCount + i, centerY);
            
            boxStartPositions.Add(boxPos);
            goalPositions.Add(goalPos);
            
            currentLevelData[boxPos.y, boxPos.x] = 3;
            currentLevelData[goalPos.y, goalPos.x] = 4;
        }
    }

    // Instancia los objetos del nivel
    private void InstantiateLevel()
    {
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Vector3 position = new Vector3(x * cellSize, 0, -y * cellSize);
                GameObject obj = null;
                
                switch (currentLevelData[y, x])
                {
                    case 1: obj = Instantiate(wallPrefab, position, Quaternion.identity); break;
                    case 2: obj = Instantiate(playerPrefab, position, Quaternion.identity); break;
                    case 3: obj = Instantiate(boxPrefab, position, Quaternion.identity); break;
                    case 4: obj = Instantiate(goalPrefab, position, Quaternion.identity); break;
                }
                
                if (obj != null)
                    spawnedObjects.Add(obj);
            }
        }
    }

    void CenterCameraOnLevel()
    {
        Vector3 levelCenter = new Vector3((width - 1) * cellSize / 2f, 0, -(height - 1) * cellSize / 2f);
        Camera.main.transform.position = levelCenter + new Vector3(0, 10, 0);
        Camera.main.transform.LookAt(levelCenter);
    }

    // Getter para acceder al estado del nivel (útil para el solver desde MenuController)
    public int[,] GetCurrentLevelData() => currentLevelData;
    public Vector2Int GetPlayerStartPosition() => playerStartPos;
    public List<Vector2Int> GetBoxStartPositions() => new List<Vector2Int>(boxStartPositions);
    public List<Vector2Int> GetGoalPositions() => new List<Vector2Int>(goalPositions);
}
