using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerController : MonoBehaviour {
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
    public AudioSource audioSource;
    public BoxSpawnRaycast boxRaycast;
    private RaycastHit boxRaycastInfo;
    private int boxesHeld = 0;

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



    private void Awake() {
        PlayerControls = new PlayerInputActions(); //allows usage of the new input system
    }


    private void OnEnable() { //connects inputAction variables up to specific inputs
        move = PlayerControls.Player.Move;
        move.Enable();

        jump = PlayerControls.Player.Jump;
        jump.Enable();
        jump.performed += Jump; //runs "Jump" function when jump key is pressed

        fire = PlayerControls.Player.Fire;
        fire.Enable();
        fire.performed += Fire; //runs "Fire" function when fire key is pressed

        aim = PlayerControls.Player.Aim;
        aim.Enable();
    }


    private void OnDisable() { //disables input actions at the end, for cleanup purposes
        move.Disable();
        jump.Disable();
        fire.Disable();
        aim.Disable();
    }


    void Start() {
        rb = GetComponent<Rigidbody>(); //create a reference to rigidbody component "rb"
        Cursor.lockState = CursorLockMode.Locked; //locks mouse to the center of the screen
    }


    bool CalculateCanJump() { //returns (as bool) whether the player can jump or not
        if (groundRaycast.RaycastAll() == true) { //runs raycast inb JumpRaycastScript
            coyoteTime = 0.15f; //sets coyote time to max if the player is on the ground
            return true;
        }
        else {
            coyoteTime -= Time.deltaTime; //decreasaes coyote time if the player is not on the ground
        }

        if (coyoteTime > 0) { //allows jump if the player has coyote time
            return true;
        }
        return false;
    }


    void Jump(InputAction.CallbackContext context) { //runs when the player presses the jump key
        if (CalculateCanJump() == true) { //checks if the player can jump
            rb.AddForce(new Vector3(0, jumpHeight, 0), ForceMode.Impulse);
        }
    }


    private void Aim() { //runs while the player is holding the aim key 
        if (ghostBoxInstance != null) {
            Destroy(ghostBoxInstance); //destroys any ghostBoxInstances that exist
        }
        ghostBoxInstance = Instantiate(ghostBox, boxRaycastInfo.point + boxRaycastInfo.normal, transform.rotation); //spawns ghost box wherever the player is aiming
 
        boxRaycastInfo = boxRaycast.Raycast(cameraAngle); //gets raycast info to wherever the player is aiming
        if (boxRaycastInfo.collider != null) { //if raycast hits something
            if(boxRaycastInfo.collider.CompareTag("Box")) { //if that thing is a box
                ghostBoxInstance.GetComponent<MeshRenderer>().material = ghostBoxPlacableMaterial;
                ghostBoxInstance.transform.position = boxRaycastInfo.collider.transform.position; //spawns ghost box on the location of the box being looked at
                ghostBoxInstance.transform.rotation = boxRaycastInfo.collider.transform.rotation;
            }
            else {
                ghostBoxInstance.transform.position = boxRaycastInfo.point + boxRaycastInfo.normal; //spawns ghost box at the location being looked at
                if (boxesHeld == 0) {
                    ghostBoxInstance.GetComponent<MeshRenderer>().material = ghostBoxUnplacableMaterial; //makes ghost box red if cant be placed
                }
                else {
                    ghostBoxInstance.GetComponent<MeshRenderer>().material = ghostBoxPlacableMaterial; //makes ghost box blue if can be placed
                }
            }
            canFire = true; //allow player to fire
        }
        else {
            Destroy(ghostBoxInstance); 
            canFire = false;  
        }
    }


    private void Fire(InputAction.CallbackContext context) { //triggers when fire key is pressed
        if (canFire == true) { //make sure player can fire
            audioSource.pitch = GetRandom(0.8f, 1.2f); //randomly pitch spawn/despawn sound effects
            if (boxRaycastInfo.collider.CompareTag("Box")) {
                audioSource.PlayOneShot(boxDestroySFX); 
                boxRaycastInfo.transform.position = Vector3.zero; //teleport box to world origin, where there is a platform to destroy it. This needs to be done because of oddities in how the "onCollisionExit" function works
                boxesHeld++;
            }
            else if (boxesHeld >0) {
                audioSource.PlayOneShot(boxSpawnSFX);
                Instantiate(box, boxRaycastInfo.point + boxRaycastInfo.normal, transform.rotation); //spawn box where the player is looking
                boxesHeld--;
            }
        }
    }


    private float GetRandom(float _lowerBound, float _upperBound) { //function to get a random number
        return Random.Range(_lowerBound, _upperBound);
    }


    void Update() {
        BoxUIScript.updateBoxCount(boxesHeld); //constantly update boxcount in UI
        isAiming = aim.ReadValue<float>() > 0; //constantly checks if the user is pressing the aim key
        canFire = false; //sets canFire to false constantly (as it is the default state)
        if(isAiming == true) {
            Aim(); //run Aim function
        }
        else if (ghostBoxInstance != null) {
            Destroy(ghostBoxInstance);
        }
        CalculateCanJump();
        moveDirection = move.ReadValue<Vector2>(); //gets input for player movement
    }

    private void FixedUpdate() {
        rb.linearVelocity = Quaternion.AngleAxis(cameraAngle.eulerAngles.y, Vector3.up) * new Vector3(moveDirection.x * moveSpeed, rb.linearVelocity.y, moveDirection.y * moveSpeed); //moves player depending on where the camera is looking
    }
}
