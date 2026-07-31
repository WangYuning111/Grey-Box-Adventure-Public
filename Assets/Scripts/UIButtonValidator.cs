using UnityEngine;
using UnityEngine.UI;

public class UIButtonValidator : MonoBehaviour
{
    [ContextMenu("Validate UI Setup")]
    public void ValidateUI()
    {
        Debug.Log("=== UI Validation Started ===");
        
        // 1. Check EventSystem
        var eventSystem = FindObjectOfType<UnityEngine.EventSystems.EventSystem>();
        if (eventSystem == null)
        {
            Debug.LogError("❌ MISSING: EventSystem! Right-click Hierarchy -> UI -> Event System");
        }
        else
        {
            Debug.Log($"✅ EventSystem found: {eventSystem.gameObject.name}");
        }
        
        // 2. Check Canvas
        var canvases = FindObjectsOfType<Canvas>();
        foreach (var canvas in canvases)
        {
            Debug.Log($"Canvas: {canvas.name}");
            var raycaster = canvas.GetComponent<GraphicRaycaster>();
            if (raycaster == null)
            {
                Debug.LogError($"❌ Canvas '{canvas.name}' is missing GraphicRaycaster!");
            }
            else
            {
                Debug.Log($"✅ GraphicRaycaster found on {canvas.name}");
            }
        }
        
        // 3. Check all Buttons
        var buttons = FindObjectsOfType<Button>();
        foreach (var btn in buttons)
        {
            Debug.Log($"\nButton: {btn.gameObject.name}");
            
            // Check if button is active
            if (!btn.gameObject.activeInHierarchy)
            {
                Debug.LogWarning($"  ⚠️ Button is inactive!");
            }
            
            // Check Interactable
            if (!btn.interactable)
            {
                Debug.LogError($"  ❌ Button.interactable = false");
            }
            else
            {
                Debug.Log($"  ✅ Interactable");
            }
            
            // Check Image Raycast Target
            var img = btn.GetComponent<Image>();
            if (img != null)
            {
                if (!img.raycastTarget)
                {
                    Debug.LogError($"  ❌ Image.raycastTarget = false");
                }
                else
                {
                    Debug.Log($"  ✅ Raycast Target enabled");
                }
            }
            else
            {
                Debug.LogWarning($"  ⚠️ No Image component found!");
            }
            
            // Check if blocked by other UI
            CheckIfBlocked(btn);
        }
        
        Debug.Log("=== UI Validation Complete ===");
    }
    
    void CheckIfBlocked(Button btn)
    {
        var canvas = btn.GetComponentInParent<Canvas>();
        if (canvas == null) return;
        
        var allUI = canvas.GetComponentsInChildren<RectTransform>();
        int btnIndex = btn.transform.GetSiblingIndex();
        
        foreach (var ui in allUI)
        {
            if (ui.gameObject == btn.gameObject) continue;
            if (!ui.gameObject.activeInHierarchy) continue;
            
            int uiIndex = ui.transform.GetSiblingIndex();
            if (uiIndex > btnIndex) // Higher index = rendered on top
            {
                var img = ui.GetComponent<Image>();
                if (img != null && img.raycastTarget)
                {
                    // Check if overlapping
                    if (RectTransformOverlap(btn.GetComponent<RectTransform>(), ui))
                    {
                        Debug.LogWarning($"  ⚠️ Might be blocked by: {ui.name}");
                    }
                }
            }
        }
    }
    
    bool RectTransformOverlap(RectTransform a, RectTransform b)
    {
        Vector3[] cornersA = new Vector3[4];
        Vector3[] cornersB = new Vector3[4];
        a.GetWorldCorners(cornersA);
        b.GetWorldCorners(cornersB);
        
        Rect rectA = new Rect(cornersA[0].x, cornersA[0].y, cornersA[2].x - cornersA[0].x, cornersA[2].y - cornersA[0].y);
        Rect rectB = new Rect(cornersB[0].x, cornersB[0].y, cornersB[2].x - cornersB[0].x, cornersB[2].y - cornersB[0].y);
        
        return rectA.Overlaps(rectB);
    }
}
