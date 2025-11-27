# ?? GUÍA PASO A PASO: Cargar Niveles desde Archivo de Texto

## ?? Objetivo
Cargar los 35 niveles del archivo `niveles.txt` (It Is All Greek de DrFogh) en tu juego de Sokoban.

---

## ?? PASOS DETALLADOS

### **PASO 1: Preparar el Archivo de Niveles**

#### Opción A: Usar el archivo como TextAsset (RECOMENDADO)

1. En Unity, ve a la carpeta `Assets/Scripts/`
2. Localiza el archivo `niveles.txt`
3. Selecciona el archivo en el Project window
4. En el Inspector, verifica que esté reconocido como **TextAsset**

#### Opción B: Usar ruta de archivo externo

1. Mueve `niveles.txt` a una ubicación conocida (ej: `C:/Sokoban/niveles.txt`)
2. Anota la ruta completa del archivo

---

### **PASO 2: Configurar el LevelManager**

1. **Selecciona** el GameObject que tiene el componente `LevelManager` en la jerarquía
   
2. En el **Inspector**, encontrarás estas opciones:

```
LevelManager (Script)
?? Prefabs
?  ?? Wall Prefab: [Tu prefab de pared]
?  ?? Player Prefab: [Tu prefab de jugador]
?  ?? Box Prefab: [Tu prefab de caja]
?  ?? Goal Prefab: [Tu prefab de meta]
?  ?? Floor Prefab: [Opcional]
?
?? Configuración
?  ?? Cell Size: 1
?
?? Niveles
   ?? Level File Asset: [ARRASTRA AQUÍ niveles.txt]
   ?? Level File Path: ""
   ?? Load From File: ? (desmarcado)
   ?? Custom Levels: []
```

3. **Configurar la carga de niveles:**

   **OPCIÓN A (RECOMENDADO):** Usar TextAsset
   ```
   • Level File Asset: Arrastra 'niveles.txt' desde Project window
   • Load From File: ? DESMARCADO
   ```

   **OPCIÓN B:** Usar archivo externo
   ```
   • Level File Path: "C:/Sokoban/niveles.txt" (o tu ruta)
   • Load From File: ? MARCADO
   ```

---

### **PASO 3: Entender Cómo se Cargan los Niveles**

El sistema carga niveles en este orden:

```
???????????????????????????????????????
? 1. ¿Hay archivo de niveles?        ?
?    ?? Sí ? Cargar desde archivo    ?
?    ?? No ? Ir al paso 2            ?
???????????????????????????????????????
? 2. ¿Hay niveles personalizados?    ?
?    ?? Sí ? Agregar al final        ?
?    ?? No ? Ir al paso 3            ?
???????????????????????????????????????
? 3. ¿Se cargó algún nivel?          ?
?    ?? Sí ? ¡Listo!                 ?
?    ?? No ? Usar niveles por defecto?
???????????????????????????????????????
```

---

### **PASO 4: Verificar la Carga**

1. **Ejecuta el juego** (Play ?)

2. **Abre la Console** (Window ? General ? Console)

3. **Busca estos mensajes:**

```
? Mensajes correctos:
?????????????????????????????????????
Parser: Se encontraron 35 niveles
? Cargados 35/35 niveles válidos desde archivo
??? Cargando nivel 1/35: Alfa ???
? Nivel cargado exitosamente: Alfa (Easy)
  • Tamaño: 18x14
  • Cajas: 10
  • Metas: 10
  • Autor: DrFogh
```

```
? Mensajes de error a evitar:
?????????????????????????????????????
? Archivo no encontrado: ...
? ERROR CRÍTICO en nivel 'Alfa': 8 cajas != 10 metas
? Índice de nivel inválido: 5
```

---

### **PASO 5: Navegación entre Niveles**

Puedes navegar entre los 35 niveles usando:

#### **En MenuController:**

```csharp
// Conecta estos métodos a tus botones UI:
OnNextLevel()     ? Siguiente nivel
OnPreviousLevel() ? Nivel anterior
OnResetLevel()    ? Reiniciar nivel actual
OnSolver()        ? Auto-resolver nivel
```

#### **Desde código:**

```csharp
LevelManager levelManager = FindObjectOfType<LevelManager>();

// Cargar nivel específico (0-34)
levelManager.LoadLevel(4);  // Carga el nivel 5 (Delta)

// Navegación
levelManager.LoadNextLevel();
levelManager.LoadPreviousLevel();
levelManager.ReloadCurrentLevel();

// Info del nivel actual
string nombre = levelManager.GetCurrentLevelName();      // "Alfa"
string dificultad = levelManager.GetCurrentLevelDifficulty(); // "Easy"
int actual = levelManager.GetCurrentLevelIndex();        // 0
int total = levelManager.GetTotalLevelCount();           // 35
```

---

## ?? SOLUCIÓN DE PROBLEMAS COMUNES

### ? Problema 1: "Archivo no encontrado"

**Causa:** La ruta del archivo es incorrecta o el archivo no está asignado

**Solución:**
```
1. Verifica que niveles.txt esté en Assets/Scripts/
2. En LevelManager:
   • Opción A: Arrastra niveles.txt a "Level File Asset"
   • Opción B: Pon ruta completa en "Level File Path" y marca "Load From File"
```

---

### ? Problema 2: "X cajas != Y metas"

**Causa:** El nivel en el archivo tiene error de formato o falta información

**Solución:**
```
El parser valida automáticamente cada nivel:
• Si un nivel tiene error, se omite
• Los niveles válidos se cargan normalmente
• Revisa la Console para ver qué niveles fallaron
```

---

### ? Problema 3: Nivel se ve mal o cortado

**Causa:** El archivo tiene espacios mal formateados

**Solución:**
```
El parser normaliza automáticamente:
• Reemplaza '-' por espacios
• Ajusta el ancho de cada línea
• Detecta automáticamente el tamaño del nivel
```

---

### ? Problema 4: "Índice de nivel inválido: 5"

**Causa:** Intentas cargar un nivel que no existe

**Solución:**
```
1. Verifica cuántos niveles se cargaron:
   int total = levelManager.GetTotalLevelCount();
   
2. Los índices van de 0 a (total - 1)
   • Nivel 1 = índice 0
   • Nivel 5 = índice 4
   • Nivel 35 = índice 34
```

---

## ?? FORMATO DEL ARCHIVO EXPLICADO

### Estructura de un Nivel en el Archivo:

```
[LÍNEAS DEL NIVEL - Visual del mapa]
--####--####
-##--##-#--#
...

Title: Alfa                    ? Nombre del nivel
Author: DrFogh                 ? Autor
Comment: All boxes need...     ? Comentario (opcional)
Published: Sokoban.dk          ? Info publicación (opcional)
Date: 2017-10-05              ? Fecha (opcional)

[LÍNEA EN BLANCO = Separador entre niveles]
```

### Símbolos Reconocidos:

| Símbolo | Significado |
|---------|-------------|
| `#` | Pared |
| `@` | Jugador |
| `$` | Caja |
| `.` | Meta (Goal) |
| `*` | Caja en meta |
| `+` | Jugador en meta |
| ` ` (espacio) | Suelo vacío |
| `-` | Suelo vacío (se convierte a espacio) |

---

## ?? LISTA DE LOS 35 NIVELES

| # | Nombre | Dificultad | Cajas | Tamaño |
|---|--------|------------|-------|--------|
| 1 | Alfa | Easy | 10 | 18x14 |
| 2 | Beta | Easy | 9 | 17x17 |
| 3 | Gamma | Easy | 8 | 15x15 |
| 4 | Big Gamma | Easy | 5 | 15x15 |
| 5 | Delta | Medium | 10 | 16x16 |
| 6 | Big Delta | Medium | 11 | 18x18 |
| 7 | Epsilon | Medium | 8 | 16x16 |
| 8 | Zeta | Medium | 7 | 16x16 |
| 9 | Eta | Medium | 10 | 13x13 |
| 10 | Theta | Hard | 10 | 18x18 |
| ... | ... | ... | ... | ... |
| 35 | Big Omega | Hard | 12 | 14x14 |

---

## ?? PRÓXIMOS PASOS

1. ? Verifica que los 35 niveles se carguen correctamente
2. ? Prueba navegar entre niveles
3. ? Juega algunos niveles para verificar que funcionen
4. ? Configura botones UI para navegación
5. ? (Opcional) Añade tus propios niveles personalizados

---

## ?? CONSEJOS

### Para depurar problemas:

```csharp
// En la Console de Unity, busca:
"Parser: Se encontraron X niveles"  ? Cuántos niveles detectó
"? Cargados X/Y niveles válidos"    ? Cuántos pasaron validación
"Nivel 'X' no pasó la validación"   ? Niveles con errores
```

### Para añadir niveles personalizados:

```
1. En LevelManager ? Niveles ? Custom Levels
2. Click en "+" para añadir elemento
3. Rellena:
   • Level Name: "Mi Nivel"
   • Level Data: [Pega tu diseño aquí]
   • Level Number: 36
   • Difficulty: "Medium"
   • Author: "Tu Nombre"
```

---

**¿Problemas?** Revisa la Console de Unity y busca mensajes con ? o ? para diagnosticar.
