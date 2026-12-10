using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// アイテム取得範囲に来たらアイテム取得ボタン(UI)を表示する
/// </summary>

public class InteractionObject : MonoBehaviour
{
    [SerializeField] string interactionText;
    [SerializeField, Tooltip("interactionButtonをアタッチ")] GameObject interactionObj;

    Text promptText;

    void Start()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            promptText = interactionObj.GetComponentInChildren<Text>();

            if(promptText != null) promptText.text = interactionText;
            if(interactionObj != null) interactionObj.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            if (interactionObj != null) interactionObj.SetActive(false);
        }
    }  
}
