using UnityEngine;

/// <summary>
/// 木の棒に火をつけるスクリプト
/// </summary>

public class CampFire : MonoBehaviour
{

    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            Stick stick = other.GetComponentInChildren<Stick>();

            if(Input.GetKeyDown(KeyCode.F))
            {
                // プレイヤーが持っている棒に火をつける
                stick.Ignite();
            }
        }
    }
}
