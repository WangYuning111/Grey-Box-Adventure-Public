using UnityEngine;

public class DraggableDoor : MonoBehaviour
{
    [Header("Door Settings")]
    public float openAngle = 90f;
    public float closeAngle = 0f;
    public float rotationSpeed = 100f;
    public bool isOpen = false;
    
    [Header("Interaction Settings")]
    public Color hoverColor = Color.cyan;
    public Vector3 hoverScale = new Vector3(1.05f, 1.05f, 1.05f);
    
    [Header("Audio")]
    public AudioClip openSound;
    public AudioClip closeSound;
    
    private Color originalColor;
    private Vector3 originalScale;
    private Renderer doorRenderer;
    private AudioSource audioSource;
    private bool isDragging = false;
    private float currentAngle = 0f;
    private Camera mainCamera;
    
    void Start()
    {
        doorRenderer = GetComponent<Renderer>();
        if (doorRenderer != null)
        {
            originalColor = doorRenderer.material.color;
        }
        originalScale = transform.localScale;
        
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null && (openSound != null || closeSound != null))
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        mainCamera = Camera.main;
        currentAngle = closeAngle;
    }
    
    void Update()
    {
        // Smooth door rotation
        float targetAngle = isOpen ? openAngle : closeAngle;
        currentAngle = Mathf.MoveTowards(currentAngle, targetAngle, rotationSpeed * Time.deltaTime);
        transform.localRotation = Quaternion.Euler(0, currentAngle, 0);
        
        // Handle mouse drag
        if (isDragging)
        {
            HandleDrag();
        }
    }
    
    void OnMouseEnter()
    {
        if (doorRenderer != null)
        {
            doorRenderer.material.color = hoverColor;
        }
        transform.localScale = hoverScale;
        
        // Change cursor to indicate interaction
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }
    
    void OnMouseExit()
    {
        if (doorRenderer != null)
        {
            doorRenderer.material.color = originalColor;
        }
        transform.localScale = originalScale;
        
        isDragging = false;
    }
    
    void OnMouseDown()
    {
        isDragging = true;
        Debug.Log("Started dragging door: " + gameObject.name);
    }
    
    void OnMouseUp()
    {
        if (isDragging)
        {
            isDragging = false;
            // Snap to nearest state
            isOpen = currentAngle > (openAngle + closeAngle) / 2f;
            PlaySound(isOpen ? openSound : closeSound);
            Debug.Log("Door state: " + (isOpen ? "Open" : "Closed"));
        }
    }
    
    void HandleDrag()
    {
        // Simple click to toggle for now (can be enhanced with actual drag detection)
        isOpen = !isOpen;
        isDragging = false; // Prevent continuous toggling
        PlaySound(isOpen ? openSound : closeSound);
        Debug.Log("Door " + (isOpen ? "opened" : "closed"));
    }
    
    void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
    
    // Alternative: Smooth drag-based rotation
    void OnMouseDrag()
    {
        if (mainCamera == null) return;
        
        // Calculate drag direction
        Vector3 mousePos = Input.mousePosition;
        float dragDelta = Input.GetAxis("Mouse X");
        
        // Adjust target angle based on drag
        if (Mathf.Abs(dragDelta) > 0.1f)
        {
            currentAngle += dragDelta * rotationSpeed * 0.1f;
            currentAngle = Mathf.Clamp(currentAngle, closeAngle, openAngle);
            
            // Update open state based on current angle
            isOpen = currentAngle > (openAngle + closeAngle) / 2f;
        }
    }
}
