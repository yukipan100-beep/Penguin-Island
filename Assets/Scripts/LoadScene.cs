using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class LoadScene : MonoBehaviour
{
    [SerializeField] Image fadeImage;
    [SerializeField] float fadeDuration;

    void Start()
    {
        
    }

    public void FadeIn()
    {
        Debug.Log("フェードイン開始");

        fadeImage.DOKill();

        fadeImage.DOFade(0, fadeDuration).SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                fadeImage.raycastTarget = false;
            });
    }

    public void FadeOut()
    {
        Debug.Log("フェードアウト開始");

        fadeImage.enabled = true;

        fadeImage.DOKill();

        Color color = fadeImage.color;
        color.a = 0f;
        fadeImage.color = color;

        fadeImage.DOFade(1, fadeDuration).SetEase(Ease.Linear)
            .OnComplete(() =>
            {
                fadeImage.raycastTarget = true;
            });
    }
}
