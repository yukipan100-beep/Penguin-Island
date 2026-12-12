using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(PlayerEquipment))]
public class PlayerInteractor : MonoBehaviour
{
    [Header("UI設定")]
    [SerializeField] GameObject interactionUI;
    [SerializeField] Text promptText;

    PlayerEquipment equipment;
    IInteractable currentTarget;

    private void Awake()
    {
        equipment = GetComponent<PlayerEquipment>();
    }

    private void Start()
    {
        interactionUI.SetActive(false);
    }

    private void Update()
    {
        HandleInteraction();
    }

    /// <summary>
    /// UI表示を拾ったときの処理
    /// </summary>
    void HandleInteraction()
    {
        //範囲内に対象がいて、持つことができるならUIを表示
        if (currentTarget != null && currentTarget.CanInteract(equipment))
        {
            interactionUI.SetActive(true);
            promptText.text = currentTarget.GetPromptText();
            currentTarget.IsOutLineVisible(true);

            if (Input.GetKeyDown(KeyCode.F))
            {
                currentTarget.Interact(equipment);
            }
        }
        else
        {
            interactionUI.SetActive(false);

            if(currentTarget != null) currentTarget.IsOutLineVisible(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        //IInteractableを継承したコンポーネントがアタッチされていたらtrue
        if (other.TryGetComponent(out IInteractable interactable))
        {
            currentTarget = interactable;
            interactable.IsOutLineVisible(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out IInteractable interactable) && interactable == currentTarget)
        {
            currentTarget = null;
            interactable.IsOutLineVisible(false);
        }
    }
}
