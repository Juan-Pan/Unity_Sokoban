using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Gestiona la colección de niveles pre-diseñados y su instanciación
/// Incluye niveles clásicos de la comunidad de Sokoban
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
    
    [Header("Niveles")]
    public List<LevelTemplate> customLevels = new List<LevelTemplate>();
    
    private List<LevelTemplate> allLevels = new List<LevelTemplate>();
    private int currentLevelIndex = 0;
    private LevelData currentLevel;
    private List<GameObject> spawnedObjects = new List<GameObject>();

    private void Awake()
    {
        InitializeDefaultLevels();
        LoadCustomLevels();
    }

    private void Start()
    {
        LoadLevel(0);
    }

    /// <summary>
    /// Inicializa niveles clásicos de la comunidad Sokoban
    /// Fuente: Colección clásica de niveles Sokoban
    /// </summary>
    private void InitializeDefaultLevels()
    {
        allLevels.Clear();

        // Nivel 1 - Tutorial fácil
        allLevels.Add(new LevelTemplate(
            "First Steps",
            @"#####
            #   #
            # $  #
            # . #
            #  @#
            #####",
            1, "Easy", "Original"));

        // Nivel 2 - Introducción a empujar
        allLevels.Add(new LevelTemplate(
            "Push Practice",
            @"######
#    #
# $$ #
# .. #
#  @ #
######",
            2, "Easy", "Original"));

        // Nivel 3 - Primer desafío
        allLevels.Add(new LevelTemplate(
            "Corner Challenge",
            @"  ####
###  #
#  $ #
# #$.#
#  .@#
######",
            3, "Easy", "Original"));

        // Nivel 4 - Nivel clásico
        allLevels.Add(new LevelTemplate(
            "Classic 1",
            @"########
#      #
# $ $  #
# .  . #
#  ##  #
#  @   #
########",
            4, "Medium", "Community"));

        // Nivel 5 - Corredor
        allLevels.Add(new LevelTemplate(
            "Hallway",
            @"  ######
  #    #
  # $$ #
### .. ###
#   ##   #
#   @    #
##########",
            5, "Medium", "Community"));

        // Nivel 6 - Cruz
        allLevels.Add(new LevelTemplate(
            "Cross Pattern",
            @"   ###
   # #
 ### ###
 # $ $ #
## . . ##
# $ @ $ #
## . . ##
 # $ $ #
 ### ###
   # #
   ###",
            6, "Medium", "Community"));

        // Nivel 7 - Laberinto simple
        allLevels.Add(new LevelTemplate(
            "Mini Maze",
            @"#########
#       #
# # # # #
# $ . $ #
# . # . #
# $ . $ #
#   @   #
#########",
            7, "Medium", "Community"));

        // Nivel 8 - Nivel difícil clásico
        allLevels.Add(new LevelTemplate(
            "Box Dance",
            @"  ######
###    #
#  $ $ #
# # .  #
#  #.###
## $  #
 # .@ #
 ######",
            8, "Hard", "Community"));

        // Nivel 9 - Nivel avanzado
        allLevels.Add(new LevelTemplate(
            "Storage Room",
            @"##########
#        #
# $$$$$  #
#  ...   #
##  ##  ##
 # $  $ #
 # .@. #
 #######",
            9, "Hard", "Community"));

        // Nivel 10 - Nivel experto
        allLevels.Add(new LevelTemplate(
            "Expert Challenge",
            @"    #####
    #   #
    #$  #
  ###  $##
  #  $ $ #
### # ## #
#   # ## #
# $  $   #
##### ####
    # .#
    # .#
    # .#
    # .#
    #@ #
    ####",
            10, "Hard", "Expert"));

        Debug.Log($"Cargados {allLevels.Count} niveles predefinidos");
    }

    /// <summary>
    /// Carga niveles personalizados desde el Inspector
    /// </summary>
    private void LoadCustomLevels()
    {
        if (customLevels != null && customLevels.Count > 0)
        {
            allLevels.AddRange(customLevels);
            Debug.Log($"Agregados {customLevels.Count} niveles personalizados");
        }
    }

    /// <summary>
    /// Carga un nivel por índice
    /// </summary>
    public void LoadLevel(int levelIndex)
    {
        if (levelIndex < 0 || levelIndex >= allLevels.Count)
        {
            Debug.LogError($"Índice de nivel inválido: {levelIndex}");
            return;
        }

        currentLevelIndex = levelIndex;
        var template = allLevels[levelIndex];
        currentLevel = template.Parse();

        if (currentLevel == null)
        {
            Debug.LogError($"Error al parsear nivel {levelIndex}");
            return;
        }

        InstantiateLevel();
        CenterCameraOnLevel();
        
        Debug.Log($"Nivel cargado: {currentLevel.levelName} ({currentLevel.difficulty}) - {currentLevel.boxPositions.Count} cajas");
    }

    /// <summary>
    /// Carga el siguiente nivel
    /// </summary>
    public void LoadNextLevel()
    {
        int nextIndex = (currentLevelIndex + 1) % allLevels.Count;
        LoadLevel(nextIndex);
    }

    /// <summary>
    /// Carga el nivel anterior
    /// </summary>
    public void LoadPreviousLevel()
    {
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
        if (currentLevel == null)
            return;

        Vector3 levelCenter = new Vector3(
            (currentLevel.width - 1) * cellSize / 2f, 
            0, 
            -(currentLevel.height - 1) * cellSize / 2f);
        
        Camera.main.transform.position = levelCenter + new Vector3(0, 10, 0);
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
