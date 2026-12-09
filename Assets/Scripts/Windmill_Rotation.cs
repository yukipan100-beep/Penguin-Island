using UnityEngine;

/// <summary>
/// RotationParentにアタッチ
/// </summary>

public class Windmill_Rotation : MonoBehaviour
{
    [SerializeField] float rotationSpeed = 10f; // 回転速度
    void Start()
    {

    }

    void Update()
    {
        //イベント時に回転するようにする
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
    }
}
