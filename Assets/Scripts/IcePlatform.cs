using DG.Tweening;
using UnityEngine;
using Cysharp.Threading.Tasks;

public class IcePlatform : MonoBehaviour
{
    [SerializeField] float moveHeight = 3f;
    [SerializeField] float moveDuration = 2f;

    Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;

       transform.position = startPosition - Vector3.up * moveHeight;

        gameObject.SetActive(false);

    }


    /// <summary>
    /// ïÇè„
    /// </summary>
    public void Rise()
    {
        gameObject.SetActive(true);
        transform.DOMove(startPosition, moveDuration).SetEase(Ease.OutBack);
    }
}
