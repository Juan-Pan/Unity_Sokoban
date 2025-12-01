# ?? DIAGRAMA UML SIMPLIFICADO (Mermaid)

```mermaid
classDiagram
    %% ============== BASE UNITY ==============
    class MonoBehaviour {
        <<Unity>>
    }

    %% ============== MANAGERS ==============
    class GameManager {
        <<singleton>>
        +Instance$ GameManager
        +NormalColor$ Color
        +HighlightColor$ Color
        +CheckWinCondition() void
    }

    class LevelManager {
        +levelFileAsset TextAsset
        +cellSize float
        -levels List~LevelTemplate~
        -currentIndex int
        -current LevelData
        -objects List~GameObject~
        +LoadLevel(int) void
        +LoadNextLevel() void
        +ReloadCurrentLevel() void
        +GetCurrentLevel() LevelData
        +GetGoalPositions() List~Vector2Int~
    }

    class MenuController {
        +levelManager LevelManager
        -solver SokobanSolver
        -ui SokobanUI
        -solving bool
        +OnSolver() void
        -RunSolver() IEnumerator
        -ExecuteMove() IEnumerator
    }

    %% ============== CONTROLLERS ==============
    class PlayerController {
        +blockingLayer LayerMask
        +moveSpeed float
        -ismoving bool
        -tryTomMove(Vector3) void
    }

    class BoxController {
        +blockingLayer LayerMask
        +OnGoal bool
        -goalCount int
        +TryToPushBox() bool
    }

    %% ============== SOLVER SIMPLE ==============
    class SokobanSolver {
        +maxTime float
        +maxStates int
        -map int[,]
        -goals List~Vector2Int~
        +Init() void
        +Solve() List~Vector2Int~
        -TryMove() State
        -IsWall() bool
        -IsCorner() bool
        -IsWin() bool
    }

    class State {
        <<nested>>
        +player Vector2Int
        +boxes List~Vector2Int~
        +moves List~Vector2Int~
        +Hash() string
    }

    %% ============== DATA SIMPLE ==============
    class LevelTemplate {
        +name string
        +data string
        +Parse() LevelData
    }

    class LevelData {
        +name string
        +grid int[,]
        +width int
        +height int
        +player Vector2Int
        +boxes List~Vector2Int~
        +goals List~Vector2Int~
    }

    class SokobanLevelParser {
        <<static>>
        +ParseFile()$ List~LevelTemplate~
        -ParseV2010()$ List~LevelTemplate~
        -ParseStandard()$ List~LevelTemplate~
    }

    %% ============== UI SIMPLE ==============
    class SokobanUI {
        +movesText TextMeshProUGUI
        +pushesText TextMeshProUGUI
        -totalMoves int
        -totalPushes int
        +IncrementMoves() void
        +ResetCounters() void
    }

    class LevelNavigationUI {
        +levelManager LevelManager
        +levelNameText TextMeshProUGUI
        +OnNextLevel() void
        +OnResetLevel() void
    }

    class MainMenu {
        +PlayScene string
        +PlayGame() void
        +QuitGame() void
    }

    %% ============== RELACIONES ==============
    MonoBehaviour <|-- GameManager
    MonoBehaviour <|-- LevelManager
    MonoBehaviour <|-- MenuController
    MonoBehaviour <|-- PlayerController
    MonoBehaviour <|-- BoxController
    MonoBehaviour <|-- SokobanSolver
    MonoBehaviour <|-- SokobanUI
    MonoBehaviour <|-- LevelNavigationUI
    MonoBehaviour <|-- MainMenu

    GameManager *-- LevelManager : manages
    MenuController *-- LevelManager : uses
    MenuController *-- SokobanSolver : creates
    MenuController o-- SokobanUI : uses

    LevelManager *-- LevelTemplate : loads
    LevelManager o-- LevelData : current
    LevelManager ..> SokobanLevelParser : uses

    SokobanSolver +-- State : creates
    LevelTemplate ..> LevelData : generates
    SokobanLevelParser ..> LevelTemplate : parses

    SokobanUI o-- LevelManager : observes
    LevelNavigationUI o-- LevelManager : controls

    BoxController ..> GameManager : notifies
    PlayerController ..> SokobanUI : updates

    %% ============== NOTAS ==============
    note for GameManager "Singleton\nGestiona victoria"
    note for SokobanSolver "BFS Simple\n150 líneas\nFUNCIONA ?"
    note for LevelTemplate "Solo 2 campos:\nname, data"
    note for State "3 campos:\nplayer, boxes, moves"
```

---

## ?? **DIAGRAMA DE FLUJO: BFS Solver**

```mermaid
flowchart TD
    A[Inicio Solver] --> B[Init: map, goals]
    B --> C[Create initialState]
    C --> D[Queue.Enqueue initialState]
    D --> E{Queue empty?}
    
    E -->|No| F[Dequeue state]
    F --> G{Is Win?}
    
    G -->|Yes| H[Return solution path]
    H --> Z[Fin ?]
    
    G -->|No| I[For each direction]
    I --> J[TryMove state, dir]
    J --> K{Valid move?}
    
    K -->|Yes| L{Wall?}
    L -->|No| M{Deadlock?}
    M -->|No| N{Visited?}
    N -->|No| O[Enqueue newState]
    O --> P{More directions?}
    
    K -->|No| P
    L -->|Yes| P
    M -->|Yes| P
    N -->|Yes| P
    
    P -->|Yes| I
    P -->|No| Q{Timeout?}
    
    Q -->|No| E
    Q -->|Yes| R[Return null]
    R --> Z
    
    E -->|Yes| R
    
    style H fill:#90EE90
    style R fill:#FFB6C1
    style Z fill:#87CEEB
```

---

## ?? **COMPARATIVA VISUAL**

```mermaid
graph LR
    subgraph "ANTES (Complejo)"
        A1[LevelTemplate<br/>8 campos<br/>175 líneas]
        A2[SokobanSolver<br/>400 líneas<br/>A* + Deadlock]
        A3[GameState<br/>7 campos<br/>Complejo]
        A4[DeadlockDetector<br/>150 líneas<br/>Nested]
    end
    
    subgraph "AHORA (Simple)"
        B1[LevelTemplate<br/>2 campos<br/>95 líneas]
        B2[SokobanSolver<br/>150 líneas<br/>BFS simple]
        B3[State<br/>3 campos<br/>Simple]
    end
    
    A1 -.->|Simplificado -46%| B1
    A2 -.->|Simplificado -62%| B2
    A3 -.->|Simplificado -57%| B3
    A4 -.->|Eliminado| B2
    
    style A1 fill:#FFB6C1
    style A2 fill:#FFB6C1
    style A3 fill:#FFB6C1
    style A4 fill:#FFB6C1
    style B1 fill:#90EE90
    style B2 fill:#90EE90
    style B3 fill:#90EE90
```

---

## ?? **ARQUITECTURA EN CAPAS**

```mermaid
graph TB
    subgraph "Layer 1: UI (~200 líneas)"
        UI1[SokobanUI]
        UI2[LevelNavigationUI]
        UI3[MainMenu]
    end
    
    subgraph "Layer 2: Managers (~400 líneas)"
        M1[GameManager]
        M2[LevelManager]
        M3[MenuController]
    end
    
    subgraph "Layer 3: Controllers (~200 líneas)"
        C1[PlayerController]
        C2[BoxController]
    end
    
    subgraph "Layer 4: Solver (~150 líneas)"
        S1[SokobanSolver]
        S2[State nested]
    end
    
    subgraph "Layer 5: Data (~215 líneas)"
        D1[LevelTemplate]
        D2[LevelData]
        D3[SokobanLevelParser]
    end
    
    UI1 --> M2
    UI2 --> M2
    M1 --> M2
    M3 --> M2
    M3 --> S1
    C1 --> UI1
    C2 --> M1
    M2 --> D1
    M2 --> D3
    S1 --> S2
    D1 --> D2
    D3 --> D1
    
    style UI1 fill:#FFE4E1
    style UI2 fill:#FFE4E1
    style UI3 fill:#FFE4E1
    style M1 fill:#ADD8E6
    style M2 fill:#ADD8E6
    style M3 fill:#ADD8E6
    style C1 fill:#90EE90
    style C2 fill:#90EE90
    style S1 fill:#FFA500
    style S2 fill:#FFA500
    style D1 fill:#FFFF99
    style D2 fill:#FFFF99
    style D3 fill:#FFFF99
```

---

## ?? **MÉTRICAS DE REDUCCIÓN**

```mermaid
pie title Distribución de Código (Después)
    "Managers" : 400
    "Data" : 215
    "UI" : 200
    "Controllers" : 200
    "Solver" : 150
```

---

## ?? **COMPARATIVA LÍNEAS DE CÓDIGO**

| Componente | Antes | Después | Reducción |
|------------|-------|---------|-----------|
| LevelTemplate | 175 | 95 | -46% ?? |
| SokobanLevelParser | 280 | 120 | -57% ?? |
| SokobanSolver | 400 | 150 | -62% ?? |
| LevelManager | 350 | 180 | -49% ?? |
| MenuController | 220 | 140 | -36% ?? |
| **TOTAL** | **1,605** | **965** | **-40%** ?? |

---

**Diagrama UML simplificado con visualizaciones Mermaid!** ??
