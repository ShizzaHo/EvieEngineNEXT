using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LoadingRadial : MonoBehaviour
{
    [Header("Images")]
    [SerializeField] private Image firstImage = null;
    [SerializeField] private Image secondImage = null;

    [Header("Settings")]
    [SerializeField] private float fillSpeed = 1f;
    [SerializeField] private float delayBetween = 0.3f;
    [SerializeField] private float resetDelay = 0.2f;

    private bool fillingFirst = true;
    private bool isWaiting;

    private void OnDisable() => StopAllCoroutines();

    private void OnEnable()
    {
        isWaiting = false;
        fillingFirst = true;
        if (firstImage) firstImage.fillAmount = 0f;
        if (secondImage) secondImage.fillAmount = 0f;
    }

    private void Update()
    {
        if (isWaiting)
            return;

        if (fillingFirst)
        {
            firstImage.fillAmount = Mathf.MoveTowards(
                firstImage.fillAmount, 1f, fillSpeed * Time.unscaledDeltaTime
            );

            if (firstImage.fillAmount >= 1f)
                StartCoroutine(NextImage());
        }
        else
        {
            secondImage.fillAmount = Mathf.MoveTowards(
                secondImage.fillAmount, 1f, fillSpeed * Time.unscaledDeltaTime
            );

            if (secondImage.fillAmount >= 1f)
                StartCoroutine(ResetImages());
        }
    }

    private IEnumerator NextImage()
    {
        isWaiting = true;
        yield return new WaitForSecondsRealtime(delayBetween);

        fillingFirst = false;
        isWaiting = false;
    }

    private IEnumerator ResetImages()
    {
        isWaiting = true;
        yield return new WaitForSecondsRealtime(resetDelay);

        firstImage.fillAmount = 0f;
        secondImage.fillAmount = 0f;

        fillingFirst = true;
        isWaiting = false;
    }
}
