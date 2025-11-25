using UnityEngine;
using UnityEngine.InputSystem;

public class ManualRaycaster : MonoBehaviour
{
    // Ray ray;
    // float maxDistance = 100;
    public Transform centerPoint;
    public LayerMask layersToHit;
    public float distance;

    private LineRenderer lr;

    Vector3 startPoint;
    Vector3 endPoint;

    bool isUnlocked = false;
    Vector2 moveDirection;

    void Awake()
    {
        lr = GetComponent<LineRenderer>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lr.positionCount = 2;
        lr.startColor = Color.red;
        lr.endColor = Color.red;

        SetRayPosition();
    }

    // Update is called once per frame
    void Update()
    {
        if (isUnlocked)
        {
            SetRayPosition();
        }

        CheckForColliders();
    }

    void SetRayPosition()
    {
        startPoint = endPoint = centerPoint.position;
        startPoint.x -= distance/2;
        endPoint.x += distance/2;

        lr.SetPosition(0, startPoint);
        lr.SetPosition(1, endPoint);
    }

    void CheckForColliders(){
        // ray = new Ray(transform.position, transform.forward);
        

        if(Physics.Linecast(startPoint, endPoint, out RaycastHit hit, layersToHit)){
            Debug.Log(hit.collider.gameObject.name + " was hit");
            lr.startColor = Color.green;
            lr.endColor = Color.green;
        }
        else
        {
            lr.startColor = Color.red;
            lr.endColor = Color.red;
        }
    }

    public void UnlockRaycast(InputAction.CallbackContext context){
        if (context.started)
        {
            isUnlocked = true;
        }
        else
        {
            isUnlocked = false;
        }
    }

    public void MoveLineOnVertical(InputAction.CallbackContext context)
    {
        moveDirection = context.ReadValue<Vector2>().normalized;
        Debug.Log($"Move Input: {moveDirection}");
    }
}
