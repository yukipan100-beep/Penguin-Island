using UnityEngine;

/// <summary>
/// RotationParentにアタッチ
/// </summary>

public class Windmill_Rotation : MonoBehaviour
{
    [SerializeField] float rotationSpeed = 10f; // 回転速度

    bool isRotation = false;

    void Update()
    {
        if(isRotation)
        {
            //イベント時に回転するようにする
            transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
        }
    }

    /// <summary>
    /// Timelineから呼び出す
    /// </summary>
    public void StartRotation()
    {
        isRotation = true;
    }
}
