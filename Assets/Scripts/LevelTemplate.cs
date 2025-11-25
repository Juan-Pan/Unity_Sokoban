using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Define una plantilla de nivel de Sokoban usando un formato de texto simple
/// Símbolos:
/// # = Pared
/// @ = Jugador
/// $ = Caja
/// . = Meta (Goal)
/// * = Caja en meta
/// + = Jugador en meta
///   = Espacio vacío
/// </summary>
[System.Serializable]
public class LevelTemplate
{
    public string levelName;
    [TextArea(10, 20)]
    public string levelData;
    public int levelNumber;
    public string difficulty; // "Easy", "Medium", "Hard"
    public string author;

    public LevelTemplate(string name, string data, int number = 1, string diff = "Medium", string auth = "Community")
    {
        levelName = name;
        levelData = data;
        levelNumber = number;
        difficulty = diff;
        author = auth;
    }

    /// <summary>
    /// Parsea el texto del nivel y retorna los datos estructurados
    /// </summary>
    public LevelData Parse()
    {
        var lines = levelData.Split('\n');
        var validLines = new List<string>();
        
        // Filtra líneas vacías
        foreach (var line in lines)
        {
            string trimmed = line.TrimEnd('\r');
            if (!string.IsNullOrWhiteSpace(trimmed))
                validLines.Add(trimmed);
        }

        if (validLines.Count == 0)
        {
            Debug.LogError($"Nivel '{levelName}' está vacío");
            return null;
        }

        int height = validLines.Count;
        int width = 0;
        
        // Encuentra el ancho máximo
        foreach (var line in validLines)
        {
            if (line.Length > width)
                width = line.Length;
        }

        // Crea el grid
        int[,] grid = new int[height, width];
        Vector2Int playerPos = Vector2Int.zero;
        List<Vector2Int> boxes = new List<Vector2Int>();
        List<Vector2Int> goals = new List<Vector2Int>();
        bool playerFound = false;

        for (int y = 0; y < height; y++)
        {
            string line = validLines[y];
            for (int x = 0; x < width; x++)
            {
                char cell = x < line.Length ? line[x] : ' ';
                
                switch (cell)
                {
                    case '#': // Pared
                        grid[y, x] = 1;
                        break;
                        
                    case '@': // Jugador
                        grid[y, x] = 0; // Espacio vacío
                        playerPos = new Vector2Int(x, y);
                        playerFound = true;
                        break;
                        
                    case '$': // Caja
                        grid[y, x] = 0;
                        boxes.Add(new Vector2Int(x, y));
                        break;
                        
                    case '.': // Meta
                        grid[y, x] = 0;
                        goals.Add(new Vector2Int(x, y));
                        break;
                        
                    case '*': // Caja en meta
                        grid[y, x] = 0;
                        boxes.Add(new Vector2Int(x, y));
                        goals.Add(new Vector2Int(x, y));
                        break;
                        
                    case '+': // Jugador en meta
                        grid[y, x] = 0;
                        playerPos = new Vector2Int(x, y);
                        goals.Add(new Vector2Int(x, y));
                        playerFound = true;
                        break;
                        
                    default: // Espacio vacío
                        grid[y, x] = 0;
                        break;
                }
            }
        }

        if (!playerFound)
        {
            Debug.LogError($"Nivel '{levelName}' no tiene jugador (@)");
            return null;
        }

        if (boxes.Count != goals.Count)
        {
            Debug.LogError($"Nivel '{levelName}': {boxes.Count} cajas != {goals.Count} metas");
            return null;
        }

        if (boxes.Count == 0)
        {
            Debug.LogError($"Nivel '{levelName}' no tiene cajas ($)");
            return null;
        }

        return new LevelData
        {
            grid = grid,
            width = width,
            height = height,
            playerStart = playerPos,
            boxPositions = boxes,
            goalPositions = goals,
            levelName = levelName,
            levelNumber = levelNumber,
            difficulty = difficulty,
            author = author
        };
    }
}

/// <summary>
/// Datos estructurados de un nivel parseado
/// </summary>
public class LevelData
{
    public int[,] grid;
    public int width;
    public int height;
    public Vector2Int playerStart;
    public List<Vector2Int> boxPositions;
    public List<Vector2Int> goalPositions;
    public string levelName;
    public int levelNumber;
    public string difficulty;
    public string author;
}
