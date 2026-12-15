using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    Rigidbody rb;
    public GameObject box;
    public JumpRaycastScript groundRaycast;
    public BoxSpawnRaycast boxRaycast;
    private RaycastHit boxRaycastInfo;
    private int boxesHeld = 3;
    private float coyoteTime = 0.15f;
    public Transform cameraAngle;
    public PlayerInputActions PlayerControls;
    private InputAction move;
    private InputAction jump;
    private InputAction fire;
    private InputAction aim;
    private bool isAiming;
    private bool canFire;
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
        boxRaycastInfo = boxRaycast.Raycast(cameraAngle);
        if (boxRaycastInfo.collider != null)
        {
            Debug.Log("HIT");
            canFire = true;
        }
        else
        {
            Debug.Log("MISS");
            canFire = false;
        }
    }


    private void Fire(InputAction.CallbackContext context)
    {
        if (canFire == true) 
        {
            if (boxRaycastInfo.collider.CompareTag("Box"))
            {
                Destroy(boxRaycastInfo.transform.gameObject);
                boxesHeld++;
            }
            else if (boxesHeld >0) {
                Instantiate(box, boxRaycastInfo.point, transform.rotation);
                boxesHeld--;
            }
        }
    }
    

    void Update()
    {
        isAiming = aim.ReadValue<float>() > 0;
        canFire = false;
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
