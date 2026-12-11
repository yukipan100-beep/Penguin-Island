using UnityEngine;

/// <summary>
/// 棒に火をつけるスクリプト
/// </summary>
public class Stick : MonoBehaviour, IInteractable
{
    [SerializeField] GameObject fireEffect;

    [SerializeField] string interactText = "[F] 拾う";

    public bool IsPickedUp { get; private set; } = false;

    //火がついているか
    public bool IsBurning { get; private set; } = false;

    void Start()
    {
        fireEffect.SetActive(false);
    }

    public bool CanInteract(PlayerController player)
    {
        //まだ拾っていなければtrueを返す
        return !IsPickedUp;
    }

    public string GetPromptText()
    {
        return interactText;
    }

    /// <summary>
    /// 拾われたときの処理
    /// </summary>
    public void Interact(PlayerController player)
    {
        IsPickedUp = true;

        player.HoldStick(this);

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
}
