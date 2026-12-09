using System.Collections;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBehaviour : MonoBehaviour
{
    // Movement settings
    public float moveSpeed = 5f; // Walking speed
    public float gravity = -9.81f; // Gravity force
    public float rotationSpeed = 90f; // Rotation speed in degrees per second

    public float jumpForce = 2.0f;
    public CharacterController controller; // Reference to CharacterController component

    private Vector3 velocity; // Tracks falling velocity (for gravity)
    private PlayerControls controls; // Input Actions class
    private Vector2 moveInput; // WASD input

    private Vector2 lookInput;

    private float jumpTime = 0f;
    public CheckpointManager checkpointManager;
    void Awake()
    {
        // Initialize Input Actions (only need Move action)
        controls = new PlayerControls();
        controls.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        controls.Player.Move.canceled += ctx => moveInput = Vector2.zero;

        controls.Player.Look.performed += ctx => lookInput = ctx.ReadValue<Vector2>();
        controls.Player.Look.canceled += ctx => lookInput = Vector2.zero;

        //Add Checkpoint Manager
        checkpointManager = GameObject.Find("CheckpointManager").GetComponent<CheckpointManager>();
    }

    void Start()
    {
        // Ensure CharacterController is assigned
        if (controller == null)
            controller = GetComponent<CharacterController>();

        // Check if CharacterController is still missing
        if (controller == null)
        {
            Debug.LogError("CharacterController is missing on " + gameObject.name);
            enabled = false;
            return;
        }
        Cursor.visible = false;
    }

    void OnEnable()
    {
        controls.Player.Enable();
    }

    void OnDisable()
    {
        controls.Player.Disable();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }

        if (controller == null) return;

        /*
         // --- Rotation (Left/Right) ---
        float rotationInput = moveInput.x; // A/D input (-1 for A, 1 for D)
        float rotationAmount = rotationInput * rotationSpeed * Time.deltaTime;
        transform.Rotate(Vector3.up * rotationAmount);
         */
        

        // --- Movement (Up/Down) ---
        Vector3 move = transform.forward * moveInput.y;
        controller.Move(move * moveSpeed * Time.deltaTime);

        // --- Movement (Up/Down) ---
        Vector3 moveLR = transform.right * moveInput.x;
        controller.Move(moveLR * moveSpeed * Time.deltaTime);

        // --- Movement (Jump) ---
        Vector3 moveJump = new Vector3(0.0f, 10f, 0.0f);
        if (jumpTime > 0f) {
            jumpTime -= Time.deltaTime;
            //Debug.Log(jumpTime + "" + (jumpTime<=0f));
        }
        if (controls.Player.Jump.WasPressedThisFrame() && jumpTime <= 0f)
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
            jumpTime = 1.5f;
        }

        // --- Gravity ---
        if (!controller.isGrounded)
        {
            velocity.y += gravity * Time.deltaTime;
        }
        else
        {
            velocity.y = -2f; // Small downward force to stay grounded
        }
        controller.Move(velocity * Time.deltaTime);

        // -- Look Rotation --
        transform.localRotation = Quaternion.Euler(-lookInput.y/2, lookInput.x / 2, 0f);

        if (controls.Player.Respawn.WasPressedThisFrame()) {
            Vector3 respawnPos = checkpointManager.getBestCheckpointPosition();
            controller.enabled = false;
            Debug.Log("RespawnPos = " + respawnPos );
            controller.transform.position = respawnPos;
            controller.enabled = true;
        }
        
        }



}