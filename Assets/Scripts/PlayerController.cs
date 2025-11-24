using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public LayerMask blockingLayer; // capa que bloquea el movimiento
    public float moveSpeed = 5f;
    private bool ismoving = false; // indica si el jugador se está moviendo
    private SokobanUI uiController;
    
    void Start()
    {
        uiController = FindObjectOfType<SokobanUI>();
    }
    
    void Update()
    {
        if(ismoving) return;
        
        var movement = Vector3.zero;
        
        if (Input.GetKey(KeyCode.W)) movement = Vector3.forward;
        if(Input.GetKey(KeyCode.S)) movement = Vector3.back;
        if(Input.GetKey(KeyCode.A)) movement = Vector3.left;
        if(Input.GetKey(KeyCode.D)) movement = Vector3.right;

        if(movement != Vector3.zero)
        {
            tryTomMove(movement);
        }
    }
    
    private void tryTomMove (Vector3 direction)
    {
        var targetPosition = transform.position + direction;

        if (!Physics.Raycast(transform.position, direction, out RaycastHit hit, 1f, blockingLayer))
        {
            StartCoroutine(MoveToPosition(targetPosition, false));
        }
        else if (hit.collider.CompareTag("Box"))
        {
            var box = hit.collider.GetComponent<BoxController>();
            if(box != null && box.TryToPushBox(direction, moveSpeed))
            {
               StartCoroutine(MoveToPosition(targetPosition, true));
            }
        }
    }
    
    private IEnumerator MoveToPosition(Vector3 target, bool isPush)
    {
        ismoving = true;
        while(Vector3.Distance(transform.position, target) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
            yield return null;
        }
        transform.position = target;
        ismoving = false;
        
        // Actualiza contadores en UI
        if (uiController != null)
        {
            uiController.IncrementMoves();
            if (isPush)
            {
                uiController.IncrementPushes();
            }
        }
    }
}


