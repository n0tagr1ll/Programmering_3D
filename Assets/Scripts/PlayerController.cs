using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float rotationSpeed = 10f;

    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Transform cameraTarget;
    [SerializeField] private float cameraDistance = 5f;
    [SerializeField] private float cameraSmoothTime = 0.02f;
    [SerializeField] private float mouseSensitivity = 0.15f;
    [SerializeField] private float cameraMin = -30f;
    [SerializeField] private float cameraMax = 70f;

    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float fallMultiplier = 2.5f;
    [SerializeField] private float ascendMultiplier = 2f;

    [SerializeField] private Transform groundCheck;
    [SerializeField] private float goundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    private PlayerInputController playerInputController;
    private Rigidbody rb;
    private float cameraRotationx = 20f;
    private float cameraRotationy;

    private Vector3 cameraVelocity;


    private bool isGrounded;

    private void Awake()
    {
        playerInputController = GetComponent<PlayerInputController>();
        rb = GetComponent<Rigidbody>();

        rb.freezeRotation = true;

        cameraRotationy = transform.eulerAngles.y;
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        HandleJump();
        RotateCamera();
       
    }

    private void FixedUpdate()
    {
        MovePlayer();
        ApplyJumpPhysics();
        CheckGround();
    }

    private void LateUpdate()
    {
        FollowCamera();
    }

    private void MovePlayer()
    {
        Vector2 input = playerInputController.MovementInputVector;

        Quaternion cameraRotation = Quaternion.Euler(
            0f,
            cameraRotationy,
            0f
            );

        //Get camera direction
        Vector3 Forward = cameraRotation * Vector3.forward;
        Vector3 right = cameraRotation * Vector3.right;

        Vector3 movement = (Forward * input.y + right * input.x).normalized;

        Vector3 velocity = rb.linearVelocity;

         velocity.x = movement.x * speed;
         velocity.z = movement.z * speed;

         rb.linearVelocity = velocity;

        if (movement.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);
            rb.MoveRotation( Quaternion.Slerp(
                rb.rotation, 
                targetRotation, 
                rotationSpeed * Time.fixedDeltaTime
                )
                );
        }
    }

    private void HandleJump()
    {
        if (playerInputController.JumpPressed && isGrounded)
        {
            rb.linearVelocity = new Vector3(
                rb.linearVelocity.x, 
                jumpForce, 
                rb.linearVelocity.z
                );
        }

        playerInputController.ConsumeJumpInput();
    }

    private void CheckGround()
    {
        isGrounded = Physics.CheckSphere(
            groundCheck.position, 
            goundCheckRadius, 
            groundLayer);
    }

    private void ApplyJumpPhysics()
    {
        if (rb.linearVelocity.y < 0f)
        {
            rb.linearVelocity += Vector3.up * Physics.gravity.y * (fallMultiplier - 1f) * Time.fixedDeltaTime;
        }
        else if (rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity += Vector3.up * Physics.gravity.y * (ascendMultiplier - 1f) * Time.fixedDeltaTime;
        }
    }

    private void FollowCamera()
    {
        Quaternion cameraRotation = Quaternion.Euler(
            cameraRotationx,
            cameraRotationy,
            0f
            );

        Vector3 targetPosition = cameraTarget.position;

        Vector3 cameraOffset = cameraRotation * new Vector3(
            0f,
            0f,
            -cameraDistance
            );

        Vector3 desiredPosition = targetPosition + cameraOffset;

        cameraTransform.position = Vector3.SmoothDamp(
            cameraTransform.position, 
            desiredPosition, 
            ref cameraVelocity,
            cameraSmoothTime
            );

        cameraTransform.rotation = cameraRotation;
    }

    private void RotateCamera()
    {
        Vector2 lookInput = playerInputController.ConsumeLookInput();

        cameraRotationy += lookInput.x * mouseSensitivity;

        cameraRotationx -= lookInput.y * mouseSensitivity;

        cameraRotationx = Mathf.Clamp(
            cameraRotationx,
            cameraMin,
            cameraMax
            );
    }
}

