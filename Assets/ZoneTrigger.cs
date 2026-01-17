using UnityEngine;
using TMPro;
using System.Collections;

public class ZoneTrigger : MonoBehaviour
{
    public TextMeshProUGUI zoneText;

    public float animationDuration = 0.4f;
    public float visibleY = 40f;
    public float hiddenY = -80f;
    public float visibleTime = 3f;

    private bool hasShown = false;
    private Coroutine currentCoroutine;

    void Start()
    {
        SetInstantHidden();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (hasShown)
            return;

        hasShown = true;
        ShowText("Вы вошли в зону");

        StartCoroutine(HideAfterDelay());
    }

    void ShowText(string message)
    {
        zoneText.text = message;

        if (currentCoroutine != null)
            StopCoroutine(currentCoroutine);

        currentCoroutine = StartCoroutine(
            AnimateText(hiddenY, visibleY, 0f, 1f)
        );
    }

    IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(visibleTime);
        HideText();
    }

    void HideText()
    {
        if (currentCoroutine != null)
            StopCoroutine(currentCoroutine);

        currentCoroutine = StartCoroutine(
            AnimateText(visibleY, hiddenY, 1f, 0f)
        );
    }

    IEnumerator AnimateText(float fromY, float toY, float fromAlpha, float toAlpha)
    {
        float elapsed = 0f;
        RectTransform rect = zoneText.rectTransform;
        Color baseColor = zoneText.color;

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / animationDuration;

            float y = Mathf.Lerp(fromY, toY, t);
            float alpha = Mathf.Lerp(fromAlpha, toAlpha, t);

            rect.anchoredPosition = new Vector2(0f, y);
            zoneText.color = new Color(
                baseColor.r,
                baseColor.g,
                baseColor.b,
                alpha
            );

            yield return null;
        }

        rect.anchoredPosition = new Vector2(0f, toY);
        zoneText.color = new Color(
            baseColor.r,
            baseColor.g,
            baseColor.b,
            toAlpha
        );
    }

    void SetInstantHidden()
    {
        RectTransform rect = zoneText.rectTransform;
        rect.anchoredPosition = new Vector2(0f, hiddenY);
        zoneText.color = new Color(
            zoneText.color.r,
            zoneText.color.g,
            zoneText.color.b,
            0f
        );
    }
}
