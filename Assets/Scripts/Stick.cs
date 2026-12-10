using UnityEngine;

/// <summary>
/// 棒に火をつけるスクリプト
/// </summary>
public class Stick : MonoBehaviour
{
    [SerializeField] GameObject fireEffect;

    void Start()
    {
        fireEffect.SetActive(false);
    }

    /// <summary>
    /// 火をつける(表示)
    /// </summary>
    public void Ignite()
    {
        if(fireEffect == null)
        {
            Debug.Log("火オブジェクトが空です");
            return;
        }

        fireEffect.SetActive(false);
    }
}
