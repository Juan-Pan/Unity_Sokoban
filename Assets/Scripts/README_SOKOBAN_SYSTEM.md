# Sistema Avanzado de Generación y Solver para Sokoban

## ?? Descripción General

Este sistema incluye:

1. **Generador de Niveles Inteligente** - Genera niveles garantizados solucionables
2. **Solver A*** - Resuelve automáticamente cualquier nivel de Sokoban
3. **Visualizador de Soluciones** - Muestra el camino óptimo

---

## ?? Archivos Creados/Modificados

### Nuevos Archivos:
- `SokobanSolver.cs` - Solver usando algoritmo A* con detección de deadlocks
- `SolverVisualizer.cs` - Visualizador opcional del camino de solución

### Archivos Modificados:
- `LevelGenerator.cs` (ProceduralLevelGenerator) - Generador mejorado con reverse solving
- `MenuController.cs` - Integración del solver con botones del menú

---

## ?? Cómo Usar

### Configuración en Unity:

1. **En el GameObject que tiene ProceduralLevelGenerator:**
   - Asegúrate de que los prefabs estén asignados (wallPrefab, playerPrefab, boxPrefab, goalPrefab)
   - Ajusta parámetros:
     - `width`: Ancho del nivel (default: 8)
     - `height`: Alto del nivel (default: 6)
     - `boxCount`: Número de cajas/metas (default: 3)
     - `maxGenerationAttempts`: Intentos máximos para generar nivel (default: 50)

2. **En el GameObject que tiene MenuController:**
   - Arrastra el GameObject con ProceduralLevelGenerator al campo `levelGenerator`

3. **Botones del Menú:**
   - Conecta `OnResetLevel()` al botón de Reset - Genera un nuevo nivel
   - Conecta `OnSolver()` al botón de Solver - Resuelve automáticamente el nivel

### Uso Opcional del SolverVisualizer:

1. Añade el componente `SolverVisualizer` al mismo GameObject que MenuController
2. Asigna la referencia a `levelGenerator`
3. Llama a `VisualizeSolution()` para ver el camino sin ejecutarlo

---

## ?? Características Técnicas

### Generador de Niveles (ProceduralLevelGenerator):

**Método: Reverse Solving**
- Comienza con cajas en las metas (estado ganador)
- "Retrocede" las cajas en direcciones aleatorias
- Garantiza que el nivel es solucionable por construcción
- Verifica solubilidad usando el solver antes de finalizar

**Validaciones:**
- No coloca cajas/metas en esquinas sin salida
- Evita deadlocks de pared (caja contra pared sin meta)
- Asegura espacio suficiente para movimiento del jugador
- Añade paredes internas aleatorias para complejidad

### Solver (SokobanSolver):

**Algoritmo: A* con Heurística Mejorada**

**Características:**
- **Función de Costo (f = g + h):**
  - `g`: Número de pushes (empujes de cajas)
  - `h`: Suma de distancias Manhattan de cajas a metas

- **Detección de Deadlocks:**
  - Deadlock de esquina: Caja en esquina sin meta
  - Deadlock de pared: Caja contra pared sin metas en esa línea
  - Previene explorar estados sin solución

- **Optimizaciones:**
  - Hash de estados para evitar revisitar configuraciones
  - Lista ordenada por costo total (f)
  - Límite de iteraciones para prevenir búsquedas infinitas

**Complejidad:**
- Tiempo: O(b^d) donde b es el factor de ramificación, d la profundidad
- Espacio: O(estados visitados)
- Típicamente resuelve niveles pequeños (3-5 cajas) en < 1 segundo

---

## ?? Parámetros Ajustables

### En LevelGenerator:
```csharp
public int width = 8;              // Ancho del mapa (mín: 5, máx: 15)
public int height = 6;             // Alto del mapa (mín: 5, máx: 15)
public int boxCount = 3;           // Número de cajas (mín: 1, máx: 6)
public int maxGenerationAttempts = 50; // Intentos de generación
```

### En MenuController:
```csharp
private float moveDelay = 0.3f;    // Delay entre movimientos del solver
```

### En SolverVisualizer:
```csharp
public float moveDelay = 0.3f;     // Velocidad de animación
public bool showDebugPath = true;   // Mostrar línea de camino
```

---

## ?? Debugging

### Mensajes de Debug:

**Generador:**
- `"Intento de generación #X"` - Progreso de generación
- `"¡Nivel solucionable generado en intento #X!"` - Éxito
- `"Nivel no solucionable, reintentando..."` - Fallo, reintentando
- `"No se pudo generar nivel solucionable, usando nivel simple"` - Fallback

**Solver:**
- `"¡Solución encontrada! Pushes: X, Movimientos: Y, Iteraciones: Z"`
- `"No se encontró solución después de X iteraciones"` - Nivel muy complejo

### Problemas Comunes:

**El generador no encuentra solución:**
- Reduce `boxCount` (menos cajas = más fácil)
- Aumenta `width` y `height` (más espacio)
- Aumenta `maxGenerationAttempts`

**El solver tarda mucho:**
- El nivel puede ser muy complejo
- Reduce número de cajas
- El solver tiene límite de 10,000 iteraciones

**Las cajas no se mueven al activar solver:**
- Verifica que los objetos tengan los tags correctos: "Player", "Box", "Goal"
- Asegúrate de que PlayerController tenga los métodos accesibles

---

## ?? Mejoras Futuras Posibles

1. **Generador:**
   - Niveles temáticos (laberintos, habitaciones)
   - Diferentes niveles de dificultad
   - Generación basada en patrones predefinidos

2. **Solver:**
   - Algoritmo IDA* para menos uso de memoria
   - Mejores heurísticas (asignación húngara completa)
   - Macro-movimientos (mover entre posiciones sin empujar)

3. **Interfaz:**
   - Botón para mostrar hints (siguiente movimiento)
   - Contador de movimientos óptimos vs. actuales
   - Sistema de clasificación de niveles

---

## ?? Rendimiento Esperado

| Tamaño | Cajas | Tiempo Generación | Tiempo Solver |
|--------|-------|-------------------|---------------|
| 6x6    | 2     | < 0.1s           | < 0.1s       |
| 8x6    | 3     | < 0.5s           | < 0.5s       |
| 10x8   | 4     | < 1s             | < 2s         |
| 12x10  | 5     | < 2s             | < 5s         |

*Nota: Los tiempos pueden variar según la complejidad aleatoria del nivel*

---

## ? Testing

Para probar el sistema:

1. **Test de Generación:**
   - Presiona el botón Reset varias veces
   - Verifica que siempre genera niveles jugables
   - Verifica en la consola que confirma solubilidad

2. **Test de Solver:**
   - Genera un nivel
   - Presiona el botón Solver
   - Observa que resuelve el nivel automáticamente
   - Verifica que todas las cajas llegan a las metas

3. **Test de Complejidad:**
   - Aumenta `boxCount` a 5-6
   - Aumenta dimensiones a 12x10
   - Verifica que aún genera y resuelve (puede tardar más)

---

## ?? Notas Importantes

- El sistema usa reflexión en `MenuController.ExecuteMove()` para acceder a métodos privados
- Los valores de Color en `GameManager` deben estar en rango 0-1 (ya corregido)
- El generador usa el método "Reverse Solving" que es más confiable que la generación aleatoria
- El solver puede fallar en niveles extremadamente complejos (>10,000 estados)

---

## ?? Integración con tu Código Actual

El sistema es compatible con:
- ? `PlayerController` - Usa los mismos métodos de movimiento
- ? `BoxController` - Detecta correctamente cajas en metas
- ? `GameManager` - Usa los colores y verificación de victoria
- ? Sistema de tags de Unity - "Player", "Box", "Goal", "Wall"
- ? LayerMask para detección de colisiones

No requiere cambios en tu código existente, solo añade funcionalidad nueva.

---

**¡Disfruta de tu Sokoban con generación inteligente y solver automático!** ???
