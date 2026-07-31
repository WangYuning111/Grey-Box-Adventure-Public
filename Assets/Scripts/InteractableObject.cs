using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    [Header("Interaction Settings")]
    public Color hoverColor = Color.yellow;
    public Color clickedColor = Color.green;
    public float hoverScaleMultiplier = 1.1f;
    
    [Header("Animation Settings")]
    public float scaleTransitionSpeed = 10f;
    
    [Header("Rotation Settings")]
    public bool rotateOnClick = true;
    public float rotationSpeed = 360f;
    
    private Color originalColor;
    private Vector3 originalScale;
    private Renderer objectRenderer;
    private bool isRotating = false;
    private bool hasBeenClicked = false;
    private bool isHovering = false;

    void Start()
    {
        objectRenderer = GetComponent<Renderer>();
        if (objectRenderer != null)
        {
            originalColor = objectRenderer.material.color;
        }
        originalScale = transform.localScale;
    }

    void Update()
    {
        if (isRotating)
        {
            transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
        }
        
        // Smooth scale transition
        HandleScaleTransition();
    }
    
    void HandleScaleTransition()
    {
        Vector3 targetScale = isHovering ? originalScale * hoverScaleMultiplier : originalScale;
        
        // Only smooth if we have valid scales
        if (originalScale != Vector3.zero && targetScale != Vector3.zero)
        {
            transform.localScale = Vector3.Lerp(transform.localScale, targetScale, scaleTransitionSpeed * Time.deltaTime);
        }
    }

    void OnMouseEnter()
    {
        isHovering = true;
        
        if (objectRenderer != null)
        {
            objectRenderer.material.color = hoverColor;
        }
    }

    void OnMouseExit()
    {
        isHovering = false;
        
        if (objectRenderer != null && !hasBeenClicked)
        {
            objectRenderer.material.color = originalColor;
        }
    }

    void OnMouseDown()
    {
        hasBeenClicked = !hasBeenClicked;
        
        if (objectRenderer != null)
        {
            objectRenderer.material.color = hasBeenClicked ? clickedColor : originalColor;
        }

        if (rotateOnClick)
        {
            isRotating = !isRotating;
        }

        Debug.Log("Object clicked: " + gameObject.name);
    }
    
    void OnValidate()
    {
        // Ensure scale values are reasonable
        if (hoverScaleMultiplier < 1f)
            hoverScaleMultiplier = 1f;
        if (hoverScaleMultiplier > 2f)
            hoverScaleMultiplier = 2f;
    }
}
