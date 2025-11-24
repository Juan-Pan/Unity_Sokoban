using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class SokobanSolver : MonoBehaviour
{
    // Representa un estado del juego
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
            var sortedBoxes = boxes.OrderBy(b => b.x).ThenBy(b => b.y).ToList();
            return $"{playerPos.x},{playerPos.y}|{string.Join(";", sortedBoxes.Select(b => $"{b.x},{b.y}"))}";
        }
    }

    private int[,] levelMap;
    private List<Vector2Int> goals;
    private int width, height;

    // Direcciones: arriba, derecha, abajo, izquierda
    private readonly Vector2Int[] directions = {
        new Vector2Int(0, -1), // Arriba (W)
        new Vector2Int(1, 0),  // Derecha (D)
        new Vector2Int(0, 1),  // Abajo (S)
        new Vector2Int(-1, 0)  // Izquierda (A)
    };

    public void Initialize(int[,] map, List<Vector2Int> goalPositions)
    {
        levelMap = map;
        goals = goalPositions;
        height = map.GetLength(0);
        width = map.GetLength(1);
    }

    // Resuelve el puzzle usando A* con heurística mejorada
    public List<Vector2Int> Solve(Vector2Int playerStart, List<Vector2Int> boxStart)
    {
        var openSet = new List<GameState>();
        var closedSet = new HashSet<string>();

        var initialState = new GameState(playerStart, boxStart);
        initialState.heuristic = CalculateHeuristic(initialState);
        openSet.Add(initialState);

        int iterations = 0;
        int maxIterations = 10000; // Límite de seguridad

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
                Debug.Log($"¡Solución encontrada! Pushes: {currentState.pushCount}, Movimientos: {currentState.path.Count}, Iteraciones: {iterations}");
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

        Debug.LogWarning($"No se encontró solución después de {iterations} iteraciones");
        return null;
    }

    // Intenta mover el jugador en una dirección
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

            // Verifica deadlock de la caja
            if (IsDeadlock(newBoxPos, state.boxes))
                return null;

            // Crea nuevo estado con la caja empujada
            var newState = state.Clone();
            newState.playerPos = newPlayerPos;
            newState.boxes[boxIndex] = newBoxPos;
            newState.path.Add(direction);
            newState.pushCount++;
            newState.heuristic = CalculateHeuristic(newState);

            return newState;
        }
        else
        {
            // No hay caja, solo mueve al jugador
            var newState = state.Clone();
            newState.playerPos = newPlayerPos;
            newState.path.Add(direction);
            newState.heuristic = CalculateHeuristic(newState);

            return newState;
        }
    }

    // Calcula la heurística (distancia total de cajas a metas más cercanas)
    private float CalculateHeuristic(GameState state)
    {
        float totalDistance = 0;
        var assignedGoals = new HashSet<Vector2Int>();

        // Asignación húngara simplificada: cada caja a su meta más cercana
        foreach (var box in state.boxes)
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

    // Detecta si una caja está en un deadlock (posición sin solución)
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
