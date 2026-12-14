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

    public bool CanInteract(PlayerEquipment equipment)
    {
        //木の棒なら
        if (equipment.CurrentItem is Stick stick)
        {
            //火がついていたら
            if (stick.IsBurning)
            {
                return false;
            }

            //両方クリアしていたら
            return true;
        }

        //それ以外なら
        return false;
    }

    public string GetPromptText()
    {
        return interactText;
    }

    /// <summary>
    /// 拾われたときの処理
    /// </summary>
    public void Interact(PlayerEquipment equipment)
    {
        if (equipment.CurrentItem is Stick stick)
        {
            stick.Ignite();
            Debug.Log("木の棒に火がつきました!");
        }
    }

    /// <summary>
    /// アウトラインの表示・非表示
    /// </summary>

    public void IsOutLineVisible(bool visible)
    {
        outLine.enabled = (visible);
    }
}
