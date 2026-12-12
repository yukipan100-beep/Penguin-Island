using UnityEngine;

/// <summary>
/// 棒に火をつけるスクリプト
/// </summary>
public class Stick : MonoBehaviour, IInteractable
{
    [SerializeField] Outline outLine;

    [SerializeField] GameObject fireEffect;

    [SerializeField] string interactText = "[F] 拾う";

    public bool IsPickedUp { get; private set; } = false;

    //火がついているか
    public bool IsBurning { get; private set; } = false;

    void Start()
    {
        fireEffect.SetActive(false);
        IsOutLineVisible(false);
    }

    public bool CanInteract(PlayerEquipment player)
    {
        //拾っていたら
        if(IsPickedUp) return false;

        //拾っていなければ
        return true;
    }

    public string GetPromptText()
    {
        return interactText;
    }

    /// <summary>
    /// 拾われたときの処理
    /// </summary>
    public void Interact(PlayerEquipment player)
    {
        IsPickedUp = true;

        player.HoldStick(this);

        IsOutLineVisible(false);

        GetComponent<Collider>().enabled = false;
    }

    /// <summary>
    /// 火をつける(表示)
    /// </summary>
    public void Ignite()
    {
        IsBurning = true;

        if(fireEffect == null)
        {
            Debug.Log("火オブジェクトが空です");
            return;
        }

        fireEffect.SetActive(true);
    }

    /// <summary>
    /// アウトラインの表示・非表示
    /// </summary>

    public void IsOutLineVisible(bool visible)
    {
        outLine.enabled = (visible);
    }
}
