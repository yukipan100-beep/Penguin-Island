using UnityEngine;

/// <summary>
/// 今何を持っていて何をセットするか
/// </summary>

public class PlayerEquipment : MonoBehaviour
{
    [SerializeField] Transform itemSetPosition;

    //現在持っているアイテム
    public IHoldable CurrentItem {  get; private set; }

    //アイテムを持っているか
    public bool HasItem => CurrentItem != null;

    /// <summary>
    /// Stickから呼ばれる
    /// 棒を手にセットする
    /// </summary>
    public bool HoldItem(IHoldable item)
    {
        if (item == null) return false;
        if(HasItem ) return false;

        CurrentItem = item;
        
        Transform itemTransform = item.HoldTransform;

        itemTransform.SetParent(itemSetPosition);

        itemTransform.position = itemSetPosition.position;


        Debug.Log("木の棒を拾いました");

        return true;
    }
}
