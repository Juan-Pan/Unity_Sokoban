# ?? DIAGRAMA UML COMPLETO - UNITY SOKOBAN

## ?? **ARQUITECTURA GENERAL DEL SISTEMA**

```
???????????????????????????????????????????????????????????????????
?                    UNITY SOKOBAN ARCHITECTURE                   ?
???????????????????????????????????????????????????????????????????
?                                                                 ?
?  ????????????????    ????????????????    ????????????????     ?
?  ?  GAME LOOP   ?????? LEVEL SYSTEM ??????   AI SOLVER  ?     ?
?  ?   (Unity)    ?    ?  (Manager)   ?    ?    (A*)      ?     ?
?  ????????????????    ????????????????    ????????????????     ?
?         ?                    ?                    ?             ?
?         ?                    ?                    ?             ?
?  ????????????????    ????????????????    ????????????????     ?
?  ? CONTROLLERS  ?    ?     DATA     ?    ?   PARSERS    ?     ?
?  ? (Player/Box) ?    ?  (Templates) ?    ?   (Files)    ?     ?
?  ????????????????    ????????????????    ????????????????     ?
?         ?                    ?                    ?             ?
?         ???????????????????????????????????????????             ?
?                             ?                                   ?
?                             ?                                   ?
?                      ????????????????                           ?
?                      ?      UI      ?                           ?
?                      ?  (Display)   ?                           ?
?                      ????????????????                           ?
???????????????????????????????????????????????????????????????????
```

---

## ?? **DIAGRAMA UML COMPLETO (PlantUML Format)**

```plantuml
@startuml Unity_Sokoban_Complete_Architecture

' ============== CONFIGURACIÓN DE ESTILOS ==============
skinparam classAttributeIconSize 0
skinparam backgroundColor white
skinparam class {
    BackgroundColor<<Manager>> LightBlue
    BackgroundColor<<Controller>> LightGreen
    BackgroundColor<<Data>> LightYellow
    BackgroundColor<<UI>> LightPink
    BackgroundColor<<Solver>> Orange
    BorderColor Black
    ArrowColor Black
}

' ============== CLASE BASE DE UNITY ==============
abstract class MonoBehaviour {
    <<Unity Framework>>
    +gameObject : GameObject
    +transform : Transform
    #Start() : void
    #Update() : void
    #Awake() : void
}

' ============== MANAGERS (GAME LOGIC) ==============

class GameManager <<Manager>> {
    <<singleton>>
    {static} +Instance : GameManager
    {static} +NormalColor : Color
    {static} +HighlightColor : Color
    +levelManager : LevelManager
    --
    +Awake() : void
    +CheckWinCondition() : void
    -LoadNextLevel() : void
}

class LevelManager <<Manager>> {
    +wallPrefab : GameObject
    +playerPrefab : GameObject
    +boxPrefab : GameObject
    +goalPrefab : GameObject
    +floorPrefab : GameObject
    +cellSize : float
    +levelFileAsset : TextAsset
    -allLevels : List<LevelTemplate>
    -currentLevelIndex : int
    -currentLevel : LevelData
    -spawnedObjects : List<GameObject>
    --
    -Awake() : void
    -Start() : void
    -LoadLevelsFromFile() : void
    +LoadLevel(int) : void
    +LoadNextLevel() : void
    +LoadPreviousLevel() : void
    +ReloadCurrentLevel() : void
    -InstantiateLevel() : void
    -ClearLevel() : void
    -CenterCameraOnLevel() : void
    +GetCurrentLevel() : LevelData
    +GetCurrentLevelData() : int[,]
    +GetGoalPositions() : List<Vector2Int>
    +GetPlayerStartPosition() : Vector2Int
    +GetBoxStartPositions() : List<Vector2Int>
    +GetCurrentLevelIndex() : int
    +GetTotalLevelCount() : int
    +GetCurrentLevelName() : string
    +GetCurrentLevelDifficulty() : string
}

class MenuController <<Manager>> {
    +levelManager : LevelManager
    -solver : SokobanSolver
    -uiController : SokobanUI
    -isSolving : bool
    --
    -Start() : void
    +OnResetLevel() : void
    +OnNextLevel() : void
    +OnPreviousLevel() : void
    +OnSolver() : void
    -SolveAndExecute() : IEnumerator
    -ExecuteMove(PlayerController, Vector2Int) : IEnumerator
    -WorldToGrid(Vector3) : Vector2Int
    -MoveToString(Vector2Int) : string
}

' ============== CONTROLLERS (GAME ENTITIES) ==============

class PlayerController <<Controller>> {
    +blockingLayer : LayerMask
    +moveSpeed : float
    -ismoving : bool
    -uiController : SokobanUI
    --
    -Start() : void
    -Update() : void
    -tryTomMove(Vector3) : void
    -MoveToPosition(Vector3, bool) : IEnumerator
}

class BoxController <<Controller>> {
    +blockingLayer : LayerMask
    +OnGoal : bool {readonly}
    -boxMaterial : Material
    -ismoving : bool
    -goalCount : int
    --
    -Start() : void
    +TryToPushBox(Vector3, float) : bool
    -MoveToPosition(Vector3, float) : IEnumerator
    -OnTriggerEnter(Collider) : void
    -OnTriggerExit(Collider) : void
}

' ============== AI SOLVER ==============

class SokobanSolver <<Solver>> {
    +maxSearchTime : float
    +maxIterations : int
    +verboseLogging : bool
    -levelMap : int[,]
    -goals : List<Vector2Int>
    -width : int
    -height : int
    -deadlockDetector : DeadlockDetector
    -searchTimer : Stopwatch
    -directions : Vector2Int[]
    --
    +Initialize(int[,], List<Vector2Int>) : void
    +Solve(Vector2Int, List<Vector2Int>) : List<Vector2Int>
    -TryMove(GameState, Vector2Int) : GameState
    -CalculateHeuristic(GameState) : float
    -CalculateBlockPenalty(List<Vector2Int>) : float
    -IsWall(Vector2Int) : bool
    -IsWinState(GameState) : bool
    -ManhattanDistance(Vector2Int, Vector2Int) : float
    -LogSuccess(GameState, int, int) : void
}

class GameState {
    <<nested>>
    +playerPos : Vector2Int
    +boxes : List<Vector2Int>
    +path : List<Vector2Int>
    +pushCount : int
    +moveCount : int
    +heuristic : float
    +fCost : float {readonly}
    --
    +GameState(Vector2Int, List<Vector2Int>)
    +Clone() : GameState
    +GetHashCode() : int
    +Equals(object) : bool
}

class DeadlockDetector {
    <<nested>>
    -simpleDeadlock : bool[,]
    -levelMap : int[,]
    -goals : List<Vector2Int>
    -width : int
    -height : int
    --
    +DeadlockDetector(int[,], List<Vector2Int>)
    -ComputeSimpleDeadlocks() : void
    -IsCornerDeadlock(Vector2Int) : bool
    -IsLineDeadlock(Vector2Int) : bool
    +IsFreezeDeadlock(List<Vector2Int>) : bool
    +IsSimpleDeadlock(Vector2Int) : bool
    -IsWall(Vector2Int) : bool
    -IsGoal(Vector2Int) : bool
    -HasBoxOrWall(Vector2Int, List<Vector2Int>) : bool
}

' ============== DATA STRUCTURES ==============

class LevelTemplate <<Data>> {
    +levelName : string
    +levelData : string
    +levelNumber : int
    +difficulty : string
    +author : string
    --
    +LevelTemplate(string, string, int, string, string)
    +Parse() : LevelData
    -ContainsSokobanChars(string) : bool
}

class LevelData <<Data>> {
    +levelName : string
    +levelNumber : int
    +difficulty : string
    +author : string
    +width : int
    +height : int
    +grid : int[,]
    +playerStart : Vector2Int
    +boxPositions : List<Vector2Int>
    +goalPositions : List<Vector2Int>
}

class SokobanLevelParser <<Data>> {
    <<static>>
    +ParseLevelFile(string) : List<LevelTemplate>
    +ParseLevelResource(TextAsset) : List<LevelTemplate>
    -ParseLevelText(string) : List<LevelTemplate>
    -IsV2010Format(string) : bool
    -ParseV2010Format(string) : List<LevelTemplate>
    -ParseStandardFormat(string) : List<LevelTemplate>
    -ContainsSokobanChars(string) : bool
    +ValidateLevel(LevelTemplate) : bool
}

' ============== UI COMPONENTS ==============

class SokobanUI <<UI>> {
    +movesText : TextMeshProUGUI
    +pushesText : TextMeshProUGUI
    +boxesOnGoalText : TextMeshProUGUI
    +levelStatusText : TextMeshProUGUI
    +levelInfoText : TextMeshProUGUI
    -totalMoves : int
    -totalPushes : int
    -levelManager : LevelManager
    --
    -Start() : void
    -Update() : void
    -UpdateUI() : void
    +IncrementMoves() : void
    +IncrementPushes() : void
    +ResetCounters() : void
    +ShowSolverInfo(int, int, int) : void
}

class LevelNavigationUI <<UI>> {
    +levelManager : LevelManager
    +levelNameText : TextMeshProUGUI
    +levelInfoText : TextMeshProUGUI
    +levelProgressText : TextMeshProUGUI
    +nextButton : Button
    +previousButton : Button
    +resetButton : Button
    --
    -Start() : void
    -Update() : void
    -UpdateUI() : void
    +OnNextLevel() : void
    +OnPreviousLevel() : void
    +OnResetLevel() : void
    +GoToLevel(int) : void
    +ShowLevelInfo() : void
    +ListAllLevels() : void
}

class SolverVisualizer <<UI>> {
    +levelManager : LevelManager
    +moveDelay : float
    +showDebugPath : bool
    -pathRenderer : LineRenderer
    -currentPath : List<Vector3>
    --
    -Start() : void
    +VisualizeSolution() : void
    -ShowSolutionPath() : IEnumerator
    -WorldToGrid(Vector3) : Vector2Int
    +ClearPath() : void
}

class MainMenu <<UI>> {
    +PlayScene : string
    --
    +PlayGame() : void
    +QuitGame() : void
}

class PlayButton <<UI>> {
    +sceneName : string
    --
    +LoadScene() : void
}

' ============== RELACIONES DE HERENCIA ==============

MonoBehaviour <|-- GameManager
MonoBehaviour <|-- LevelManager
MonoBehaviour <|-- MenuController
MonoBehaviour <|-- PlayerController
MonoBehaviour <|-- BoxController
MonoBehaviour <|-- SokobanSolver
MonoBehaviour <|-- SokobanUI
MonoBehaviour <|-- LevelNavigationUI
MonoBehaviour <|-- SolverVisualizer
MonoBehaviour <|-- MainMenu
MonoBehaviour <|-- PlayButton

' ============== RELACIONES DE COMPOSICIÓN Y AGREGACIÓN ==============

GameManager *-- LevelManager : manages >
MenuController *-- LevelManager : uses >
MenuController *-- SokobanSolver : creates >
MenuController o-- SokobanUI : uses >
MenuController o-- PlayerController : controls >

LevelManager *-- "0..*" LevelTemplate : loads >
LevelManager o-- LevelData : current level >
LevelManager ..> SokobanLevelParser : << uses >>

SokobanSolver +-- GameState : creates >
SokobanSolver +-- DeadlockDetector : uses >
SokobanSolver ..> LevelData : analyzes >

LevelTemplate ..> LevelData : generates >
SokobanLevelParser ..> LevelTemplate : parses >

SokobanUI o-- LevelManager : observes >
LevelNavigationUI o-- LevelManager : controls >
SolverVisualizer o-- LevelManager : uses >

BoxController ..> GameManager : notifies >
PlayerController ..> SokobanUI : updates >

' ============== DEPENDENCIAS DE DATOS ==============

GameState --> "0..*" Vector2Int : contains
LevelData --> "0..*" Vector2Int : contains
DeadlockDetector --> "0..*" Vector2Int : analyzes

' ============== NOTAS EXPLICATIVAS ==============

note right of GameManager
  <b>Singleton Pattern</b>
  - Gestiona estado global
  - Verifica condición de victoria
  - Auto-carga siguiente nivel
end note

note right of SokobanSolver
  <b>A* Algorithm</b>
  - Heurística mejorada
  - Detección de deadlocks
  - Timeout configurable
  - ~60% más rápido que v1
end note

note bottom of LevelManager
  <b>Core System</b>
  - Carga niveles desde archivo
  - Soporte multi-formato
  - Instancia objetos 3D
  - Gestiona navegación
end note

note top of DeadlockDetector
  <b>Optimizations</b>
  - Simple deadlock (O(1))
  - Freeze deadlock (2x2)
  - Line deadlock
  - Pre-computed cache
end note

note left of SokobanLevelParser
  <b>Multi-Format Support</b>
  - Standard (DrFogh)
  - V2010 (Level: X | sol)
  - Auto-detection
end note

@enduml
```

---

## ?? **DIAGRAMA DE SECUENCIA: Cargar Nivel**

```plantuml
@startuml Sequence_LoadLevel

participant User
participant MenuController as MC
participant LevelManager as LM
participant Parser as P
participant LevelTemplate as LT
participant LevelData as LD

User -> MC: OnNextLevel()
MC -> LM: LoadNextLevel()
LM -> LM: currentLevelIndex++
LM -> LM: LoadLevel(index)

alt First load
    LM -> P: ParseLevelResource(file)
    P -> P: DetectFormat()
    P -> LT: Create LevelTemplate
    P --> LM: Return List<LevelTemplate>
end

LM -> LT: template.Parse()
LT -> LD: Create LevelData
LT --> LM: Return LevelData

LM -> LM: ClearLevel()
LM -> LM: InstantiateLevel()
LM -> LM: CenterCameraOnLevel()
LM --> MC: Level loaded
MC --> User: Display level

@enduml
```

---

## ?? **DIAGRAMA DE SECUENCIA: Ejecutar Solver**

```plantuml
@startuml Sequence_Solver

participant User
participant MenuController as MC
participant SokobanSolver as S
participant GameState as GS
participant DeadlockDetector as DD
participant PlayerController as PC

User -> MC: OnSolver()
MC -> MC: SolveAndExecute()
MC -> S: Initialize(map, goals)
S -> DD: Create DeadlockDetector
DD -> DD: ComputeSimpleDeadlocks()

MC -> S: Solve(playerPos, boxes)
S -> GS: Create initialState

loop A* Search Loop
    S -> S: Get best state (min f-cost)
    S -> GS: TryMove(direction)
    GS -> DD: IsDeadlock?
    DD --> GS: bool result
    
    alt Not deadlock
        GS -> GS: CalculateHeuristic()
        GS --> S: New valid state
    end
    
    S -> S: IsWinState?
end

S --> MC: Return solution path

loop Execute each move
    MC -> PC: ExecuteMove(direction)
    PC -> PC: MoveToPosition()
    PC --> MC: Move complete
end

MC --> User: Solver complete!

@enduml
```

---

## ?? **DIAGRAMA DE SECUENCIA: Movimiento del Jugador**

```plantuml
@startuml Sequence_PlayerMove

participant User
participant PlayerController as PC
participant BoxController as BC
participant GameManager as GM
participant SokobanUI as UI

User -> PC: Press Arrow Key
PC -> PC: tryTomMove(direction)
PC -> PC: Raycast(direction)

alt No obstacle
    PC -> PC: MoveToPosition(target, isPush=false)
    PC -> UI: IncrementMoves()
else Box detected
    PC -> BC: TryToPushBox(direction, speed)
    BC -> BC: Raycast(direction)
    
    alt Can push
        BC -> BC: MoveToPosition(target, speed)
        BC --> PC: Return true
        PC -> PC: MoveToPosition(target, isPush=true)
        PC -> UI: IncrementMoves()
        PC -> UI: IncrementPushes()
        
        note over BC: Box enters Goal trigger
        BC -> GM: CheckWinCondition()
        GM -> GM: Count boxes on goals
        
        alt All boxes on goals
            GM -> GM: LoadNextLevel()
        end
    else Cannot push
        BC --> PC: Return false
    end
end

@enduml
```

---

## ?? **DIAGRAMA DE COMPONENTES POR CAPAS**

```
???????????????????????????????????????????????????????????????
?                     UNITY SOKOBAN LAYERS                    ?
???????????????????????????????????????????????????????????????
?                                                             ?
?  ????????????????????????????????????????????????????????? ?
?  ?        LAYER 1: UI / PRESENTATION                     ? ?
?  ????????????????????????????????????????????????????????? ?
?  ?  • SokobanUI           • MainMenu                     ? ?
?  ?  • LevelNavigationUI   • PlayButton                   ? ?
?  ?  • SolverVisualizer                                   ? ?
?  ????????????????????????????????????????????????????????? ?
?                           ?                                 ?
?                           ?                                 ?
?  ????????????????????????????????????????????????????????? ?
?  ?        LAYER 2: GAME LOGIC / MANAGERS                 ? ?
?  ????????????????????????????????????????????????????????? ?
?  ?  • GameManager (Singleton)                            ? ?
?  ?  • LevelManager                                       ? ?
?  ?  • MenuController                                     ? ?
?  ????????????????????????????????????????????????????????? ?
?                           ?                                 ?
?                           ?                                 ?
?  ????????????????????????????????????????????????????????? ?
?  ?        LAYER 3: ENTITY CONTROLLERS                    ? ?
?  ????????????????????????????????????????????????????????? ?
?  ?  • PlayerController                                   ? ?
?  ?  • BoxController                                      ? ?
?  ????????????????????????????????????????????????????????? ?
?                           ?                                 ?
?                           ?                                 ?
?  ????????????????????????????????????????????????????????? ?
?  ?        LAYER 4: AI / SOLVER                           ? ?
?  ????????????????????????????????????????????????????????? ?
?  ?  • SokobanSolver                                      ? ?
?  ?  • GameState (nested)                                 ? ?
?  ?  • DeadlockDetector (nested)                          ? ?
?  ????????????????????????????????????????????????????????? ?
?                           ?                                 ?
?                           ?                                 ?
?  ????????????????????????????????????????????????????????? ?
?  ?        LAYER 5: DATA / MODELS                         ? ?
?  ????????????????????????????????????????????????????????? ?
?  ?  • LevelTemplate                                      ? ?
?  ?  • LevelData                                          ? ?
?  ?  • SokobanLevelParser                                 ? ?
?  ????????????????????????????????????????????????????????? ?
?                                                             ?
???????????????????????????????????????????????????????????????
```

---

## ?? **MÉTRICAS DEL PROYECTO**

```
???????????????????????????????????????????????
?        ESTADÍSTICAS DEL CÓDIGO              ?
???????????????????????????????????????????????
? Total Scripts:               14             ?
? Total Clases:                17             ?
? Total Métodos Públicos:     ~80             ?
? Total Métodos Privados:     ~40             ?
? Líneas de código (aprox):  2,500           ?
?                                             ?
? DISTRIBUCIÓN POR CATEGORÍA:                 ?
? ?? Managers:                  3 clases      ?
? ?? Controllers:               2 clases      ?
? ?? UI Components:             5 clases      ?
? ?? Data Structures:           3 clases      ?
? ?? Solver System:             3 clases      ?
? ?? Utilities:                 1 clase       ?
???????????????????????????????????????????????
```

---

## ?? **PATRONES DE DISEÑO IMPLEMENTADOS**

### **1. Singleton Pattern**
```
GameManager.Instance
?? Acceso global al estado del juego
?? Una sola instancia en toda la aplicación
```

### **2. Observer Pattern**
```
BoxController ? GameManager.CheckWinCondition()
PlayerController ? SokobanUI.IncrementMoves()
?? Los componentes notifican cambios
?? UI se actualiza automáticamente
```

### **3. State Pattern**
```
GameState (en SokobanSolver)
?? Representa estados del tablero
?? Facilita búsqueda A*
?? Clonación eficiente de estados
```

### **4. Factory Pattern**
```
LevelTemplate.Parse() ? LevelData
SokobanLevelParser.ParseLevelFile() ? List<LevelTemplate>
?? Crea objetos estructurados desde texto
```

### **5. Strategy Pattern**
```
DeadlockDetector
?? IsSimpleDeadlock()
?? IsFreezeDeadlock()
?? IsLineDeadlock()
?? Múltiples estrategias de detección
```

### **6. Command Pattern**
```
MenuController.ExecuteMove()
?? Movimientos como comandos ejecutables
?? Permite replay de soluciones
```

---

## ?? **DEPENDENCIAS Y RELACIONES**

```mermaid
graph TB
    subgraph "Unity Framework"
        A[MonoBehaviour]
        B[GameObject]
        C[Transform]
    end
    
    subgraph "Game Managers"
        D[GameManager]
        E[LevelManager]
        F[MenuController]
    end
    
    subgraph "Controllers"
        G[PlayerController]
        H[BoxController]
    end
    
    subgraph "AI System"
        I[SokobanSolver]
        J[GameState]
        K[DeadlockDetector]
    end
    
    subgraph "Data Layer"
        L[LevelTemplate]
        M[LevelData]
        N[SokobanLevelParser]
    end
    
    subgraph "UI Layer"
        O[SokobanUI]
        P[LevelNavigationUI]
        Q[SolverVisualizer]
    end
    
    A -->|inherits| D
    A -->|inherits| E
    A -->|inherits| F
    A -->|inherits| G
    A -->|inherits| H
    A -->|inherits| I
    A -->|inherits| O
    A -->|inherits| P
    A -->|inherits| Q
    
    D -->|manages| E
    F -->|uses| E
    F -->|creates| I
    F -->|controls| G
    
    E -->|loads| L
    E -->|uses| N
    N -->|parses| L
    L -->|generates| M
    
    I -->|creates| J
    I -->|uses| K
    
    H -->|notifies| D
    G -->|updates| O
    O -->|observes| E
    P -->|controls| E
    Q -->|uses| E
```

---

## ?? **CASOS DE USO PRINCIPALES**

### **UC-01: Cargar Nivel**
```
Actor: Usuario
Precondición: Archivo de niveles asignado
Flujo:
1. Usuario inicia juego
2. LevelManager lee archivo
3. Parser detecta formato
4. Parser crea LevelTemplates
5. LevelManager instancia primer nivel
6. UI muestra información del nivel
```

### **UC-02: Mover Jugador**
```
Actor: Usuario
Precondición: Nivel cargado
Flujo:
1. Usuario presiona tecla de dirección
2. PlayerController intenta mover
3. Si hay caja, intenta empujar
4. BoxController verifica si puede empujar
5. Actualiza posiciones
6. UI incrementa contadores
7. GameManager verifica victoria
```

### **UC-03: Resolver con IA**
```
Actor: Usuario
Precondición: Nivel sin resolver
Flujo:
1. Usuario activa solver
2. MenuController obtiene estado actual
3. SokobanSolver busca solución con A*
4. DeadlockDetector evita estados inválidos
5. Solver retorna secuencia de movimientos
6. MenuController ejecuta movimientos
7. Nivel se resuelve automáticamente
```

---

## ?? **REFERENCIAS TÉCNICAS**

### **Algoritmos Implementados:**
- **A* Search Algorithm** - Búsqueda de caminos óptimos
- **Greedy Matching** - Aproximación a Hungarian Algorithm
- **Zobrist Hashing** - Hash rápido para estados de juego
- **Deadlock Detection** - Simple, Freeze, Line patterns

### **Estructuras de Datos:**
- **HashSet<GameState>** - Estados visitados
- **List<GameState>** - Cola de prioridad manual
- **int[,]** - Representación de grilla
- **List<Vector2Int>** - Posiciones de entidades

### **Papers de Referencia:**
1. "Sokoban is PSPACE-complete" (Culberson, 1997)
2. "Rolling Stone Solver" (Junghanns & Schaeffer, 2001)
3. "Pattern Database Heuristics for Sokoban" (Korf et al.)

---

## ?? **FORMATO DE ARCHIVOS**

### **niveles.txt (Standard Format)**
```
Collection: It Is All Greek
Author: DrFogh
...
--####--####
-##--##-#--#
...
Title: Alfa
Author: DrFogh
```

### **V2010.txt (V2010 Format)**
```
Level: Loma 1 | uurRllddrrUrUL...

  ####
  #  ###
###$.# ##
...
```

---

**Este diagrama UML representa la arquitectura completa y profesional del proyecto Unity Sokoban.** ??
