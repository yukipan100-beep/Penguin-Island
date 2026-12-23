using UnityEngine;
using Cysharp.Threading.Tasks;
using System;

/// <summary>
/// Icesにアタッチ
/// </summary>

public class IcePlatformManager : MonoBehaviour
{
    [SerializeField] float riseInterval = 0.6f;

    IcePlatform[] IcePlatform;

    void Start()
    {
        //非アクティブなIcePlatformも取得
        IcePlatform = GetComponentsInChildren<IcePlatform>(true);
    }


    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            RisePlatForms().Forget();
        }
    }

    /// <summary>
    /// 順番に浮上させる
    /// </summary>
    public async UniTask RisePlatForms()
    {
        Debug.Log("氷の足場出現開始");
        foreach(IcePlatform platform in IcePlatform)
        {
            platform.Rise();
            await UniTask.Delay(TimeSpan.FromSeconds(riseInterval));
        }
    }
}
