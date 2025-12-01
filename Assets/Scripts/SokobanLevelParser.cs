using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

/// <summary>
/// Parser simple para archivos de niveles Sokoban
/// Soporta formato estándar y V2010
/// </summary>
public static class SokobanLevelParser
{
    public static List<LevelTemplate> ParseFile(TextAsset file)
    {
        if (file == null)
        {
            Debug.LogError("Archivo nulo");
            return new List<LevelTemplate>();
        }

        string content = file.text;
        bool isV2010 = content.Contains("Level:") && content.Contains("|");
        
        Debug.Log($"Formato detectado: {(isV2010 ? "V2010" : "Estándar")}");
        
        return isV2010 ? ParseV2010(content) : ParseStandard(content);
    }

    private static List<LevelTemplate> ParseV2010(string content)
    {
        var levels = new List<LevelTemplate>();
        var blocks = Regex.Split(content, @"(?=Level:)");
        int num = 1;

        foreach (var block in blocks)
        {
            if (string.IsNullOrWhiteSpace(block)) continue;

            var lines = block.Split('\n');
            string name = "";
            System.Text.StringBuilder levelData = new System.Text.StringBuilder();
            bool reading = false;

            foreach (var rawLine in lines)
            {
                string line = rawLine.TrimEnd('\r');

                if (line.StartsWith("Level:"))
                {
                    var match = Regex.Match(line, @"Level:\s*(.+?)\s*\|");
                    if (match.Success) name = match.Groups[1].Value.Trim();
                    reading = true;
                    continue;
                }

                if (reading && ContainsSokoban(line))
                    levelData.AppendLine(line);
            }

            if (levelData.Length > 0)
            {
                if (string.IsNullOrEmpty(name)) name = $"Nivel {num}";
                levels.Add(new LevelTemplate(name, levelData.ToString()));
                num++;
            }
        }

        return levels;
    }

    private static List<LevelTemplate> ParseStandard(string content)
    {
        var levels = new List<LevelTemplate>();
        var lines = content.Split('\n');
        
        System.Text.StringBuilder levelData = new System.Text.StringBuilder();
        string name = "";
        int num = 1;
        bool headerPassed = false;
        bool reading = false;

        foreach (string rawLine in lines)
        {
            string line = rawLine.TrimEnd('\r');
            
            if (!headerPassed)
            {
                if (ContainsSokoban(line) && line.Contains("#"))
                {
                    headerPassed = true;
                    reading = true;
                    levelData.Clear();
                    levelData.AppendLine(line);
                }
                continue;
            }
            
            if (reading && ContainsSokoban(line))
            {
                levelData.AppendLine(line);
            }
            else if (line.StartsWith("Title:"))
            {
                reading = false;
                name = line.Substring(6).Trim();
            }
            else if (levelData.Length > 0 && !string.IsNullOrEmpty(name) && string.IsNullOrWhiteSpace(line))
            {
                levels.Add(new LevelTemplate(name, levelData.ToString()));
                levelData.Clear();
                name = "";
                num++;
            }
        }
        
        // Último nivel
        if (levelData.Length > 0 && !string.IsNullOrEmpty(name))
        {
            levels.Add(new LevelTemplate(name, levelData.ToString()));
        }

        return levels;
    }

    private static bool ContainsSokoban(string line)
    {
        if (string.IsNullOrWhiteSpace(line)) return false;
        foreach (char c in line)
            if (c == '#' || c == '@' || c == '$' || c == '.' || c == '*' || c == '+' || c == '-')
                return true;
        return false;
    }
}
