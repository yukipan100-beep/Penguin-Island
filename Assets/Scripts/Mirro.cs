using UnityEngine;
using DG.Tweening;

public class Mirro : MonoBehaviour, IInteractable, IHoldable
{
    [SerializeField] BoxCollider boxCollider;
    [SerializeField] Outline outLine;

    [SerializeField] string interactText = "[F] âŒÇÇ¬ÇØÇÈ";

    [SerializeField] int startRotation;
    [SerializeField, Header("âΩïbÇ©ÇØÇƒâÒì]Ç∑ÇÈÇ©")] float rotationDuration = 1f;
    [SerializeField, Header("âÒì]Ç∑ÇÈå¸Ç´")] int rotationDirection = 1; //1or-1

    const int rotationAmount = 90;

    //âÒÇ¡ÇƒÇ¢ÇÈÇ©
    bool isRotating = false;

    Vector3 clearEuler;

    int rotationIndex = 0;

    public Transform HoldTransform => transform;

    void Start()
    {
        IsOutLineVisible(false);
        boxCollider.enabled = false;

        transform.eulerAngles += new Vector3(0, startRotation * rotationDirection, 0);

        rotationIndex = (startRotation * rotationDirection / rotationAmount) % 4;

        if(rotationIndex < 0)
        {
            rotationIndex += 4;
        }
    }

    public bool CanInteract(PlayerEquipment equipment)
    {
        return !isRotating;
    }

    public string GetPromptText()
    {
        return interactText;
    }

    /// <summary>
    /// é¿çsÇ∑ÇÈÇΩÇ—Ç…rotationDirectionÇÃï˚å¸Ç…âÒì]Ç∑ÇÈ
    /// </summary>
    public void Interact(PlayerEquipment equipment)
    {
        if (isRotating) return;
        isRotating = true;

        transform.DOKill();

        Vector3 targetRotate = transform.eulerAngles;

        targetRotate.y += rotationAmount * rotationDirection;

        transform.DORotate(targetRotate, rotationDuration, RotateMode.Fast).OnComplete(() =>
        {
            rotationIndex += rotationDirection;

            rotationIndex %= 4;

            //4Ç…Ç»Ç¡ÇΩÇÁ0Ç…ñﬂÇ∑
            if (rotationIndex == 0)
            {
                boxCollider.enabled = true;
            }
            else
            {
                boxCollider.enabled = false;
            }

            Debug.Log("Collider : " + boxCollider.enabled);

            isRotating = false;
        });
    }

    public void IsOutLineVisible(bool visible)
    {
        outLine.enabled = visible;
    }
}
