using UnityEditor.PackageManager;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public static Color NormalColor = new Color(1f, 0.63f, 0f, 1f); // Naranja (255/255, 160/255, 0/255, 255/255)
    public static Color HighlightColor = new Color(0f, 1f, 0.17f, 1f); // Verde (0/255, 255/255, 43/255, 255/255)
    public void Awake()
    {
        if(Instance == null)
        {
           
            DontDestroyOnLoad(gameObject);
            Instance = this;
        }
        else if(Instance != this)
        {
            Destroy(gameObject);
        }
    }
    public void CheckWinCondition()
    {
        var num = 0; ;
        var boxArray = GameObject.FindGameObjectsWithTag("Box");
        var golArray = GameObject.FindGameObjectsWithTag("Goal");
        foreach(var box in boxArray)
        {
            if(box.GetComponent<BoxController>().OnGoal)
            {
                num++;
            }
        }
        if (num == golArray.Length)
        {
            Debug.Log("¡GANASTE!");
        }
       
    }

}
