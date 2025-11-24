# ?? Guía de Configuración Rápida - Sokoban Avanzado

## ? Setup en 5 Minutos

### 1?? Configuración del Generador de Niveles

**GameObject: LevelGenerator** (o el que tenga `ProceduralLevelGenerator`)

? Asigna en el Inspector:
- `Wall Prefab` ? Tu prefab de pared
- `Player Prefab` ? Tu prefab de jugador  
- `Box Prefab` ? Tu prefab de caja
- `Goal Prefab` ? Tu prefab de meta

? Ajusta parámetros (opcionales):
- `Cell Size`: 1
- `Width`: 8 (tamaño horizontal)
- `Height`: 6 (tamaño vertical)
- `Box Count`: 3 (número de cajas/metas)
- `Max Generation Attempts`: 50

---

### 2?? Configuración del Menu Controller

**GameObject: MenuController** (o el que tenga `MenuController`)

? Asigna en el Inspector:
- `Level Generator` ? Arrastra el GameObject que tiene ProceduralLevelGenerator

? En tus botones UI:
- **Botón Reset/New Level:**
  - OnClick() ? MenuController.OnResetLevel()
  
- **Botón Solver/Auto-Solve:**
  - OnClick() ? MenuController.OnSolver()

---

### 3?? Configuración de UI (Opcional pero recomendado)

**Crea un GameObject vacío llamado "SokobanUI"**

1. Añade el componente `SokobanUI`

2. Crea TextMeshPro - Text UI (o Text UI normal) para mostrar:
   - Movimientos totales
   - Empujes totales
   - Cajas en meta
   - Estado del nivel

3. Asigna en el Inspector de SokobanUI:
   - `Moves Text` ? Tu texto de movimientos
   - `Pushes Text` ? Tu texto de empujes
   - `Boxes On Goal Text` ? Tu texto de cajas en meta
   - `Level Status Text` ? Tu texto de estado

**Ejemplo de layout UI:**
```
Canvas
??? MovesText (TMP): "Movimientos: 0"
??? PushesText (TMP): "Empujes: 0"
??? BoxesText (TMP): "Cajas en meta: 0/3"
??? StatusText (TMP): "Jugando..."
??? Buttons
    ??? ResetButton ? MenuController.OnResetLevel()
    ??? SolverButton ? MenuController.OnSolver()
```

---

### 4?? Verificación de Tags

?? **MUY IMPORTANTE** - Asegúrate de que tus prefabs tengan los tags correctos:

- **Player Prefab** ? Tag: `Player`
- **Box Prefab** ? Tag: `Box`
- **Goal Prefab** ? Tag: `Goal`
- **Wall Prefab** ? No necesita tag especial

**Cómo asignar tags:**
1. Selecciona el prefab
2. En el Inspector, arriba, haz click en "Tag"
3. Selecciona el tag apropiado (o créalo si no existe)

---

### 5?? Configuración de Layers (Para colisiones)

En `PlayerController` y `BoxController`:

? Asigna `Blocking Layer`:
- Debe incluir las capas que bloquean movimiento (Walls, Boxes)

**Configuración recomendada:**
1. Crea una Layer llamada "Blocking"
2. Asigna Walls y Boxes a esta layer
3. En PlayerController y BoxController, selecciona "Blocking" en `blockingLayer`

---

## ?? Testing Rápido

### Test 1: Generación de Nivel
1. Presiona Play
2. Debería generar un nivel automáticamente
3. Verifica en Console: "¡Nivel solucionable generado en intento #X!"

### Test 2: Movimiento Manual
1. Usa WASD para mover el jugador
2. Empuja las cajas hacia las metas
3. Las cajas deben cambiar de color (naranja ? verde)
4. Al completar, Console debe mostrar: "¡GANASTE!"

### Test 3: Solver Automático
1. Genera un nivel nuevo
2. Presiona el botón Solver
3. Observa cómo el jugador resuelve automáticamente el nivel
4. Verifica en Console: "¡Solución encontrada! Pushes: X, Movimientos: Y"

---

## ?? Solución de Problemas Comunes

### ? "No se encontró el jugador"
**Solución:** Asegúrate de que el prefab del jugador tenga el tag "Player"

### ? Las cajas no cambian de color
**Solución:** Verifica que `GameManager` tenga los colores correctos (0-1 range)

### ? El solver no mueve al jugador
**Solución:** 
- Verifica tags "Player", "Box", "Goal"
- Verifica que PlayerController esté en el jugador
- Verifica que MenuController tenga referencia al LevelGenerator

### ? "No hay suficientes posiciones libres"
**Solución:** Aumenta `width` y `height` en ProceduralLevelGenerator

### ? El generador tarda mucho
**Solución:** 
- Reduce `boxCount` (prueba con 2-3)
- Reduce `maxGenerationAttempts` (pero puede generar niveles simples)
- Aumenta dimensiones del mapa

### ? NullReferenceException en UI
**Solución:** Los campos de texto en SokobanUI son opcionales, puedes dejarlos sin asignar

---

## ?? Configuración Avanzada (Opcional)

### SolverVisualizer - Visualiza el camino sin ejecutarlo

1. Añade componente `SolverVisualizer` al GameObject de MenuController
2. Asigna `levelGenerator`
3. Ajusta:
   - `Move Delay`: 0.3 (velocidad de animación)
   - `Show Debug Path`: true (dibuja línea amarilla del camino)

4. Crea un botón "Show Solution":
   - OnClick() ? SolverVisualizer.VisualizeSolution()

**Esto mostrará el camino óptimo durante 5 segundos sin mover al jugador**

---

## ?? Configuraciones Recomendadas por Dificultad

### ?? Fácil (Principiantes)
```
width: 6
height: 5
boxCount: 2
```

### ?? Medio (Normal)
```
width: 8
height: 6
boxCount: 3
```

### ?? Difícil (Avanzado)
```
width: 10
height: 8
boxCount: 4-5
```

### ? Experto (Muy Difícil)
```
width: 12
height: 10
boxCount: 6
maxGenerationAttempts: 100
```

---

## ? Checklist Final

Antes de publicar tu juego, verifica:

- [ ] Todos los prefabs tienen componentes correctos
- [ ] Tags asignados correctamente (Player, Box, Goal)
- [ ] Layers configurados para colisiones
- [ ] Botones conectados a MenuController
- [ ] UI (opcional) muestra información correcta
- [ ] Generador crea niveles solucionables
- [ ] Solver resuelve los niveles correctamente
- [ ] Colors en GameManager en rango 0-1
- [ ] PlayerController y BoxController tienen LayerMask asignado

---

## ?? ¡Listo para Jugar!

Una vez configurado todo, deberías tener:

? Generación infinita de niveles únicos y solucionables
? Solver automático con algoritmo A*
? UI que muestra progreso y estadísticas
? Sistema de colores para feedback visual
? Detección automática de victoria

**¡Disfruta tu Sokoban profesional!** ??

---

## ?? Referencia Rápida de Métodos Públicos

**ProceduralLevelGenerator:**
- `GenerateProceduralLevel()` - Genera nuevo nivel
- `GetCurrentLevelData()` - Obtiene matriz del nivel
- `GetPlayerStartPosition()` - Posición inicial del jugador
- `GetBoxStartPositions()` - Posiciones iniciales de cajas
- `GetGoalPositions()` - Posiciones de metas

**MenuController:**
- `OnResetLevel()` - Genera nuevo nivel y resetea contadores
- `OnSolver()` - Activa el solver automático

**SokobanUI:**
- `ResetCounters()` - Resetea movimientos y empujes
- `IncrementMoves()` - Suma 1 movimiento
- `IncrementPushes()` - Suma 1 empuje
- `ShowSolverInfo(moves, pushes, iterations)` - Muestra info del solver

**SolverVisualizer:**
- `VisualizeSolution()` - Muestra camino sin ejecutar
- `ClearPath()` - Limpia la visualización

---

**Última actualización:** 2024
**Versión:** 1.0
**Compatibilidad:** Unity 2020.3+, .NET Framework 4.7.1+
