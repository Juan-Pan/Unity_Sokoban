using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Gestiona la colección de niveles pre-diseñados desde archivo
/// Carga ÚNICAMENTE los niveles del archivo niveles.txt
/// </summary>
public class LevelManager : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject wallPrefab;
    public GameObject playerPrefab;
    public GameObject boxPrefab;
    public GameObject goalPrefab;
    public GameObject floorPrefab; // Opcional: para visualizar el suelo
    
    [Header("Configuración")]
    public float cellSize = 1f;
    
    [Header("Archivo de Niveles")]
    [Tooltip("Arrastra aquí el archivo niveles.txt desde Assets/Scripts/")]
    public TextAsset levelFileAsset; // ? SOLO ESTE CAMPO ES NECESARIO
    
    private List<LevelTemplate> allLevels = new List<LevelTemplate>();
    private int currentLevelIndex = 0;
    private LevelData currentLevel;
    private List<GameObject> spawnedObjects = new List<GameObject>();

    private void Awake()
    {
        // Cargar niveles SOLO desde el archivo
        LoadLevelsFromFile();
    }

    private void Start()
    {
        // Cargar el primer nivel si hay niveles cargados
        if (allLevels.Count > 0)
        {
            LoadLevel(0);
        }
        else
        {
            Debug.LogError("? NO SE CARGARON NIVELES. Verifica que 'levelFileAsset' esté asignado en el Inspector.");
        }
    }

    /// <summary>
    /// Carga niveles ÚNICAMENTE desde el archivo niveles.txt
    /// </summary>
    private void LoadLevelsFromFile()
    {
        // Verifica que el archivo esté asignado
        if (levelFileAsset == null)
        {
            Debug.LogError("? ERROR: No hay archivo de niveles asignado.");
            Debug.LogError("   Solución: Arrastra 'niveles.txt' al campo 'Level File Asset' en el Inspector del LevelManager");
            return;
        }

        Debug.Log($"?? Leyendo niveles desde: {levelFileAsset.name}");
        
        // Parsear el archivo
        List<LevelTemplate> loadedLevels = SokobanLevelParser.ParseLevelResource(levelFileAsset);
        
        if (loadedLevels == null || loadedLevels.Count == 0)
        {
            Debug.LogError("? No se encontraron niveles en el archivo");
            return;
        }

        Debug.Log($"?? Encontrados {loadedLevels.Count} niveles en el archivo");

        // Validar y agregar solo niveles válidos
        int validCount = 0;
        int invalidCount = 0;

        foreach (var level in loadedLevels)
        {
            if (SokobanLevelParser.ValidateLevel(level))
            {
                allLevels.Add(level);
                validCount++;
            }
            else
            {
                Debug.LogWarning($"?? Nivel '{level.levelName}' omitido (no pasó validación)");
                invalidCount++;
            }
        }

        // Reporte final
       
        Debug.Log($"? NIVELES CARGADOS: {validCount}/{loadedLevels.Count}");
        if (invalidCount > 0)
        {
            Debug.LogWarning($"?? Niveles omitidos: {invalidCount}");
        }
    }

    /// <summary>
    /// Carga un nivel por índice (0-34 para 35 niveles)
    /// </summary>
    public void LoadLevel(int levelIndex)
    {
        if (allLevels.Count == 0)
        {
            Debug.LogError("? No hay niveles cargados");
            return;
        }

        if (levelIndex < 0 || levelIndex >= allLevels.Count)
        {
            Debug.LogError($"? Índice de nivel inválido: {levelIndex}");
            Debug.LogError($"   Índices válidos: 0 a {allLevels.Count - 1}");
            return;
        }

        currentLevelIndex = levelIndex;
        var template = allLevels[levelIndex];
        
        Debug.Log($"???????????????????????????????????????????????????");
        Debug.Log($"?? Cargando nivel {levelIndex + 1}/{allLevels.Count}: {template.levelName}");
        
        currentLevel = template.Parse();

        if (currentLevel == null)
        {
            Debug.LogError($"? Error al parsear nivel: {template.levelName}");
            return;
        }

        // Validar cajas vs metas
        if (currentLevel.boxPositions.Count != currentLevel.goalPositions.Count)
        {
            Debug.LogError($"? ERROR en '{currentLevel.levelName}': " +
                          $"{currentLevel.boxPositions.Count} cajas != {currentLevel.goalPositions.Count} metas");
            return;
        }

        // Instanciar el nivel
        InstantiateLevel();
        CenterCameraOnLevel();
        
        Debug.Log($"? Nivel cargado: {currentLevel.levelName}");
        Debug.Log($"   • Dificultad: {currentLevel.difficulty}");
        Debug.Log($"   • Tamaño: {currentLevel.width} x {currentLevel.height}");
        Debug.Log($"   • Cajas/Metas: {currentLevel.boxPositions.Count}");
        Debug.Log($"   • Autor: {currentLevel.author}");
        Debug.Log($"???????????????????????????????????????????????????");
    }

    /// <summary>
    /// Carga el siguiente nivel
    /// </summary>
    public void LoadNextLevel()
    {
        if (allLevels.Count == 0) return;
        
        int nextIndex = (currentLevelIndex + 1) % allLevels.Count;
        LoadLevel(nextIndex);
    }

    /// <summary>
    /// Carga el nivel anterior
    /// </summary>
    public void LoadPreviousLevel()
    {
        if (allLevels.Count == 0) return;
        
        int prevIndex = currentLevelIndex - 1;
        if (prevIndex < 0)
            prevIndex = allLevels.Count - 1;
        LoadLevel(prevIndex);
    }

    /// <summary>
    /// Reinicia el nivel actual
    /// </summary>
    public void ReloadCurrentLevel()
    {
        LoadLevel(currentLevelIndex);
    }

    /// <summary>
    /// Instancia el nivel en la escena
    /// </summary>
    private void InstantiateLevel()
    {
        // Limpia nivel anterior
        ClearLevel();

        if (currentLevel == null)
            return;

        for (int y = 0; y < currentLevel.height; y++)
        {
            for (int x = 0; x < currentLevel.width; x++)
            {
                Vector3 position = new Vector3(x * cellSize, 0, -y * cellSize);
                
                // Instancia suelo (opcional)
                if (floorPrefab != null && currentLevel.grid[y, x] != 1)
                {
                    var floor = Instantiate(floorPrefab, position, Quaternion.identity);
                    spawnedObjects.Add(floor);
                }

                // Instancia paredes
                if (currentLevel.grid[y, x] == 1)
                {
                    var wall = Instantiate(wallPrefab, position, Quaternion.identity);
                    spawnedObjects.Add(wall);
                }
            }
        }

        // Instancia metas
        foreach (var goalPos in currentLevel.goalPositions)
        {
            Vector3 position = new Vector3(goalPos.x * cellSize, 0, -goalPos.y * cellSize);
            var goal = Instantiate(goalPrefab, position, Quaternion.identity);
            spawnedObjects.Add(goal);
        }

        // Instancia cajas
        foreach (var boxPos in currentLevel.boxPositions)
        {
            Vector3 position = new Vector3(boxPos.x * cellSize, 0, -boxPos.y * cellSize);
            var box = Instantiate(boxPrefab, position, Quaternion.identity);
            spawnedObjects.Add(box);
        }

        // Instancia jugador
        Vector3 playerPosition = new Vector3(
            currentLevel.playerStart.x * cellSize, 
            0, 
            -currentLevel.playerStart.y * cellSize);
        var player = Instantiate(playerPrefab, playerPosition, Quaternion.identity);
        spawnedObjects.Add(player);
    }

    /// <summary>
    /// Limpia todos los objetos del nivel
    /// </summary>
    private void ClearLevel()
    {
        foreach (var obj in spawnedObjects)
        {
            if (obj != null)
                Destroy(obj);
        }
        spawnedObjects.Clear();
    }

    /// <summary>
    /// Centra la cámara en el nivel
    /// </summary>
    private void CenterCameraOnLevel()
    {
        if (currentLevel == null || Camera.main == null)
            return;

        Vector3 levelCenter = new Vector3(
            (currentLevel.width - 1) * cellSize / 2f, 
            0, 
            -(currentLevel.height - 1) * cellSize / 2f);
        
        // Ajusta la altura de la cámara según el tamaño del nivel
        float maxDimension = Mathf.Max(currentLevel.width, currentLevel.height);
        float cameraHeight = Mathf.Max(10f, maxDimension * 0.8f);
        
        Camera.main.transform.position = levelCenter + new Vector3(0, cameraHeight, 0);
        Camera.main.transform.LookAt(levelCenter);
    }

    // ========== GETTERS ==========
    
    public LevelData GetCurrentLevel() => currentLevel;
    public int[,] GetCurrentLevelData() => currentLevel?.grid;
    public List<Vector2Int> GetGoalPositions() => currentLevel?.goalPositions;
    public Vector2Int GetPlayerStartPosition() => currentLevel?.playerStart ?? Vector2Int.zero;
    public List<Vector2Int> GetBoxStartPositions() => currentLevel?.boxPositions;
    public int GetCurrentLevelIndex() => currentLevelIndex;
    public int GetTotalLevelCount() => allLevels.Count;
    public string GetCurrentLevelName() => currentLevel?.levelName ?? "Unknown";
    public string GetCurrentLevelDifficulty() => currentLevel?.difficulty ?? "Unknown";
}
