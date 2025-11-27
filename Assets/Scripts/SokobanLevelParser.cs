using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

/// <summary>
/// Parser para leer archivos de niveles en formato estándar de Sokoban (.txt)
/// Compatible con múltiples formatos: DrFogh, V2010, XSokoban, etc.
/// </summary>
public class SokobanLevelParser
{
    /// <summary>
    /// Lee un archivo de texto y extrae todos los niveles
    /// </summary>
    public static List<LevelTemplate> ParseLevelFile(string filePath)
    {
        List<LevelTemplate> levels = new List<LevelTemplate>();

        if (!File.Exists(filePath))
        {
            Debug.LogError($"Archivo no encontrado: {filePath}");
            return levels;
        }

        string fileContent = File.ReadAllText(filePath, Encoding.UTF8);
        return ParseLevelText(fileContent);
    }

    /// <summary>
    /// Lee un TextAsset (archivo en Resources) y extrae todos los niveles
    /// </summary>
    public static List<LevelTemplate> ParseLevelResource(TextAsset textAsset)
    {
        if (textAsset == null)
        {
            Debug.LogError("TextAsset es nulo");
            return new List<LevelTemplate>();
        }

        return ParseLevelText(textAsset.text);
    }

    /// <summary>
    /// Parsea el contenido del texto y extrae los niveles
    /// Soporta múltiples formatos
    /// </summary>
    private static List<LevelTemplate> ParseLevelText(string content)
    {
        List<LevelTemplate> levels = new List<LevelTemplate>();
        
        // Detecta el formato del archivo
        if (IsV2010Format(content))
        {
            Debug.Log("?? Detectado formato V2010 (Level: X | solución)");
            levels = ParseV2010Format(content);
        }
        else
        {
            Debug.Log("?? Detectado formato estándar (DrFogh/XSokoban)");
            levels = ParseStandardFormat(content);
        }
        
        Debug.Log($"??????????????????????????????????????");
        Debug.Log($"Parser: Se encontraron {levels.Count} niveles");
        Debug.Log($"??????????????????????????????????????");
        return levels;
    }

    /// <summary>
    /// Detecta si el archivo está en formato V2010
    /// </summary>
    private static bool IsV2010Format(string content)
    {
        // Busca patrón "Level: X | solución"
        return Regex.IsMatch(content, @"Level:\s*[^|]+\|");
    }

    /// <summary>
    /// Parsea formato V2010 (Level: Nombre | solución)
    /// </summary>
    private static List<LevelTemplate> ParseV2010Format(string content)
    {
        List<LevelTemplate> levels = new List<LevelTemplate>();
        
        // Divide en bloques por "Level:"
        var blocks = Regex.Split(content, @"(?=Level:)");
        int levelNumber = 1;

        foreach (var block in blocks)
        {
            if (string.IsNullOrWhiteSpace(block))
                continue;

            var lines = block.Split('\n');
            string levelName = "";
            string solution = "";
            StringBuilder levelData = new StringBuilder();
            bool readingLevel = false;

            foreach (var rawLine in lines)
            {
                string line = rawLine.TrimEnd('\r');

                // Línea 1: "Level: Nombre | solución"
                if (line.StartsWith("Level:"))
                {
                    var match = Regex.Match(line, @"Level:\s*(.+?)\s*\|\s*(.*)");
                    if (match.Success)
                    {
                        levelName = match.Groups[1].Value.Trim();
                        solution = match.Groups[2].Value.Trim();
                    }
                    readingLevel = true;
                    continue;
                }

                // Línea vacía después del encabezado
                if (readingLevel && string.IsNullOrWhiteSpace(line))
                    continue;

                // Líneas del nivel (contienen símbolos de Sokoban)
                if (readingLevel && ContainsSokobanChars(line))
                {
                    levelData.AppendLine(line);
                }
            }

            // Crea el nivel si tiene datos
            if (levelData.Length > 0)
            {
                if (string.IsNullOrEmpty(levelName))
                    levelName = $"Level {levelNumber}";

                // Determina dificultad
                string difficulty = levelNumber <= 10 ? "Easy" : 
                                  levelNumber <= 30 ? "Medium" : "Hard";

                var level = new LevelTemplate(
                    levelName,
                    levelData.ToString(),
                    levelNumber,
                    difficulty,
                    "V2010 Collection"
                );

                levels.Add(level);
                Debug.Log($"? Parseado nivel {levelNumber}: {levelName}");
                levelNumber++;
            }
        }

        return levels;
    }

    /// <summary>
    /// Parsea formato estándar (DrFogh, XSokoban, etc.)
    /// </summary>
    private static List<LevelTemplate> ParseStandardFormat(string content)
    {
        List<LevelTemplate> levels = new List<LevelTemplate>();
        
        string[] lines = content.Split('\n');
        
        StringBuilder currentLevelData = new StringBuilder();
        string currentTitle = "";
        string currentAuthor = "";
        string currentComment = "";
        string currentDifficulty = "Medium";
        int levelNumber = 1;
        bool readingLevel = false;
        bool headerPassed = false;
        
        foreach (string rawLine in lines)
        {
            string line = rawLine.TrimEnd('\r');
            
            // Salta el encabezado hasta encontrar el primer nivel
            if (!headerPassed)
            {
                if (ContainsSokobanChars(line) && line.Contains("#"))
                {
                    headerPassed = true;
                    readingLevel = true;
                    currentLevelData.Clear();
                    currentLevelData.AppendLine(line);
                }
                continue;
            }
            
            // Detecta inicio de nivel
            if (!readingLevel && ContainsSokobanChars(line) && line.Contains("#"))
            {
                readingLevel = true;
                currentLevelData.Clear();
                currentLevelData.AppendLine(line);
            }
            // Continúa leyendo el nivel
            else if (readingLevel && ContainsSokobanChars(line))
            {
                currentLevelData.AppendLine(line);
            }
            // Detecta metadata
            else if (line.StartsWith("Title:"))
            {
                readingLevel = false;
                currentTitle = line.Substring(6).Trim();
            }
            else if (line.StartsWith("Author:"))
            {
                currentAuthor = line.Substring(7).Trim();
            }
            else if (line.StartsWith("Comment:"))
            {
                currentComment = line.Substring(8).Trim();
            }
            // Crea el nivel
            else if (currentLevelData.Length > 0 && currentTitle.Length > 0 && 
                     (line.Length == 0 || line.StartsWith("Date:") || line.StartsWith("Published:")))
            {
                // Determina dificultad
                if (currentComment.ToLower().Contains("easy") || levelNumber <= 3)
                    currentDifficulty = "Easy";
                else if (currentComment.ToLower().Contains("hard") || levelNumber >= 25)
                    currentDifficulty = "Hard";
                else
                    currentDifficulty = "Medium";
                
                if (string.IsNullOrEmpty(currentAuthor))
                    currentAuthor = "Community";
                
                LevelTemplate level = new LevelTemplate(
                    currentTitle,
                    currentLevelData.ToString(),
                    levelNumber,
                    currentDifficulty,
                    currentAuthor
                );
                
                levels.Add(level);
                Debug.Log($"? Parseado nivel {levelNumber}: {currentTitle}");
                
                currentLevelData.Clear();
                currentTitle = "";
                currentAuthor = "";
                currentComment = "";
                levelNumber++;
            }
        }
        
        // Procesa el último nivel
        if (currentLevelData.Length > 0 && currentTitle.Length > 0)
        {
            if (string.IsNullOrEmpty(currentAuthor))
                currentAuthor = "Community";
            
            LevelTemplate level = new LevelTemplate(
                currentTitle,
                currentLevelData.ToString(),
                levelNumber,
                currentDifficulty,
                currentAuthor
            );
            
            levels.Add(level);
            Debug.Log($"? Parseado nivel {levelNumber}: {currentTitle}");
        }
        
        return levels;
    }

    /// <summary>
    /// Verifica si una línea contiene caracteres válidos de Sokoban
    /// </summary>
    private static bool ContainsSokobanChars(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
            return false;
        
        foreach (char c in line)
        {
            // Caracteres válidos de Sokoban
            if (c == '#' || c == '@' || c == '$' || c == '.' || 
                c == '*' || c == '+' || c == '-')
                return true;
        }
        
        return false;
    }

    /// <summary>
    /// Valida que un nivel sea correcto antes de cargarlo
    /// </summary>
    public static bool ValidateLevel(LevelTemplate template)
    {
        LevelData data = template.Parse();
        
        if (data == null)
        {
            Debug.LogWarning($"?? Nivel '{template.levelName}' no pudo parsearse");
            return false;
        }
        
        if (data.boxPositions.Count != data.goalPositions.Count)
        {
            Debug.LogWarning($"?? Nivel '{template.levelName}': {data.boxPositions.Count} cajas != {data.goalPositions.Count} metas");
            return false;
        }
        
        if (data.boxPositions.Count == 0)
        {
            Debug.LogWarning($"?? Nivel '{template.levelName}': No tiene cajas");
            return false;
        }
        
        Debug.Log($"? Nivel '{template.levelName}' validado: {data.boxPositions.Count} cajas");
        return true;
    }
}
