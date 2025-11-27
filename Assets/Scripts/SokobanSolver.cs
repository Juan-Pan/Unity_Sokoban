using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class SokobanSolver : MonoBehaviour
{
    // ============== CLASES INTERNAS ==============
    
    /// <summary>
    /// Representa un estado del juego
    /// </summary>
    public class GameState
    {
        public Vector2Int playerPos;
        public List<Vector2Int> boxes;
        public List<Vector2Int> path; // Movimientos del jugador
        public int pushCount;
        public float heuristic;

        public GameState(Vector2Int player, List<Vector2Int> boxList)
        {
            playerPos = player;
            boxes = new List<Vector2Int>(boxList);
            path = new List<Vector2Int>();
            pushCount = 0;
        }

        public GameState Clone()
        {
            var clone = new GameState(playerPos, boxes)
            {
                path = new List<Vector2Int>(path),
                pushCount = pushCount,
                heuristic = heuristic
            };
            return clone;
        }

        public string GetHashKey()
        {
            var sortedBoxes = boxes.OrderBy(b => b.y).ThenBy(b => b.x).ToList();
            return $"{playerPos.x},{playerPos.y}|{string.Join(";", sortedBoxes.Select(b => $"{b.x},{b.y}"))}";
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 31 + playerPos.x;
                hash = hash * 31 + playerPos.y;
                foreach (var b in boxes.OrderBy(box => box.y).ThenBy(box => box.x))
                {
                    hash = hash * 31 + b.x;
                    hash = hash * 31 + b.y;
                }
                return hash;
            }
        }
    }

    // ============== DETECCIÓN DE DEADLOCKS ==============
    
    /// <summary>
    /// Detector de deadlocks avanzado
    /// </summary>
    private class DeadlockDetector
    {
        private readonly bool[,] simpleDeadlock;
        private readonly int[,] levelMap;
        private readonly List<Vector2Int> goals;
        private readonly int width, height;

        public DeadlockDetector(int[,] map, List<Vector2Int> goalPositions)
        {
            levelMap = map;
            goals = goalPositions;
            height = map.GetLength(0);
            width = map.GetLength(1);
            simpleDeadlock = new bool[height, width];
            ComputeSimpleDeadlocks();
        }

        /// <summary>
        /// Pre-calcula posiciones que son deadlock simple (esquinas, paredes)
        /// </summary>
        private void ComputeSimpleDeadlocks()
        {
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    var pos = new Vector2Int(x, y);
                    if (IsWall(pos) || IsGoal(pos)) continue;
                    if (IsCornerDeadlock(pos)) simpleDeadlock[y, x] = true;
                }
            }
        }

        /// <summary>
        /// Detecta deadlock de esquina (caja atrapada entre dos paredes)
        /// </summary>
        private bool IsCornerDeadlock(Vector2Int pos)
        {
            bool upWall = IsWall(pos + Vector2Int.up);
            bool downWall = IsWall(pos + Vector2Int.down);
            bool leftWall = IsWall(pos + Vector2Int.left);
            bool rightWall = IsWall(pos + Vector2Int.right);

            // Esquinas: dos paredes adyacentes
            return (upWall && rightWall) || (rightWall && downWall) || 
                   (downWall && leftWall) || (leftWall && upWall);
        }

        /// <summary>
        /// Detecta deadlock de congelamiento (2x2 boxes/walls que no pueden moverse)
        /// </summary>
        public bool IsFreezeDeadlock(List<Vector2Int> boxes)
        {
            foreach (var box in boxes)
            {
                if (IsGoal(box)) continue;
                
                // Prueba todas las configuraciones 2x2 ancladas en esta caja
                for (int dy = 0; dy <= 1; dy++)
                {
                    for (int dx = 0; dx <= 1; dx++)
                    {
                        var p1 = box;
                        var p2 = new Vector2Int(box.x + 1 - dx, box.y + dy);
                        var p3 = new Vector2Int(box.x + dx, box.y + 1 - dy);
                        var p4 = new Vector2Int(box.x + 1 - dx, box.y + 1 - dy);

                        bool has2 = HasBoxOrWall(p2, boxes);
                        bool has3 = HasBoxOrWall(p3, boxes);
                        bool has4 = HasBoxOrWall(p4, boxes);

                        if (has2 && has3 && has4)
                        {
                            // Si alguna no es meta ? deadlock
                            if (!IsGoal(p1) || !IsGoal(p2) || !IsGoal(p3) || !IsGoal(p4))
                                return true;
                        }
                    }
                }
            }
            return false;
        }

        public bool IsSimpleDeadlock(Vector2Int pos)
        {
            if (pos.x < 0 || pos.x >= width || pos.y < 0 || pos.y >= height)
                return false;
            return simpleDeadlock[pos.y, pos.x];
        }

        private bool IsWall(Vector2Int pos)
        {
            if (pos.x < 0 || pos.x >= width || pos.y < 0 || pos.y >= height)
                return true;
            return levelMap[pos.y, pos.x] == 1;
        }

        private bool IsGoal(Vector2Int pos)
        {
            return goals.Contains(pos);
        }

        private bool HasBoxOrWall(Vector2Int pos, List<Vector2Int> boxes)
        {
            return IsWall(pos) || boxes.Any(b => b == pos);
        }
    }

    // ============== VARIABLES PRIVADAS ==============
    
    private int[,] levelMap;
    private List<Vector2Int> goals;
    private int width, height;
    private DeadlockDetector deadlockDetector;

    // Direcciones: arriba, derecha, abajo, izquierda
    private readonly Vector2Int[] directions = {
        new Vector2Int(0, -1), // Arriba (W)
        new Vector2Int(1, 0),  // Derecha (D)
        new Vector2Int(0, 1),  // Abajo (S)
        new Vector2Int(-1, 0)  // Izquierda (A)
    };

    // ============== MÉTODOS PÚBLICOS ==============
    
    public void Initialize(int[,] map, List<Vector2Int> goalPositions)
    {
        levelMap = map;
        goals = goalPositions;
        height = map.GetLength(0);
        width = map.GetLength(1);
        
        // Inicializa detector de deadlocks
        deadlockDetector = new DeadlockDetector(map, goalPositions);
        
        Debug.Log("? Solver inicializado con detección de deadlocks mejorada");
    }

    /// <summary>
    /// Resuelve el puzzle usando A* con heurística mejorada y detección de deadlocks
    /// </summary>
    public List<Vector2Int> Solve(Vector2Int playerStart, List<Vector2Int> boxStart)
    {
        var openSet = new List<GameState>();
        var closedSet = new HashSet<string>();

        var initialState = new GameState(playerStart, boxStart);
        initialState.heuristic = CalculateEnhancedHeuristic(initialState);
        openSet.Add(initialState);

        int iterations = 0;
        int maxIterations = 20000; // Aumentado para niveles complejos

        while (openSet.Count > 0 && iterations < maxIterations)
        {
            iterations++;

            // Obtiene el estado con menor costo (f = g + h)
            openSet.Sort((a, b) =>
            {
                float fa = a.pushCount + a.heuristic;
                float fb = b.pushCount + b.heuristic;
                return fa.CompareTo(fb);
            });

            var currentState = openSet[0];
            openSet.RemoveAt(0);

            string stateKey = currentState.GetHashKey();
            if (closedSet.Contains(stateKey))
                continue;

            closedSet.Add(stateKey);

            // Verifica si ganó
            if (IsWinState(currentState))
            {
                Debug.Log($"?? ¡Solución encontrada!");
                Debug.Log($"   • Pushes: {currentState.pushCount}");
                Debug.Log($"   • Movimientos totales: {currentState.path.Count}");
                Debug.Log($"   • Iteraciones: {iterations}");
                Debug.Log($"   • Estados explorados: {closedSet.Count}");
                return currentState.path;
            }

            // Genera estados sucesores
            foreach (var dir in directions)
            {
                var newState = TryMove(currentState, dir);
                if (newState != null && !closedSet.Contains(newState.GetHashKey()))
                {
                    openSet.Add(newState);
                }
            }
        }

        Debug.LogWarning($"?? No se encontró solución después de {iterations} iteraciones");
        Debug.LogWarning($"   Estados explorados: {closedSet.Count}");
        return null;
    }

    // ============== MÉTODOS PRIVADOS ==============
    
    /// <summary>
    /// Intenta mover el jugador en una dirección
    /// </summary>
    private GameState TryMove(GameState state, Vector2Int direction)
    {
        Vector2Int newPlayerPos = state.playerPos + direction;

        // Verifica si el jugador choca con una pared
        if (IsWall(newPlayerPos))
            return null;

        // Verifica si hay una caja en la nueva posición
        int boxIndex = state.boxes.FindIndex(b => b == newPlayerPos);

        if (boxIndex >= 0)
        {
            // Hay una caja, intenta empujarla
            Vector2Int newBoxPos = newPlayerPos + direction;

            // Verifica si la nueva posición de la caja es válida
            if (IsWall(newBoxPos) || state.boxes.Any(b => b == newBoxPos))
                return null;

            // Verifica deadlock simple (pre-calculado)
            if (deadlockDetector.IsSimpleDeadlock(newBoxPos))
                return null;

            // Crea estado temporal para verificar freeze deadlock
            var tempBoxes = new List<Vector2Int>(state.boxes);
            tempBoxes[boxIndex] = newBoxPos;

            // Verifica freeze deadlock (2x2 configuraciones)
            if (deadlockDetector.IsFreezeDeadlock(tempBoxes))
                return null;

            // Crea nuevo estado con la caja empujada
            var newState = state.Clone();
            newState.playerPos = newPlayerPos;
            newState.boxes[boxIndex] = newBoxPos;
            newState.path.Add(direction);
            newState.pushCount++;
            newState.heuristic = CalculateEnhancedHeuristic(newState);

            return newState;
        }
        else
        {
            // No hay caja, solo mueve al jugador
            var newState = state.Clone();
            newState.playerPos = newPlayerPos;
            newState.path.Add(direction);
            newState.heuristic = CalculateEnhancedHeuristic(newState);

            return newState;
        }
    }

    /// <summary>
    /// Calcula heurística mejorada (matching + penalización por cajas bloqueadas)
    /// </summary>
    private float CalculateEnhancedHeuristic(GameState state)
    {
        float baseDistance = CalculateMinMatching(state.boxes);
        float penalty = CalculateBlockedBoxPenalty(state.boxes);
        
        return baseDistance + penalty;
    }

    /// <summary>
    /// Asignación húngara simplificada: cada caja a su meta más cercana
    /// </summary>
    private float CalculateMinMatching(List<Vector2Int> boxes)
    {
        float totalDistance = 0;
        var assignedGoals = new HashSet<Vector2Int>();

        foreach (var box in boxes)
        {
            float minDist = float.MaxValue;
            Vector2Int bestGoal = goals[0];

            foreach (var goal in goals)
            {
                if (!assignedGoals.Contains(goal))
                {
                    float dist = ManhattanDistance(box, goal);
                    if (dist < minDist)
                    {
                        minDist = dist;
                        bestGoal = goal;
                    }
                }
            }

            assignedGoals.Add(bestGoal);
            totalDistance += minDist;
        }

        return totalDistance;
    }

    /// <summary>
    /// Penaliza cajas que están bloqueadas por múltiples paredes/cajas
    /// </summary>
    private float CalculateBlockedBoxPenalty(List<Vector2Int> boxes)
    {
        float penalty = 0;

        foreach (var box in boxes)
        {
            // Si la caja ya está en meta, no penalizar
            if (goals.Contains(box))
                continue;

            int blocked = 0;
            foreach (var dir in directions)
            {
                var neighbor = box + dir;
                if (IsWall(neighbor) || boxes.Any(b => b == neighbor))
                    blocked++;
            }

            // Penalización progresiva según bloqueo
            if (blocked >= 3)
                penalty += 10; // Muy bloqueada
            else if (blocked == 2)
                penalty += 3;  // Moderadamente bloqueada
        }

        return penalty;
    }

    /// <summary>
    /// Verifica si una caja está en un deadlock (versión legacy, mejorada por DeadlockDetector)
    /// </summary>
    private bool IsDeadlock(Vector2Int boxPos, List<Vector2Int> otherBoxes)
    {
        // Si la caja ya está en una meta, no es deadlock
        if (goals.Contains(boxPos))
            return false;

        // Deadlock de esquina: caja en esquina sin meta
        bool topWall = IsWall(boxPos + new Vector2Int(0, -1));
        bool bottomWall = IsWall(boxPos + new Vector2Int(0, 1));
        bool leftWall = IsWall(boxPos + new Vector2Int(-1, 0));
        bool rightWall = IsWall(boxPos + new Vector2Int(1, 0));

        if ((topWall && leftWall) || (topWall && rightWall) ||
            (bottomWall && leftWall) || (bottomWall && rightWall))
            return true;

        // Deadlock de línea: caja contra pared sin metas en esa línea
        if (topWall || bottomWall)
        {
            bool hasGoalInRow = goals.Any(g => g.y == boxPos.y);
            if (!hasGoalInRow)
                return true;
        }

        if (leftWall || rightWall)
        {
            bool hasGoalInColumn = goals.Any(g => g.x == boxPos.x);
            if (!hasGoalInColumn)
                return true;
        }

        return false;
    }

    private bool IsWall(Vector2Int pos)
    {
        if (pos.x < 0 || pos.x >= width || pos.y < 0 || pos.y >= height)
            return true;
        return levelMap[pos.y, pos.x] == 1;
    }

    private bool IsWinState(GameState state)
    {
        return state.boxes.All(box => goals.Contains(box));
    }

    private float ManhattanDistance(Vector2Int a, Vector2Int b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }
}
