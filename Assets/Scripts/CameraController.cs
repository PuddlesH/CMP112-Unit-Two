using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    public PlayerInputActions PlayerControls;
    private InputAction look;
    public Transform playerPosition;
    public Vector2 lookDirection = Vector2.zero;
    float cameraXPosition;
    float cameraYPosition;
    public float cameraXSens;
    public float cameraYSens;

    private void Awake()
    {
        PlayerControls = new PlayerInputActions();
    }

    private void OnEnable()
    {
        look = PlayerControls.Player.Look;
        look.Enable();
    }

    private void OnDisable()
    {
        look.Disable();
    }

    private void Update()
    {
        lookDirection = look.ReadValue<Vector2>();
        cameraXPosition += lookDirection.x * Time.deltaTime * cameraXSens;
        cameraYPosition += lookDirection.y * Time.deltaTime * cameraYSens;
        cameraYPosition = Mathf.Clamp(cameraYPosition, -90, 90);
        transform.position = new Vector3(playerPosition.position.x, playerPosition.position.y+1, playerPosition.position.z);
    }

    private void LateUpdate()
    {
        transform.rotation = Quaternion.AngleAxis(cameraXPosition, new Vector3(0, 1, 0)) * Quaternion.AngleAxis(cameraYPosition, new Vector3(-1, 0, 0));
    }
}
