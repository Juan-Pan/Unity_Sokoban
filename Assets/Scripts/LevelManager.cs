using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Gestiona niveles de Sokoban desde archivo
/// </summary>
public class LevelManager : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject wallPrefab;
    public GameObject playerPrefab;
    public GameObject boxPrefab;
    public GameObject goalPrefab;
    public GameObject floorPrefab;
    
    [Header("Configuración")]
    public float cellSize = 1f;
    
    [Header("Archivo")]
    public TextAsset levelFileAsset;
    
    private List<LevelTemplate> levels = new List<LevelTemplate>();
    private int currentIndex = 0;
    private LevelData current;
    private List<GameObject> objects = new List<GameObject>();

    private void Awake()
    {
        if (levelFileAsset == null)
        {
            Debug.LogError("No hay archivo asignado");
            return;
        }

        levels = SokobanLevelParser.ParseFile(levelFileAsset);
        Debug.Log($"Cargados {levels.Count} niveles");
    }

    private void Start()
    {
        if (levels.Count > 0)
            LoadLevel(0);
    }

    public void LoadLevel(int index)
    {
        if (index < 0 || index >= levels.Count)
        {
            Debug.LogError($"Índice inválido: {index}");
            return;
        }

        currentIndex = index;
        current = levels[index].Parse();

        if (current == null)
        {
            Debug.LogError("Error parseando nivel");
            return;
        }

        Instantiate();
        CenterCamera();
        
        Debug.Log($"Nivel {index + 1}/{levels.Count}: {current.name}");
    }

    public void LoadNextLevel() => LoadLevel((currentIndex + 1) % levels.Count);
    public void LoadPreviousLevel() => LoadLevel(currentIndex > 0 ? currentIndex - 1 : levels.Count - 1);
    public void ReloadCurrentLevel() => LoadLevel(currentIndex);

    private void Instantiate()
    {
        Clear();

        // Paredes y suelo
        for (int y = 0; y < current.height; y++)
        {
            for (int x = 0; x < current.width; x++)
            {
                Vector3 pos = new Vector3(x * cellSize, 0, -y * cellSize);
                
                if (floorPrefab != null && current.grid[y, x] != 1)
                    objects.Add(UnityEngine.Object.Instantiate(floorPrefab, pos, Quaternion.identity));

                if (current.grid[y, x] == 1)
                    objects.Add(UnityEngine.Object.Instantiate(wallPrefab, pos, Quaternion.identity));
            }
        }

        // Metas
        foreach (var g in current.goals)
        {
            Vector3 pos = new Vector3(g.x * cellSize, 0, -g.y * cellSize);
            objects.Add(UnityEngine.Object.Instantiate(goalPrefab, pos, Quaternion.identity));
        }

        // Cajas
        foreach (var b in current.boxes)
        {
            Vector3 pos = new Vector3(b.x * cellSize, 0, -b.y * cellSize);
            objects.Add(UnityEngine.Object.Instantiate(boxPrefab, pos, Quaternion.identity));
        }

        // Jugador
        Vector3 pPos = new Vector3(current.player.x * cellSize, 0, -current.player.y * cellSize);
        objects.Add(UnityEngine.Object.Instantiate(playerPrefab, pPos, Quaternion.identity));
    }

    private void Clear()
    {
        foreach (var obj in objects)
            if (obj != null) Destroy(obj);
        objects.Clear();
    }

    private void CenterCamera()
    {
        if (current == null || Camera.main == null) return;

        Vector3 center = new Vector3(
            (current.width - 1) * cellSize / 2f, 
            0, 
            -(current.height - 1) * cellSize / 2f);
        
        float maxDim = Mathf.Max(current.width, current.height);
        float height = Mathf.Max(10f, maxDim * 0.8f);
        
        Camera.main.transform.position = center + new Vector3(0, height, 0);
        Camera.main.transform.LookAt(center);
    }

    // Getters
    public LevelData GetCurrentLevel() => current;
    public int[,] GetCurrentLevelData() => current?.grid;
    public List<Vector2Int> GetGoalPositions() => current?.goals;
    public Vector2Int GetPlayerStartPosition() => current?.player ?? Vector2Int.zero;
    public List<Vector2Int> GetBoxStartPositions() => current?.boxes;
    public int GetCurrentLevelIndex() => currentIndex;
    public int GetTotalLevelCount() => levels.Count;
    public string GetCurrentLevelName() => current?.name ?? "Unknown";
}
