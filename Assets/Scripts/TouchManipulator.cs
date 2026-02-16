using UnityEngine;

public class TouchManipulation : MonoBehaviour
{
    [Header("Rotation Settings")]
    [SerializeField] private float rotationSpeed = 0.5f;
    
    [Header("Scale Settings")]
    [SerializeField] private float scaleSpeed = 0.005f;
    [SerializeField] private float minScale = 0.1f;
    [SerializeField] private float maxScale = 5f;
    
    [Header("Smooth Settings")]
    [SerializeField] private bool useSmoothRotation = true;
    [SerializeField] private float smoothRotationSpeed = 5f;
    
    private Vector2 previousTouchDelta;
    private float previousTouchDistance;
    private Vector3 initialScale;
    private Quaternion targetRotation;
    private bool isManipulating = false;
    
    void Start()
    {
        initialScale = transform.localScale;
        targetRotation = transform.rotation;
    }
    
    void Update()
    {
        HandleTouchInput();
        
        if (useSmoothRotation)
        {
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * smoothRotationSpeed);
        }
    }
    
    void HandleTouchInput()
    {
        if (Input.touchCount == 2)
        {
            Touch touch1 = Input.GetTouch(0);
            Touch touch2 = Input.GetTouch(1);
            
            // Check if we just started two-finger touch
            if (touch1.phase == TouchPhase.Began || touch2.phase == TouchPhase.Began)
            {
                isManipulating = true;
                previousTouchDistance = Vector2.Distance(touch1.position, touch2.position);
                previousTouchDelta = touch2.position - touch1.position;
            }
            
            if (isManipulating)
            {
                // Pinch to Scale
                HandlePinchToScale(touch1, touch2);
                
                // Two-finger rotation
                HandleTwoFingerRotation(touch1, touch2);
            }
        }
        else
        {
            if (isManipulating)
            {
                // Reset when fingers are lifted
                previousTouchDistance = 0f;
                previousTouchDelta = Vector2.zero;
                isManipulating = false;
            }
        }
    }
    
    void HandlePinchToScale(Touch touch1, Touch touch2)
    {
        float currentDistance = Vector2.Distance(touch1.position, touch2.position);
        
        if (previousTouchDistance > 0f)
        {
            float deltaDistance = currentDistance - previousTouchDistance;
            float scaleFactor = 1f + (deltaDistance * scaleSpeed);
            
            Vector3 newScale = transform.localScale * scaleFactor;
            
            // Clamp scale
            newScale.x = Mathf.Clamp(newScale.x, minScale, maxScale);
            newScale.y = Mathf.Clamp(newScale.y, minScale, maxScale);
            newScale.z = Mathf.Clamp(newScale.z, minScale, maxScale);
            
            transform.localScale = newScale;
        }
        
        previousTouchDistance = currentDistance;
    }
    
    void HandleTwoFingerRotation(Touch touch1, Touch touch2)
    {
        Vector2 currentDelta = touch2.position - touch1.position;
        
        if (previousTouchDelta != Vector2.zero)
        {
            // Calculate rotation angle
            float angle = Vector2.SignedAngle(previousTouchDelta, currentDelta);
            
            if (useSmoothRotation)
            {
                targetRotation *= Quaternion.Euler(0, angle * rotationSpeed, 0);
            }
            else
            {
                transform.Rotate(Vector3.up, angle * rotationSpeed, Space.World);
            }
        }
        
        previousTouchDelta = currentDelta;
    }
    
    public void ResetTransform()
    {
        transform.localScale = initialScale;
        transform.rotation = Quaternion.identity;
        targetRotation = Quaternion.identity;
    }
    
    public void ResetScale()
    {
        transform.localScale = initialScale;
    }
    
    public void ResetRotation()
    {
        transform.rotation = Quaternion.identity;
        targetRotation = Quaternion.identity;
    }
}