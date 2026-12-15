using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    Rigidbody rb;
    public JumpRaycastScript groundRaycast;
    private float coyoteTime = 0.15f;
    public Transform cameraAngle;
    public PlayerInputActions PlayerControls;
    private InputAction move;
    private InputAction jump;
    private InputAction fire;
    Vector2 moveDirection = Vector2.zero;
    public float moveSpeed = 5;
    public float jumpHeight = 5;



    private void Awake()
    {
        PlayerControls = new PlayerInputActions();
    }


    private void OnEnable()
    {
        move = PlayerControls.Player.Move;
        move.Enable();

        jump = PlayerControls.Player.Jump;
        jump.Enable();
        jump.performed += Jump;

        fire = PlayerControls.Player.Fire;
        fire.Enable();
        fire.performed += Fire;
    }


    private void OnDisable()
    {
        move.Disable();
        jump.Disable();
        fire.Disable();
    }


    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
    }


    bool CalculateCanJump()
    {
        if (groundRaycast.RaycastAll() == true)
        {
            coyoteTime = 0.15f;
            return true;
        }
        else
        {
            coyoteTime -= Time.deltaTime;
        }

        if (coyoteTime > 0)
        {
            return true;
        }
        return false;
    }


    void Jump(InputAction.CallbackContext context) {
        if (CalculateCanJump() == true) {
            Debug.Log("We jumped");
            rb.AddForce(new Vector3(0, jumpHeight, 0), ForceMode.Impulse);
        }
        else {
            Debug.Log("Cannot jump");
        }
    }


    private void Fire(InputAction.CallbackContext context)
    {
        Debug.Log("We fired");
    }
    

    void Update()
    {
        CalculateCanJump();
        moveDirection = move.ReadValue<Vector2>();
        Debug.Log("Coyote Time: " + coyoteTime);
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = Quaternion.AngleAxis(cameraAngle.eulerAngles.y, Vector3.up) * new Vector3(moveDirection.x * moveSpeed, rb.linearVelocity.y, moveDirection.y * moveSpeed);
    }
}
