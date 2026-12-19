using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;


public class PlayerController : MonoBehaviour
{
    //ghost box variables
    public GameObject ghostBox;
    private GameObject ghostBoxInstance;
    public Material ghostBoxPlacableMaterial;
    public Material ghostBoxUnplacableMaterial;

    //regular box variables
    public BoxUIScript BoxUIScript;
    public GameObject box;
    public AudioClip boxSpawnSFX;
    public AudioClip boxDestroySFX;
    public BoxSpawnRaycast boxRaycast;
    private RaycastHit boxRaycastInfo;
    private int boxesHeld = 3;

    //player movement variables
    Rigidbody rb;
    public JumpRaycastScript groundRaycast;
    private float coyoteTime = 0.15f;
    Vector2 moveDirection = Vector2.zero;
    public float moveSpeed = 5;
    public float jumpHeight = 5;

    //camera variables
    public Transform cameraAngle;

    //input system variables
    public PlayerInputActions PlayerControls;
    private InputAction move;
    private InputAction jump;
    private InputAction fire;
    private InputAction aim;
    private bool canFire;
    private bool isAiming;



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
        if (ghostBoxInstance != null) {
            Destroy(ghostBoxInstance);
        }
        ghostBoxInstance = Instantiate(ghostBox, boxRaycastInfo.point + boxRaycastInfo.normal, transform.rotation);
 
        boxRaycastInfo = boxRaycast.Raycast(cameraAngle);
        if (boxRaycastInfo.collider != null)
        {
            if(boxRaycastInfo.collider.CompareTag("Box"))
            {
                ghostBoxInstance.GetComponent<MeshRenderer>().material = ghostBoxPlacableMaterial;
                ghostBoxInstance.transform.position = boxRaycastInfo.collider.transform.position;
                ghostBoxInstance.transform.rotation = boxRaycastInfo.collider.transform.rotation;
            }
            else
            {
                ghostBoxInstance.transform.position = boxRaycastInfo.point + boxRaycastInfo.normal;
                if (boxesHeld == 0)
                {
                    ghostBoxInstance.GetComponent<MeshRenderer>().material = ghostBoxUnplacableMaterial;
                }
                else
                {
                    ghostBoxInstance.GetComponent<MeshRenderer>().material = ghostBoxPlacableMaterial;
                }
            }
            Debug.Log("HIT");
            canFire = true;
        }
        else
        {
            Destroy(ghostBoxInstance);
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
                AudioSource.PlayClipAtPoint(boxDestroySFX, transform.position);
                Destroy(boxRaycastInfo.transform.gameObject);
                boxesHeld++;
            }
            else if (boxesHeld >0) {
                AudioSource.PlayClipAtPoint(boxSpawnSFX, transform.position);
                Instantiate(box, boxRaycastInfo.point + boxRaycastInfo.normal, transform.rotation);
                boxesHeld--;
            }
        }
    }
    

    void Update()
    {
        BoxUIScript.updateBoxCount(boxesHeld);
        isAiming = aim.ReadValue<float>() > 0;
        canFire = false;
        if(isAiming == true)
        {
            Aim();
        }
        else if (ghostBoxInstance != null)
        {
            Destroy(ghostBoxInstance);
        }
            CalculateCanJump();
        moveDirection = move.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = Quaternion.AngleAxis(cameraAngle.eulerAngles.y, Vector3.up) * new Vector3(moveDirection.x * moveSpeed, rb.linearVelocity.y, moveDirection.y * moveSpeed);
    }
}
