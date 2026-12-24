using DG.Tweening;
using UnityEngine;

public class IcePlatform : MonoBehaviour
{
    [Header("Å‰‚Ì‘Ò‹@êŠ&‰½•b‚©‚¯‚Ä•‚ã‚·‚é‚©")]
    [SerializeField] float moveHeight = 3f;
    [SerializeField] float moveDuration = 2f;

    [Header("’¾‚Ş[‚³&‰½•b‚©‚¯‚Ä’¾‚ŞE•‚ã‚·‚é‚©")]
    [SerializeField] float sinkHeight = 0.3f;
    [SerializeField] float sinkDuration = 0.3f;
    [SerializeField] float startPositionDurarion = 0.5f;

    Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;

       transform.position = startPosition - Vector3.up * moveHeight;

        gameObject.SetActive(false);

    }

    /// <summary>
    /// •‚ã
    /// </summary>
    public void Rise()
    {
        gameObject.SetActive(true);
        transform.DOMove(startPosition, moveDuration).SetEase(Ease.OutBack);
    }

    /// <summary>
    /// Player‚ªæ‚Á‚½‚Æ‚«­‚µ’¾‚Ş
    /// </summary>
    public void Sink()
    {
       transform.DOKill();

        transform.DOMoveY(startPosition.y - sinkHeight, sinkDuration).SetEase(Ease.OutQuad);

              
    }
    /// <summary>
    /// Player‚ª—£‚ê‚½‚Æ‚«‚ÉŒ³‚ÌˆÊ’u‚É–ß‚é
    /// </summary>
    public void DefaultPositionRise()
    {
        transform.DOKill();

        transform.DOMoveY(startPosition.y, startPositionDurarion).SetEase(Ease.OutBack);
    }
}
