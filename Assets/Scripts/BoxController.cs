using System.Collections;
using UnityEngine;

public class BoxController : MonoBehaviour
{
    public LayerMask blockingLayer; // capa que bloquea el movimiento
    public bool OnGoal => goalCount > 0;

    private Material boxMaterial;
    private bool ismoving = false; // indica si la caja se está moviendo

    private int goalCount = 0;
    
    private void Start()
    {
        // Obtener el material del Renderer
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            boxMaterial = renderer.material;
        }
        else
        {
            Debug.LogError($"BoxController en '{gameObject.name}': No se encontró componente Renderer");
        }
    }

    public bool TryToPushBox(Vector3 direction, float moveSpeed)
    {
        if(ismoving) return false;
        var targetPosition = transform.position + direction;

        if (!Physics.Raycast(transform.position, direction, out RaycastHit hit, 1f, blockingLayer))
        {
            StartCoroutine(MoveToPosition(targetPosition, moveSpeed));
            return true;
        }

        return false;
    }
    
    private IEnumerator MoveToPosition(Vector3 target, float moveSpeed)
    {
        ismoving = true;
        while (Vector3.Distance(transform.position, target) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
            yield return null;
        }
        transform.position = target;
        ismoving = false;
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Goal"))
        {
            // Cambiar color del material si existe
            if (boxMaterial != null)
            {
                boxMaterial.color = GameManager.HighlightColor;
            }
            
            goalCount++;
            
            // Verificar que GameManager.Instance existe antes de usarlo
            if (GameManager.Instance != null)
            {
                GameManager.Instance.CheckWinCondition();
            }
            else
            {
                Debug.LogWarning($"BoxController en '{gameObject.name}': GameManager.Instance es null. Asegúrate de que GameManager esté en la escena.");
            }
        }
    }
    
    private void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Goal"))
        {
            goalCount--;
            
            if(goalCount <= 0)
            {
                goalCount = 0;
                
                // Cambiar color del material si existe
                if (boxMaterial != null)
                {
                    boxMaterial.color = GameManager.NormalColor;
                }
            }
            else
            {
                // Cambiar color del material si existe
                if (boxMaterial != null)
                {
                    boxMaterial.color = GameManager.HighlightColor;
                }
            }
        }
    }
}
