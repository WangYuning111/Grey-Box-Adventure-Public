using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterCustomization : MonoBehaviour
{
    [Header("Player Model")]
    public GameObject playerPreview;
    public Transform previewSpawnPoint;
    
    [Header("Customization Options")]
    // Color customization removed as requested
    public Color defaultColor = Color.white;
    
    [Header("UI Elements")]
    public Slider scaleSlider;
    public TextMeshProUGUI scaleValueText;
    public Button rotateLeftButton;
    public Button rotateRightButton;
    public Button confirmButton;
    public Button backButton;
    public TextMeshProUGUI titleText;
    
    [Header("Settings")]
    public float moveSpeed = 2f;
    public float minScale = 0.5f;
    public float maxScale = 2f;
    public float moveRange = 3f; // How far left/right the player can move
    
    private GameObject currentPreview;
    private Renderer playerRenderer;
    private float currentXPosition = 0f;
    private bool isMovingLeft = false;
    private bool isMovingRight = false;
    
    // Player customization data
    public static Color SelectedColor { get; private set; } = Color.white;
    public static float SelectedScale { get; private set; } = 1f;
    public static bool HasCustomization { get; private set; } = false;
    
    void Start()
    {
        SpawnPreviewModel();
        SetupUI();
        LoadCurrentSettings();
    }
    
    void Update()
    {
        HandleMovement();
    }
    
    void SpawnPreviewModel()
    {
        if (playerPreview != null && previewSpawnPoint != null)
        {
            currentPreview = Instantiate(playerPreview, previewSpawnPoint.position, Quaternion.identity);
            currentPreview.transform.SetParent(previewSpawnPoint);
            
            // Remove any scripts that might interfere
            var controller = currentPreview.GetComponent<PlayerController>();
            if (controller != null) Destroy(controller);
            
            var rb = currentPreview.GetComponent<Rigidbody>();
            if (rb != null) Destroy(rb);
            
            playerRenderer = currentPreview.GetComponentInChildren<Renderer>();
            if (playerRenderer == null)
            {
                playerRenderer = currentPreview.GetComponent<Renderer>();
            }
        }
    }
    
    void SetupUI()
    {
        // Color buttons removed - using default white color
        
        // Setup scale slider
        if (scaleSlider != null)
        {
            scaleSlider.minValue = minScale;
            scaleSlider.maxValue = maxScale;
            scaleSlider.value = 1f;
            scaleSlider.onValueChanged.AddListener(OnScaleChanged);
        }
        
        // Setup move buttons (left/right movement)
        SetupMoveButton(rotateLeftButton, true);
        SetupMoveButton(rotateRightButton, false);
    }
    
    void SetupMoveButton(Button button, bool isLeft)
    {
        if (button == null) return;
        
        // Remove existing EventTrigger if any
        var existingTrigger = button.GetComponent<UnityEngine.EventSystems.EventTrigger>();
        if (existingTrigger != null) Destroy(existingTrigger);
        
        // Add pointer down (start moving)
        button.onClick.RemoveAllListeners();
        
        var trigger = button.gameObject.AddComponent<UnityEngine.EventSystems.EventTrigger>();
        
        // Pointer Down - Start moving
        var pointerDown = new UnityEngine.EventSystems.EventTrigger.Entry();
        pointerDown.eventID = UnityEngine.EventSystems.EventTriggerType.PointerDown;
        pointerDown.callback.AddListener((data) => {
            if (isLeft) isMovingLeft = true;
            else isMovingRight = true;
        });
        trigger.triggers.Add(pointerDown);
        
        // Pointer Up - Stop moving
        var pointerUp = new UnityEngine.EventSystems.EventTrigger.Entry();
        pointerUp.eventID = UnityEngine.EventSystems.EventTriggerType.PointerUp;
        pointerUp.callback.AddListener((data) => {
            if (isLeft) isMovingLeft = false;
            else isMovingRight = false;
        });
        trigger.triggers.Add(pointerUp);
        
        // Pointer Exit - Stop moving (if mouse leaves button while pressed)
        var pointerExit = new UnityEngine.EventSystems.EventTrigger.Entry();
        pointerExit.eventID = UnityEngine.EventSystems.EventTriggerType.PointerExit;
        pointerExit.callback.AddListener((data) => {
            if (isLeft) isMovingLeft = false;
            else isMovingRight = false;
        });
        trigger.triggers.Add(pointerExit);
        
        // Setup navigation buttons
        if (confirmButton != null)
            confirmButton.onClick.AddListener(ConfirmAndPlay);
        
        if (backButton != null)
            backButton.onClick.AddListener(GoBack);
    }
    
    void LoadCurrentSettings()
    {
        // Apply default color
        SelectedColor = defaultColor;
        if (playerRenderer != null)
        {
            playerRenderer.material.color = defaultColor;
        }
        
        if (HasCustomization && scaleSlider != null)
        {
            scaleSlider.value = SelectedScale;
        }
    }
    
    // Color selection removed - using default white color
    
    void OnScaleChanged(float value)
    {
        SelectedScale = value;
        if (currentPreview != null)
        {
            currentPreview.transform.localScale = Vector3.one * value;
        }
        
        if (scaleValueText != null)
        {
            scaleValueText.text = value.ToString("F1") + "x";
        }
    }
    
    void HandleMovement()
    {
        if (currentPreview == null) return;
        
        // Move left
        if (isMovingLeft)
        {
            currentXPosition -= moveSpeed * Time.deltaTime;
        }
        // Move right
        else if (isMovingRight)
        {
            currentXPosition += moveSpeed * Time.deltaTime;
        }
        
        // Clamp position to stay within range
        currentXPosition = Mathf.Clamp(currentXPosition, -moveRange, moveRange);
        
        // Apply position (keep Y and Z from spawn point)
        Vector3 newPosition = previewSpawnPoint.position;
        newPosition.x += currentXPosition;
        currentPreview.transform.position = newPosition;
    }
    
    void ConfirmAndPlay()
    {
        HasCustomization = true;
        
        // Save to PlayerPrefs for persistence
        PlayerPrefs.SetFloat("PlayerScale", SelectedScale);
        // Color removed - only saving scale
        PlayerPrefs.Save();
        
        Debug.Log("Customization saved. Scale: " + SelectedScale);
        
        // Load GameScene
        SceneLoader.LoadGameScene();
    }
    
    void GoBack()
    {
        SceneLoader.LoadMenuScene();
    }
    
    void OnDestroy()
    {
        // Clean up
        if (currentPreview != null)
            Destroy(currentPreview);
    }
}
