using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 2f;
    public float jumpForce = 5f;
    
    [Header("Camera Settings")]
    public Camera playerCamera;
    public float lookSensitivity = 2f;
    public float maxLookAngle = 80f;
    
    private Rigidbody rb;
    private float verticalRotation = 0f;
    private bool isGrounded = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }
        
        // Apply customization if available
        ApplyCustomization();
        
        // Lock and hide cursor for first person control
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    
    void ApplyCustomization()
    {
        // Check if we have customization data
        if (CharacterCustomization.HasCustomization)
        {
            // Apply scale
            transform.localScale = Vector3.one * CharacterCustomization.SelectedScale;
            
            // Apply color to all renderers
            Renderer[] renderers = GetComponentsInChildren<Renderer>();
            foreach (Renderer rend in renderers)
            {
                rend.material.color = CharacterCustomization.SelectedColor;
            }
            
            Debug.Log("Applied customization - Scale: " + CharacterCustomization.SelectedScale + 
                      ", Color: " + CharacterCustomization.SelectedColor);
        }
        else if (PlayerPrefs.HasKey("PlayerScale"))
        {
            // Load from PlayerPrefs (if game was restarted)
            float scale = PlayerPrefs.GetFloat("PlayerScale", 1f);
            float r = PlayerPrefs.GetFloat("PlayerColorR", 1f);
            float g = PlayerPrefs.GetFloat("PlayerColorG", 1f);
            float b = PlayerPrefs.GetFloat("PlayerColorB", 1f);
            Color color = new Color(r, g, b);
            
            transform.localScale = Vector3.one * scale;
            
            Renderer[] renderers = GetComponentsInChildren<Renderer>();
            foreach (Renderer rend in renderers)
            {
                rend.material.color = color;
            }
            
            Debug.Log("Loaded customization from PlayerPrefs");
        }
    }

    void Update()
    {
        HandleLook();
        HandleMovement();
        HandleJump();
        
        // Press Escape to unlock cursor
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void HandleLook()
    {
        // Mouse look - horizontal rotation (body)
        float mouseX = Input.GetAxis("Mouse X") * lookSensitivity;
        transform.Rotate(Vector3.up * mouseX);
        
        // Mouse look - vertical rotation (camera)
        float mouseY = Input.GetAxis("Mouse Y") * lookSensitivity;
        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -maxLookAngle, maxLookAngle);
        
        if (playerCamera != null)
        {
            playerCamera.transform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
        }
    }

    void HandleMovement()
    {
        // Get input
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        
        // Calculate movement direction relative to player
        Vector3 movement = transform.right * horizontal + transform.forward * vertical;
        movement.Normalize();
        
        // Apply movement
        Vector3 newPosition = rb.position + movement * moveSpeed * Time.deltaTime;
        rb.MovePosition(newPosition);
    }

    void HandleJump()
    {
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        // Simple ground check
        if (collision.contacts.Length > 0)
        {
            float dot = Vector3.Dot(collision.contacts[0].normal, Vector3.up);
            if (dot > 0.5f)
            {
                isGrounded = true;
            }
        }
    }
}
