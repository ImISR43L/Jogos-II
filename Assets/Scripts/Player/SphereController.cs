using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SphereController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 10f;
    public float maxSpeed = 15f;
    public float JumpForce = 5f;
    
    [Header("Ground Check Settings")]
    public LayerMask groundLayer = ~0; // Everything by default
    public float groundCheckRadius = 0.5f;
    public Vector3 groundCheckOffset = Vector3.zero;
    
    [Header("Camera Settings")]
    public Transform cameraTransform;
    public Vector3 cameraOffset = new Vector3(0, 3, -5);
    public float mouseSensitivity = 100f;
    
    private Rigidbody rb;
    private Vector3 moveDirection;
    private float yaw = 0f;
    private float pitch = 0f;
    private Vector3 initialPosition;
    
    // Input variables
    private float horizontalInput = 0f;
    private float verticalInput = 0f;
    private bool jumpInput = false;
    
    // Ground check
    private bool isGrounded = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        initialPosition = this.transform.position;
        
        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;
            
        // Lock cursor to center of screen
        Cursor.lockState = CursorLockMode.Locked;
        
        // Initialize camera position
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        cameraTransform.position = transform.position + rotation * cameraOffset;
        cameraTransform.LookAt(transform.position + Vector3.up * 1.5f);
        
        // Set ground layer if not manually assigned
        if (groundLayer == 0)
        {
            groundLayer = LayerMask.GetMask("Default");
        }
    }

    void Update()
    {
        // Mouse look - stays in Update for responsiveness
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
        
        yaw += mouseX;
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, -30f, 60f);
        
        // Gather input in Update
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
        
        // Check jump input only if grounded
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            jumpInput = true;
        }
        
        // Update cursor lock on escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
        }
        else if (Input.GetMouseButtonDown(0))
        {
            Cursor.lockState = CursorLockMode.Locked;
        }
    }

    void FixedUpdate()
    {
        // Update ground check
        UpdateGroundCheck();
        
        // Calculate move direction based on current yaw
        Quaternion cameraRotation = Quaternion.Euler(0, yaw, 0);
        Vector3 currentMoveDirection = (cameraRotation * Vector3.forward * verticalInput + 
                                         cameraRotation * Vector3.right * horizontalInput).normalized;
        
        // Apply movement to rigidbody in FixedUpdate
        if (currentMoveDirection.magnitude > 0.1f && isGrounded)
        {
            rb.AddForce(currentMoveDirection * moveSpeed);
            
            // Limit velocity
            if (rb.velocity.magnitude > maxSpeed)
            {
                rb.velocity = rb.velocity.normalized * maxSpeed;
            }
        }
        
        // Handle jump in FixedUpdate
        if (jumpInput)
        {
            // Apply jump force
            rb.AddForce(Vector3.up * JumpForce, ForceMode.Impulse);
            jumpInput = false; // Reset jump flag
        }
    }
    
    void UpdateGroundCheck()
    {
        // Calculate the sphere's bottom position for ground check
        Vector3 checkPosition = transform.position + groundCheckOffset;
        
        // Perform sphere cast to check if touching ground
        isGrounded = Physics.CheckSphere(checkPosition, groundCheckRadius, groundLayer);
        
        // Optional: Debug visualization (only in editor)
        #if UNITY_EDITOR
        if (isGrounded)
        {
            Debug.DrawRay(checkPosition, Vector3.down * groundCheckRadius, Color.green);
        }
        else
        {
            Debug.DrawRay(checkPosition, Vector3.down * groundCheckRadius, Color.red);
        }
        #endif
    }

    void LateUpdate()
    {
        // Direct camera positioning (no smoothing to avoid jitter)
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 desiredPosition = transform.position + rotation * cameraOffset;
        
        cameraTransform.position = desiredPosition;
        cameraTransform.LookAt(transform.position + Vector3.up * 1.5f);
    }

    public void Reset()
    {
        rb.velocity = Vector3.zero;
        this.transform.position = initialPosition;
    }
    
    // Optional: Visualize ground check in editor
    void OnDrawGizmosSelected()
    {
        // Draw ground check sphere in editor for easy adjustment
        Vector3 checkPosition = transform.position + groundCheckOffset;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(checkPosition, groundCheckRadius);
    }
    
    // Public property to check if grounded (can be used by other scripts)
    public bool IsGrounded
    {
        get { return isGrounded; }
    }
}