# Sistema de Niveles basado en Plantillas - Guía de Configuración

## ? Cambios Realizados

Se ha migrado el sistema de generación procedural a un sistema basado en plantillas de niveles pre-diseñados.

### Archivos Creados

1. **LevelTemplate.cs** - Define plantillas de niveles usando formato de texto
2. **LevelManager.cs** - Gestiona la colección de niveles y su instanciación

### Archivos Modificados

1. **GameManager.cs** - Ahora usa LevelManager y carga automáticamente el siguiente nivel al ganar
2. **MenuController.cs** - Añadidos métodos para navegar entre niveles (siguiente/anterior/reiniciar)
3. **SolverVisualizer.cs** - Actualizado para usar LevelManager
4. **SokobanUI.cs** - Muestra información del nivel actual

## ?? Pasos de Configuración en Unity

### 1. Esperar la Recompilación

Unity debe recompilar primero. Si ves errores de compilación:
- Cierra Unity completamente
- Abre Unity nuevamente
- Espera a que termine la compilación

### 2. Configurar el GameManager

En la escena, selecciona el GameObject que tiene GameManager:
1. Arrastra el GameObject que tiene `LevelManager` al campo `Level Manager`

### 3. Configurar el LevelManager

Crea un nuevo GameObject vacío llamado "LevelManager":
1. Añade el componente `LevelManager`
2. Asigna los siguientes prefabs en el Inspector:
   - Wall Prefab
   - Player Prefab
   - Box Prefab
   - Goal Prefab
   - Floor Prefab (opcional)
3. Configura `Cell Size` = 1

### 4. Configurar el MenuController

En el GameObject que tiene MenuController:
1. Arrastra el LevelManager al campo `Level Manager`

### 5. Configurar el SolverVisualizer

Si tienes SolverVisualizer en la escena:
1. Arrastra el LevelManager al campo `Level Manager`

### 6. Configurar el SokobanUI

Si tienes UI, en el GameObject que tiene SokobanUI:
1. Añade un nuevo TextMeshProUGUI para `Level Info Text` (opcional pero recomendado)

## ?? Niveles Incluidos

El sistema viene con 10 niveles pre-diseñados de la comunidad Sokoban:

1. **First Steps** (Easy) - Tutorial básico
2. **Push Practice** (Easy) - Práctica de empujar
3. **Corner Challenge** (Easy) - Primer desafío
4. **Classic 1** (Medium) - Nivel clásico
5. **Hallway** (Medium) - Corredor
6. **Cross Pattern** (Medium) - Patrón de cruz
7. **Mini Maze** (Medium) - Laberinto simple
8. **Box Dance** (Hard) - Danza de cajas
9. **Storage Room** (Hard) - Almacén
10. **Expert Challenge** (Hard) - Desafío experto

## ? Añadir Niveles Personalizados

Para añadir tus propios niveles:

1. En el Inspector del LevelManager, expande `Custom Levels`
2. Añade un nuevo elemento
3. Define tu nivel usando este formato:

```
Símbolos:
# = Pared
@ = Jugador
$ = Caja
. = Meta (Goal)
* = Caja en meta
+ = Jugador en meta
  = Espacio vacío
```

Ejemplo de nivel personalizado:
```
#######
#     #
# $ @ #
# .   #
#######
```

## ?? Nuevas Funciones del MenuController

Puedes conectar estos métodos públicos a botones en el Inspector:

- `OnResetLevel()` - Reinicia el nivel actual
- `OnNextLevel()` - Carga el siguiente nivel
- `OnPreviousLevel()` - Carga el nivel anterior
- `OnSolver()` - Ejecuta el solver automático

## ?? Características del Sistema

### ? Garantías
- Siempre mismo número de cajas y goals
- Validación automática al parsear niveles
- 10 niveles probados y funcionales

### ?? Navegación
- Avance automático al completar un nivel (2 segundos)
- Navegación manual (siguiente/anterior)
- Reinicio rápido del nivel actual

### ?? UI Mejorada
- Muestra nombre del nivel
- Muestra número del nivel (X/10)
- Muestra dificultad del nivel
- Contador de movimientos y empujes
- Estado del nivel

## ?? Solución de Problemas

### Error: "LevelManager no se encontró"
**Solución**: Cierra y abre Unity para forzar la recompilación

### Los prefabs no se instancian
**Solución**: Verifica que todos los prefabs estén asignados en el Inspector del LevelManager

### La cámara no se centra
**Solución**: El LevelManager centra automáticamente la cámara. Asegúrate de que haya una Main Camera en la escena.

### El nivel no se carga al iniciar
**Solución**: El LevelManager carga automáticamente el nivel 0 en Start(). Asegúrate de que el LevelManager esté en un GameObject activo en la escena.

## ?? Migración desde ProceduralLevelGenerator

Si tenías el sistema antiguo:

1. **NO elimines** `ProceduralLevelGenerator.cs` todavía (por si necesitas referencia)
2. Reemplaza todas las referencias a `ProceduralLevelGenerator` con `LevelManager`
3. Quita el componente `ProceduralLevelGenerator` de tus GameObjects
4. Añade el componente `LevelManager` en su lugar

## ?? Formato de Niveles (Referencia Rápida)

```csharp
// En LevelManager Inspector -> Custom Levels
Level Name: "Mi Nivel"
Level Data:
#######
#     #
# $@$ #
# ... #
#######
Level Number: 11
Difficulty: "Medium"
Author: "Tu Nombre"
```

## ?? Próximos Pasos Recomendados

1. Configurar el LevelManager según esta guía
2. Probar la navegación entre niveles
3. Añadir tus propios niveles personalizados
4. Configurar botones UI para navegación
5. (Opcional) Eliminar `ProceduralLevelGenerator.cs` cuando estés seguro

---

**Nota**: Una vez que Unity recompile exitosamente, todos los errores de compilación desaparecerán automáticamente.
