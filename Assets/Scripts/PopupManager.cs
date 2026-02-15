using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PopupManager : MonoBehaviour
{
    public static PopupManager Instance;

    public GameObject popupPrefab; // assign the prefab here
    public Transform canvasParent; // where popups will appear (usually your Canvas)

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    // Static method other scripts can call
    public static void ShowPopup(string title, string message)
    {
        if (Instance == null)
        {
            Debug.LogError("PopupManager not found in the scene!");
            return;
        }

        GameObject popupObj = Instantiate(Instance.popupPrefab, Instance.canvasParent);
        
        // Find and set Title Text
        Transform titleTransform = popupObj.transform.Find("Title Text");
        if (titleTransform != null)
        {
            TMP_Text titleText = titleTransform.GetComponent<TMP_Text>();
            if (titleText != null)
                titleText.text = title;
            else
                Debug.LogWarning("Title Text child is missing TMP_Text component.");
        }
        else
        {
            Debug.LogWarning("Popup prefab is missing 'Title Text' child.");
        }
        
        // Find and set Body Text
        Transform bodyTransform = popupObj.transform.Find("Body Text");
        if (bodyTransform != null)
        {
            TMP_Text bodyText = bodyTransform.GetComponent<TMP_Text>();
            if (bodyText != null)
                bodyText.text = message;
            else
                Debug.LogWarning("Body Text child is missing TMP_Text component.");
        }
        else
        {
            Debug.LogWarning("Popup prefab is missing 'Body Text' child.");
        }

        popupObj.SetActive(true);
        
        // Set up CloseButton to destroy the popup
        UnityEngine.UI.Button closeButton = popupObj.transform.Find("CloseButton")?.GetComponent<UnityEngine.UI.Button>();
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(() => Destroy(popupObj));
        }
        else
        {
            Debug.LogWarning("CloseButton not found in popup prefab or missing Button component.");
        }
    }
}