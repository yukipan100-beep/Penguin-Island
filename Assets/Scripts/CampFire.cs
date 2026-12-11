using UnityEngine;

/// <summary>
/// –Ø‚Ì–_‚É‰Î‚ğ‚Â‚¯‚éƒXƒNƒŠƒvƒg
/// </summary>

public class CampFire : MonoBehaviour, IInteractable
{
    [SerializeField] string interactText = "[F] ‰Î‚ğ‚Â‚¯‚é";

    public bool CanInteract(PlayerController player)
    {
        //‚Ü‚¾E‚Á‚Ä‚¢‚È‚¯‚ê‚Îtrue‚ğ•Ô‚·
        return !player.CurrentStick.IsBurning;
    }

    public string GetPromptText()
    {
        return interactText;
    }

    /// <summary>
    /// E‚í‚ê‚½‚Æ‚«‚Ìˆ—
    /// </summary>
    public void Interact(PlayerController player)
    {
        player.CurrentStick.Ignite();
        Debug.Log("–Ø‚Ì–_‚É‰Î‚ª‚Â‚«‚Ü‚µ‚½!");
    }
}
