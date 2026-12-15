using UnityEngine;

public class Mirro : MonoBehaviour, IInteractable, IHoldable
{
    [SerializeField] Outline outLine;

    [SerializeField] string interactText = "[F] ‰Î‚ğ‚Â‚¯‚é";

    public bool IsPickedUp { get; private set; } = false;

    public Transform HoldTransform => transform;

    void Start()
    {
        IsOutLineVisible(false);
    }

    public bool CanInteract(PlayerEquipment equipment)
    {
        //E‚Á‚Ä‚¢‚½‚ç
        if (IsPickedUp) return false;

        //E‚Á‚Ä‚¢‚È‚¯‚ê‚Î
        return true;
    }

    public string GetPromptText()
    {
        return interactText;
    }

    public void Interact(PlayerEquipment equipment)
    {
        if (!equipment.HoldItem(this)) return;

        IsPickedUp = true;

        IsOutLineVisible(false);
    }

    public void IsOutLineVisible(bool visible)
    {
        outLine.enabled = visible;
    }
}
