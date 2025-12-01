using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Template simple de nivel de Sokoban
/// Símbolos: # Pared, @ Jugador, $ Caja, . Meta, * Caja en meta, + Jugador en meta
/// </summary>
[System.Serializable]
public class LevelTemplate
{
    public string name;
    [TextArea(10, 20)]
    public string data;

    public LevelTemplate(string levelName, string levelData)
    {
        name = levelName;
        data = levelData;
    }

    public LevelData Parse()
    {
        var lines = data.Split('\n');
        var validLines = new List<string>();
        
        foreach (var line in lines)
        {
            string trimmed = line.TrimEnd('\r', '\n').Replace('-', ' ');
            
            if (!string.IsNullOrWhiteSpace(trimmed) && ContainsSokobanChars(trimmed))
                validLines.Add(trimmed);
        }

        if (validLines.Count == 0)
        {
            Debug.LogError($"Nivel '{name}' vacío");
            return null;
        }

        int height = validLines.Count;
        int width = 0;
        foreach (var line in validLines)
            if (line.Length > width) width = line.Length;

        int[,] grid = new int[height, width];
        Vector2Int playerPos = Vector2Int.zero;
        List<Vector2Int> boxes = new List<Vector2Int>();
        List<Vector2Int> goals = new List<Vector2Int>();
        bool hasPlayer = false;

        for (int y = 0; y < height; y++)
        {
            string line = validLines[y];
            for (int x = 0; x < width; x++)
            {
                char c = x < line.Length ? line[x] : ' ';
                
                switch (c)
                {
                    case '#': grid[y, x] = 1; break;
                    case '@': playerPos = new Vector2Int(x, y); hasPlayer = true; break;
                    case '$': boxes.Add(new Vector2Int(x, y)); break;
                    case '.': goals.Add(new Vector2Int(x, y)); break;
                    case '*': 
                        boxes.Add(new Vector2Int(x, y)); 
                        goals.Add(new Vector2Int(x, y)); 
                        break;
                    case '+': 
                        playerPos = new Vector2Int(x, y); 
                        goals.Add(new Vector2Int(x, y)); 
                        hasPlayer = true; 
                        break;
                }
            }
        }

        if (!hasPlayer || boxes.Count == 0 || boxes.Count != goals.Count)
        {
            Debug.LogError($"Nivel '{name}' inválido");
            return null;
        }

        return new LevelData
        {
            name = name,
            grid = grid,
            width = width,
            height = height,
            player = playerPos,
            boxes = boxes,
            goals = goals
        };
    }

    private bool ContainsSokobanChars(string line)
    {
        foreach (char c in line)
            if (c == '#' || c == '@' || c == '$' || c == '.' || c == '*' || c == '+')
                return true;
        return false;
    }
}

/// <summary>
/// Datos simples de un nivel parseado
/// </summary>
public class LevelData
{
    public string name;
    public int[,] grid;
    public int width;
    public int height;
    public Vector2Int player;
    public List<Vector2Int> boxes;
    public List<Vector2Int> goals;
}
