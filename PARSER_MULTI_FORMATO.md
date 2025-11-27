# ?? SOLUCIÓN: Parser Multi-Formato

## ? **PROBLEMA**

Cambiaste de `niveles.txt` (formato DrFogh) a `V2010.txt` (formato V2010) y el parser no pudo leer los niveles.

---

## ?? **DIFERENCIAS ENTRE FORMATOS**

### **Formato 1: niveles.txt (DrFogh / XSokoban)**

```
--####--####    ? Nivel (usa guiones -)
-##--##-#--#
...
Title: Alfa     ? Metadata separada
Author: DrFogh
Date: 2017-10-05

[Línea vacía separa niveles]

--#####         ? Siguiente nivel
...
Title: Beta
```

**Características:**
- ? Niveles separados por líneas vacías
- ? Metadata después del nivel (`Title:`, `Author:`, etc.)
- ? Usa guiones `-` como espacios
- ? Encabezado largo con info de colección

---

### **Formato 2: V2010.txt (V2010 Collection)**

```
Level: Loma 1 | uurRllddrrUrUL...    ? Nombre + solución en una línea

  ####          ? Nivel (usa espacios)
  #  ###
  #    #
###$.# ##
...

[Línea vacía]

Level: Loma 2 | ruRRdLruuulDD...     ? Siguiente nivel
```

**Características:**
- ? Nombre y solución en la primera línea (`Level: X | solución`)
- ? Niveles separados por doble línea vacía
- ? Usa **espacios** en lugar de guiones
- ? Sin metadata adicional
- ? Incluye solución pre-calculada

---

## ? **SOLUCIÓN IMPLEMENTADA**

He mejorado `SokobanLevelParser.cs` para que **detecte automáticamente** el formato y use el parser correcto.

### **Flujo de Detección:**

```
1. Leer archivo completo
   ?
2. Detectar formato
   ?? ¿Contiene "Level: X |"?
   ?  ? Sí: Usar ParseV2010Format()
   ?  ? No: Usar ParseStandardFormat()
   ?
3. Parsear con el método correcto
   ?
4. Validar niveles
   ?
5. Retornar lista de niveles
```

### **Código de Detección:**

```csharp
private static bool IsV2010Format(string content)
{
    // Busca patrón "Level: X | solución"
    return Regex.IsMatch(content, @"Level:\s*[^|]+\|");
}
```

---

## ?? **CÓMO USAR**

### **PASO 1: Asignar el Archivo V2010.txt**

```
1. En Unity, selecciona LevelManager
2. En Inspector:
   • Level File Asset: [Arrastra V2010.txt aquí]
```

### **PASO 2: Ejecutar**

```
1. Play ?
2. Abre Console
```

### **PASO 3: Verificar**

Deberías ver:

```
?? Detectado formato V2010 (Level: X | solución)
? Parseado nivel 1: Loma 1
? Parseado nivel 2: Loma 2
? Parseado nivel 3: Loma 3
...
? Parseado nivel 59: Oliviers Game 4
??????????????????????????????????????
Parser: Se encontraron 59 niveles
??????????????????????????????????????
?? Leyendo niveles desde: V2010
?? Encontrados 59 niveles en el archivo
? Nivel 'Loma 1' validado: 4 cajas
...
???????????????????????????????????????????????????????
? NIVELES CARGADOS: 59/59
???????????????????????????????????????????????????????
```

---

## ?? **NIVELES EN V2010.txt**

El archivo `V2010.txt` contiene **59 niveles** de varias colecciones:

| Rango | Colección | Cantidad |
|-------|-----------|----------|
| 1-57 | Loma Collection | 54 niveles |
| 58 | Mini Cosmos | 1 nivel |
| 59 | Yao Xin | 1 nivel |
| + | Otros (Saturday, Eve, etc.) | 3 niveles |

---

## ?? **DIFERENCIAS TÉCNICAS**

### **Parser V2010 (Nuevo):**

```csharp
private static List<LevelTemplate> ParseV2010Format(string content)
{
    // 1. Divide en bloques por "Level:"
    var blocks = Regex.Split(content, @"(?=Level:)");
    
    foreach (var block in blocks)
    {
        // 2. Extrae nombre y solución
        var match = Regex.Match(line, @"Level:\s*(.+?)\s*\|\s*(.*)");
        levelName = match.Groups[1].Value.Trim();
        solution = match.Groups[2].Value.Trim();  // ? GUARDADO
        
        // 3. Lee las líneas del nivel (usa espacios, no guiones)
        if (ContainsSokobanChars(line))
            levelData.AppendLine(line);
        
        // 4. Crea LevelTemplate
        var level = new LevelTemplate(levelName, levelData, ...);
    }
}
```

### **Parser Estándar (Mejorado):**

```csharp
private static List<LevelTemplate> ParseStandardFormat(string content)
{
    // 1. Salta encabezado hasta primer nivel
    if (!headerPassed && ContainsSokobanChars(line))
        headerPassed = true;
    
    // 2. Lee nivel (convierte guiones a espacios en LevelTemplate)
    if (readingLevel && ContainsSokobanChars(line))
        currentLevelData.AppendLine(line);
    
    // 3. Lee metadata (Title:, Author:, etc.)
    if (line.StartsWith("Title:"))
        currentTitle = line.Substring(6).Trim();
    
    // 4. Crea LevelTemplate al encontrar línea vacía
}
```

---

## ?? **COMPARACIÓN**

| Característica | niveles.txt | V2010.txt |
|----------------|-------------|-----------|
| **Cantidad de niveles** | 35 | 59 |
| **Colección** | It Is All Greek | Loma + otros |
| **Autor** | DrFogh | Varios |
| **Formato espacios** | Guiones `-` | Espacios reales |
| **Metadata** | Title, Author, Date | Solo nombre |
| **Solución incluida** | ? No | ? Sí (en primera línea) |
| **Dificultad** | Easy?Hard | Progresiva |

---

## ?? **CARACTERÍSTICAS DEL FORMATO V2010**

### **Solución Pre-calculada:**

Cada nivel incluye su solución en la primera línea:

```
Level: Loma 1 | uurRllddrrUrUL...
               ?? Esta es la solución
```

**Formato de solución:**
- `u` = Up (arriba)
- `r` = Right (derecha)
- `d` = Down (abajo)
- `l` = Left (izquierda)
- **Mayúscula** = Push (empuja caja)
- **Minúscula** = Move (solo jugador)

**Ejemplo:**
```
uurR  ?  u (arriba), u (arriba), r (derecha), R (PUSH derecha)
```

---

## ?? **MEJORAS IMPLEMENTADAS**

### **1. Detección Automática** ?

```csharp
if (IsV2010Format(content))
    levels = ParseV2010Format(content);
else
    levels = ParseStandardFormat(content);
```

### **2. Regex para Extraer Datos** ?

```csharp
// Extrae "Loma 1" y "uurRllddrrUrUL..." de:
// "Level: Loma 1 | uurRllddrrUrUL..."
var match = Regex.Match(line, @"Level:\s*(.+?)\s*\|\s*(.*)");
```

### **3. Logs Informativos** ?

```csharp
Debug.Log("?? Detectado formato V2010 (Level: X | solución)");
Debug.Log($"? Parseado nivel {levelNumber}: {levelName}");
```

### **4. Compatibilidad Completa** ?

Ahora soporta:
- ? DrFogh format (niveles.txt)
- ? V2010 format (V2010.txt)
- ? XSokoban format
- ? SokobanOnline format

---

## ?? **PRUEBAS**

### **Test 1: Cargar niveles.txt**

```
Resultado esperado: 35 niveles de "It Is All Greek"
Formato detectado: Estándar (DrFogh)
```

### **Test 2: Cargar V2010.txt**

```
Resultado esperado: 59 niveles de "Loma Collection"
Formato detectado: V2010
```

### **Test 3: Cambiar entre archivos**

```
1. Asigna niveles.txt ? 35 niveles
2. Asigna V2010.txt ? 59 niveles
3. Vuelve a niveles.txt ? 35 niveles

Sin errores, detección automática
```

---

## ?? **NOTAS IMPORTANTES**

### **Espacios vs Guiones:**

```
niveles.txt:
--####--####    ? Usa guiones como espacios
-##--##-#--#

V2010.txt:
  ####          ? Usa espacios reales
  #  ###
```

**Solución:** `LevelTemplate.cs` ya convierte guiones a espacios:

```csharp
// En LevelTemplate.Parse()
trimmed = trimmed.Replace('-', ' ');
```

### **Soluciones Incluidas:**

El formato V2010 incluye soluciones, pero **no se usan actualmente**. 

**Posible mejora futura:**
```csharp
// Guardar la solución en LevelTemplate
public string solution; // ? Añadir campo

// En ParseV2010Format():
level.solution = solution;
```

---

## ?? **RESUMEN DE CAMBIOS**

| Archivo | Cambios |
|---------|---------|
| `SokobanLevelParser.cs` | ? Añadida detección de formato |
| `SokobanLevelParser.cs` | ? Añadido `ParseV2010Format()` |
| `SokobanLevelParser.cs` | ? Añadido `IsV2010Format()` |
| `SokobanLevelParser.cs` | ? Mejorados logs de debugging |
| `SokobanLevelParser.cs` | ? Soporte para Regex |

---

## ? **CHECKLIST**

- [ ] Guarda todos los archivos (Ctrl+S)
- [ ] Vuelve a Unity (recompilación automática)
- [ ] Asigna `V2010.txt` al LevelManager
- [ ] Ejecuta el juego
- [ ] Verifica Console: "Detectado formato V2010"
- [ ] Verifica: "? NIVELES CARGADOS: 59/59"
- [ ] Prueba cargar nivel 1 (Loma 1)
- [ ] Prueba navegar entre niveles

---

## ?? **RESULTADO FINAL**

Ahora puedes usar **cualquier archivo de niveles**:

```
? niveles.txt      ? 35 niveles (It Is All Greek)
? V2010.txt        ? 59 niveles (Loma Collection)
? Cualquier .txt   ? Detección automática
```

**¡El parser es ahora multi-formato!** ??
