using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [SerializeField] private float distance = 4f;
    [SerializeField] private float sensitivity = 0.2f;
    [SerializeField, Range(0f, 89f)] private float minPitch = 5f;
    [SerializeField, Range(0f, 89f)] private float maxPitch = 80f;
    [SerializeField] private InputActionReference lookAction;
    
    [HideInInspector] public Transform target;
    private float yaw = 90f;
    private float pitch = 25f;
    
    private void OnEnable()
    {
        if (lookAction != null)
            lookAction.action.Enable();
    }
    
    private void OnDisable()
    {
        if (lookAction != null)
            lookAction.action.Disable();
    }
    
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void LateUpdate()
    {
        if (target == null || lookAction == null) return;
        
        Vector2 lookInput = lookAction.action.ReadValue<Vector2>();
        
        yaw += lookInput.x * sensitivity;
        pitch -= lookInput.y * sensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 offset = rotation * new Vector3(0f, 0f, -distance);
        
        transform.position = target.position + offset;
        transform.rotation = rotation;
    }
    
    private void OnValidate()
    {
        minPitch = Mathf.Clamp(minPitch, 0f, 89f);
        maxPitch = Mathf.Clamp(maxPitch, minPitch, 89f);
    }
}