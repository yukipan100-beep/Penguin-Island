using UnityEngine;
using DG.Tweening;

public class Mirro : MonoBehaviour, IInteractable, IHoldable
{
    [SerializeField] BoxCollider boxCollider;
    [SerializeField] Outline outLine;

    [SerializeField] string interactText = "[F] âŒÇÇ¬ÇØÇÈ";

    [SerializeField] float rotationDuration = 1f;
    [SerializeField] int rotationDirection = 1; //1or-1
    const float rotationAmount = 90;

    //âÒÇ¡ÇƒÇ¢ÇÈÇ©
    bool isRotating = false;

    Vector3 clearEuler;

    int rotationIndex = 1;

    public Transform HoldTransform => transform;

    void Start()
    {
        IsOutLineVisible(false);
        boxCollider.enabled = false;

        transform.eulerAngles += new Vector3(0, rotationAmount * rotationDirection, 0);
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
            rotationIndex++;
            rotationIndex %= 4;

            //4Ç…Ç»Ç¡ÇΩÇÁ0Ç…ñﬂÇ∑
            rotationIndex = 0;

            if (rotationIndex == 0)
            {
                boxCollider.enabled = true;
            }
            else
            {
                boxCollider.enabled = false;
            }


            isRotating = false;
        });
    }

    public void IsOutLineVisible(bool visible)
    {
        outLine.enabled = visible;
    }
}
