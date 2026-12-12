using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 木の棒に火をつけるスクリプト
/// </summary>

public class CampFire : MonoBehaviour, IInteractable
{
    [SerializeField] Outline outLine;

    [SerializeField] string interactText = "[F] 火をつける";

    void Start()
    {
        IsOutLineVisible(false);
    }

    public bool CanInteract(PlayerEquipment player)
    {
        //まだ木の棒を持っていなければ
        if (player.CurrentStick == null) return　false;

        //火がついていたら
        if(player.CurrentStick.IsBurning)
        {
            return false;
        }

        //両方クリアしていたら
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
        player.CurrentStick.Ignite();
        Debug.Log("木の棒に火がつきました!");
    }

    /// <summary>
    /// アウトラインの表示・非表示
    /// </summary>

    public void IsOutLineVisible(bool visible)
    {
        outLine.enabled = (visible);
    }
}
