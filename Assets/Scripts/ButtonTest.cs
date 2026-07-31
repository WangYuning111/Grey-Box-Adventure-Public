using UnityEngine;
using UnityEngine.UI;

public class ButtonTest : MonoBehaviour
{
    void Start()
    {
        Button btn = GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.AddListener(OnClick);
            Debug.Log($"ButtonTest attached to {gameObject.name}");
        }
    }

    void OnClick()
    {
        Debug.Log($"!!! BUTTON CLICKED: {gameObject.name} !!!");
    }
}
