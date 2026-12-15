using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    Rigidbody rb;
    public JumpRaycastScript groundRaycast;
    public BoxSpawnRaycast boxRaycast;
    private RaycastHit boxRaycastInfo;
    private float coyoteTime = 0.15f;
    public Transform cameraAngle;
    public PlayerInputActions PlayerControls;
    private InputAction move;
    private InputAction jump;
    private InputAction fire;
    private InputAction aim;
    private bool isAiming;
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

        aim = PlayerControls.Player.Aim;
        aim.Enable();
    }


    private void OnDisable()
    {
        move.Disable();
        jump.Disable();
        fire.Disable();
        aim.Disable();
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
            rb.AddForce(new Vector3(0, jumpHeight, 0), ForceMode.Impulse);
        }
    }


    private void Aim()
    {
        Debug.Log("AIMING");
        boxRaycastInfo = boxRaycast.Raycast(cameraAngle);
        if (boxRaycastInfo.collider != null)
        {
            
        }
        else
        {
            
        }
    }


    private void Fire(InputAction.CallbackContext context)
    {
        boxRaycastInfo = boxRaycast.Raycast(cameraAngle);
        if (boxRaycastInfo.collider != null)
        {
            Debug.Log("Object hit: " + boxRaycastInfo.collider);
            Debug.Log("Object Distance: " + boxRaycastInfo.distance);
        }
        else
        {
           Debug.Log("No object hit");
        }
    }
    

    void Update()
    {
        isAiming = aim.ReadValue<float>() > 0;
        if(isAiming == true)
        {
            Aim();
        }
        CalculateCanJump();
        moveDirection = move.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = Quaternion.AngleAxis(cameraAngle.eulerAngles.y, Vector3.up) * new Vector3(moveDirection.x * moveSpeed, rb.linearVelocity.y, moveDirection.y * moveSpeed);
    }
}
