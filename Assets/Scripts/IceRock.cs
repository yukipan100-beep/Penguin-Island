using UnityEngine;
using DG.Tweening;
using UnityEngine.Events;

/// <summary>
/// IceRock_03Parent‚ÉƒAƒ^ƒbƒ`
/// </summary>

public class IceRock : MonoBehaviour
{
    [SerializeField] GameObject iceRock;
    [SerializeField] float meltDuration = 3f;

    [Header("/•X‚ğ—n‚©‚µ‚½‚Æ‚«‚ÌƒCƒxƒ“ƒgƒ€[ƒr[")]
    [SerializeField] UnityEvent onMelt;

    bool isMelt = false;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("—n‚¯‚é”ÍˆÍ‚É“ü‚è‚Ü‚µ‚½");

        Stick stick = other.GetComponentInChildren<Stick>();

        //”ÍˆÍ“à‚É“ü‚Á‚½‚Æ‚«–Ø‚Ì–_‚ª”R‚¦‚Ä‚¢‚½‚ç
        if (stick != null && stick.IsBurning && !isMelt)
        {
            isMelt = true;

            iceRock.transform.DOKill();
            iceRock.transform.DOScale(0, meltDuration).SetEase(Ease.Linear).SetLink(gameObject)
            .OnComplete(() =>
            {
                Destroy(gameObject);

                onMelt?.Invoke();
                Debug.Log("•X‚ğ—n‚©‚µ‚Ü‚µ‚½");
            });
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Stick stick = other.GetComponentInChildren<Stick>();

        if(stick != null)
        {
            isMelt = false;
            iceRock.transform.DOKill();
        }   
    }
}
