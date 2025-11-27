# ?? SOLUCIÓN DE ERRORES - Niveles 1 y 5

## ? PROBLEMAS DETECTADOS

### Error en Nivel 1 (Alfa)
**Síntoma:** El nivel no se carga correctamente o tiene mismatch de cajas/metas

**Causa Probable:**
- El parser puede estar contando mal los caracteres especiales
- Hay espacios o guiones que confunden al parser

### Error en Nivel 5 (Delta)
**Síntoma:** Al pasar al nivel 5, algo sale mal

**Causa Probable:**
- Índice fuera de rango (intentas cargar nivel índice 5, pero debería ser índice 4)
- El nivel tiene formato incorrecto en el archivo

---

## ? SOLUCIONES PASO A PASO

### **Solución 1: Verificar Índices de Niveles**

**IMPORTANTE:** En programación, los índices empiezan en 0.

```
Nivel 1 = índice 0
Nivel 2 = índice 1
Nivel 3 = índice 2
Nivel 4 = índice 3
Nivel 5 = índice 4  ? ¡IMPORTANTE!
```

**Si llamas a:**
```csharp
levelManager.LoadLevel(5);  // ? ESTO CARGA EL NIVEL 6, NO EL 5
levelManager.LoadLevel(4);  // ? ESTO SÍ CARGA EL NIVEL 5
```

**Para ir al nivel 5 correctamente:**
```csharp
// Opción 1: Usar el índice correcto
levelManager.LoadLevel(4);

// Opción 2: Usar navegación
levelManager.LoadNextLevel();  // Desde nivel 4
```

---

### **Solución 2: Verificar el Archivo niveles.txt**

El archivo `niveles.txt` usa el carácter `-` como espacio. El parser debe convertirlo:

**En el LevelTemplate.cs, línea ~85-95:**

Asegúrate de que esté convirtiendo guiones a espacios:

```csharp
// En el método Parse() de LevelTemplate
foreach (var line in validLines)
{
    string trimmed = line.TrimEnd('\r');
    // Reemplaza guiones por espacios
    trimmed = trimmed.Replace('-', ' ');
    if (!string.IsNullOrWhiteSpace(trimmed))
        validLines.Add(trimmed);
}
```

---

### **Solución 3: Actualizar LevelTemplate.cs**

El archivo niveles.txt tiene un formato especial. Voy a proporcionarte una versión corregida del parser:

**Reemplaza el método `Parse()` en LevelTemplate.cs con este:**

```csharp
public LevelData Parse()
{
    var lines = levelData.Split('\n');
    var validLines = new List<string>();
    
    // Filtra y normaliza líneas
    foreach (var line in lines)
    {
        string trimmed = line.TrimEnd('\r', '\n');
        
        // Reemplaza guiones por espacios (formato niveles.txt)
        trimmed = trimmed.Replace('-', ' ');
        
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
                    grid[y, x] = 0;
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
```

---

### **Solución 4: Depuración Detallada**

Añade este método temporal a tu LevelManager para depurar:

```csharp
[ContextMenu("Debug Nivel Actual")]
public void DebugCurrentLevel()
{
    if (currentLevel == null)
    {
        Debug.LogError("No hay nivel cargado");
        return;
    }

    Debug.Log("????????????? DEBUG NIVEL ?????????????");
    Debug.Log($"Nombre: {currentLevel.levelName}");
    Debug.Log($"Número: {currentLevel.levelNumber}");
    Debug.Log($"Tamaño: {currentLevel.width}x{currentLevel.height}");
    
    Debug.Log($"\nJugador en: ({currentLevel.playerStart.x}, {currentLevel.playerStart.y})");
    
    Debug.Log($"\nCajas ({currentLevel.boxPositions.Count}):");
    for (int i = 0; i < currentLevel.boxPositions.Count; i++)
    {
        var box = currentLevel.boxPositions[i];
        Debug.Log($"  Caja {i + 1}: ({box.x}, {box.y})");
    }
    
    Debug.Log($"\nMetas ({currentLevel.goalPositions.Count}):");
    for (int i = 0; i < currentLevel.goalPositions.Count; i++)
    {
        var goal = currentLevel.goalPositions[i];
        Debug.Log($"  Meta {i + 1}: ({goal.x}, {goal.y})");
    }
    
    Debug.Log("\nGrid:");
    for (int y = 0; y < currentLevel.height; y++)
    {
        string row = "";
        for (int x = 0; x < currentLevel.width; x++)
        {
            bool isPlayer = (currentLevel.playerStart.x == x && currentLevel.playerStart.y == y);
            bool isBox = currentLevel.boxPositions.Exists(b => b.x == x && b.y == y);
            bool isGoal = currentLevel.goalPositions.Exists(g => g.x == x && g.y == y);
            
            if (isPlayer && isGoal) row += "+";
            else if (isBox && isGoal) row += "*";
            else if (isPlayer) row += "@";
            else if (isBox) row += "$";
            else if (isGoal) row += ".";
            else if (currentLevel.grid[y, x] == 1) row += "#";
            else row += " ";
        }
        Debug.Log($"  {row}");
    }
    
    Debug.Log("???????????????????????????????????????");
}
```

**Cómo usarlo:**
1. En Unity, selecciona el GameObject con LevelManager
2. Click derecho en el componente LevelManager
3. Selecciona "Debug Nivel Actual"
4. Revisa la Console

---

### **Solución 5: Verificar Errores Comunes**

#### Error: "Índice de nivel inválido: 5"

```csharp
// ? INCORRECTO (el nivel 5 es el índice 4)
LoadLevel(5);

// ? CORRECTO
LoadLevel(4);  // Carga el nivel 5
```

#### Error: "X cajas != Y metas"

Esto significa que el nivel tiene diferente número de cajas y metas. 

**Causas posibles:**
1. El parser no está leyendo bien el símbolo `*` (caja en meta)
2. Hay espacios extra en el archivo
3. El nivel realmente tiene error en el diseño

**Solución:**
Revisa el nivel en el archivo `niveles.txt` manualmente:
- Cuenta cuántos `$` hay (cajas)
- Cuenta cuántos `.` hay (metas)
- Cuenta cuántos `*` hay (caja en meta - cuenta como ambos)

Total cajas = `$` + `*`
Total metas = `.` + `*`

Deben ser iguales.

---

## ?? PASOS DE PRUEBA

### 1. Probar Carga Individual

```csharp
// En la Console de Unity, prueba cargar niveles específicos:
LevelManager lm = FindObjectOfType<LevelManager>();

// Nivel 1 (Alfa)
lm.LoadLevel(0);

// Nivel 5 (Delta)
lm.LoadLevel(4);

// Verifica en Console los mensajes ? o ?
```

### 2. Verificar el Parser

Crea un script temporal para probar el parser:

```csharp
using UnityEngine;

public class TestParser : MonoBehaviour
{
    public TextAsset levelFile;

    [ContextMenu("Test Parser")]
    void TestParse()
    {
        var levels = SokobanLevelParser.ParseLevelResource(levelFile);
        
        Debug.Log($"Niveles encontrados: {levels.Count}");
        
        foreach (var level in levels)
        {
            bool valid = SokobanLevelParser.ValidateLevel(level);
            string status = valid ? "?" : "?";
            Debug.Log($"{status} {level.levelNumber}. {level.levelName}");
        }
    }
}
```

---

## ?? CHECKLIST DE VERIFICACIÓN

- [ ] El archivo `niveles.txt` está en Assets/Scripts/
- [ ] LevelManager tiene `levelFileAsset` asignado
- [ ] Los guiones `-` se convierten a espacios en el parser
- [ ] Los índices de niveles empiezan en 0
- [ ] El método Parse() normaliza las líneas correctamente
- [ ] La Console muestra "? Cargados X/35 niveles válidos"
- [ ] No hay mensajes de error "X cajas != Y metas"

---

## ?? SI NADA FUNCIONA

1. **Cierra Unity completamente**
2. **Borra** las carpetas `Library/` y `Temp/` del proyecto
3. **Abre Unity** y espera que recompile todo
4. **Verifica** la Console para errores de compilación
5. **Asigna** de nuevo el archivo `niveles.txt` al LevelManager
6. **Ejecuta** el juego y revisa la Console

---

**¿Sigues teniendo problemas?** 

Copia exactamente estos mensajes de la Console y compártelos:
- Líneas que empiecen con `Parser:`
- Líneas que empiecen con `?` o `?`
- Cualquier mensaje en rojo
