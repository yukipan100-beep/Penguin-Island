using UnityEngine;

/// <summary>
/// 今何を持っていて何をセットするか
/// </summary>

public class PlayerEquipment : MonoBehaviour
{
    [SerializeField] Transform itemSetPosition;

    public Stick CurrentStick { get; private set; }

    /// <summary>
    /// Stickから呼ばれる
    /// 棒を手にセットする
    /// </summary>
    public void HoldStick(Stick stick)
    {
        CurrentStick = stick;
        stick.transform.SetParent(itemSetPosition);
        stick.transform.localPosition = Vector3.zero;


        Debug.Log("木の棒を拾いました");
    }
}
