using UnityEngine;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Solver simple de Sokoban usando BFS (más simple que A*)
/// </summary>
public class SokobanSolver : MonoBehaviour
{
    // Configuración
    public float maxTime = 20f;
    public int maxStates = 30000;
    
    // Datos del nivel
    private int[,] map;
    private List<Vector2Int> goals;
    private int w, h;
    
    // Direcciones
    private static readonly Vector2Int[] dirs = {
        Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left
    };

    public void Init(int[,] levelMap, List<Vector2Int> goalPositions)
    {
        map = levelMap;
        goals = goalPositions;
        h = map.GetLength(0);
        w = map.GetLength(1);
    }

    public List<Vector2Int> Solve(Vector2Int playerStart, List<Vector2Int> boxesStart)
    {
        var startTime = Time.realtimeSinceStartup;
        var queue = new Queue<State>();
        var visited = new HashSet<string>();
        
        var initial = new State(playerStart, boxesStart, new List<Vector2Int>());
        queue.Enqueue(initial);
        visited.Add(initial.Hash());

        int iterations = 0;

        while (queue.Count > 0)
        {
            iterations++;
            
            if (iterations > maxStates || Time.realtimeSinceStartup - startTime > maxTime)
            {
                Debug.LogWarning($"Timeout: {iterations} estados");
                return null;
            }

            var current = queue.Dequeue();

            // ¿Ganó?
            if (IsWin(current.boxes))
            {
                Debug.Log($"? Solución: {current.moves.Count} movimientos, {iterations} estados");
                return current.moves;
            }

            // Probar cada dirección
            foreach (var dir in dirs)
            {
                var next = TryMove(current, dir);
                if (next != null)
                {
                    string hash = next.Hash();
                    if (!visited.Contains(hash))
                    {
                        visited.Add(hash);
                        queue.Enqueue(next);
                    }
                }
            }
        }

        Debug.LogWarning("Sin solución");
        return null;
    }

    private State TryMove(State state, Vector2Int dir)
    {
        Vector2Int newPlayer = state.player + dir;

        // ¿Pared?
        if (IsWall(newPlayer)) return null;

        // ¿Caja?
        int boxIdx = state.boxes.FindIndex(b => b == newPlayer);
        
        if (boxIdx >= 0)
        {
            // Empujar caja
            Vector2Int newBox = newPlayer + dir;
            
            if (IsWall(newBox) || state.boxes.Any(b => b == newBox))
                return null;
            
            // Deadlock simple: caja en esquina sin meta
            if (!goals.Contains(newBox) && IsCorner(newBox))
                return null;

            var newBoxes = new List<Vector2Int>(state.boxes);
            newBoxes[boxIdx] = newBox;
            
            var newMoves = new List<Vector2Int>(state.moves) { dir };
            return new State(newPlayer, newBoxes, newMoves);
        }
        else
        {
            // Solo mover jugador
            var newMoves = new List<Vector2Int>(state.moves) { dir };
            return new State(newPlayer, state.boxes, newMoves);
        }
    }

    private bool IsWall(Vector2Int p)
    {
        if (p.x < 0 || p.x >= w || p.y < 0 || p.y >= h) return true;
        return map[p.y, p.x] == 1;
    }

    private bool IsCorner(Vector2Int p)
    {
        bool u = IsWall(p + Vector2Int.up);
        bool d = IsWall(p + Vector2Int.down);
        bool l = IsWall(p + Vector2Int.left);
        bool r = IsWall(p + Vector2Int.right);
        return (u && l) || (u && r) || (d && l) || (d && r);
    }

    private bool IsWin(List<Vector2Int> boxes)
    {
        return boxes.All(b => goals.Contains(b));
    }

    // Estado del juego
    private class State
    {
        public Vector2Int player;
        public List<Vector2Int> boxes;
        public List<Vector2Int> moves;

        public State(Vector2Int p, List<Vector2Int> b, List<Vector2Int> m)
        {
            player = p;
            boxes = new List<Vector2Int>(b);
            moves = new List<Vector2Int>(m);
        }

        public string Hash()
        {
            var sorted = boxes.OrderBy(b => b.y * 1000 + b.x);
            return $"{player.x},{player.y}|{string.Join(";", sorted.Select(b => $"{b.x},{b.y}"))}";
        }
    }
}
