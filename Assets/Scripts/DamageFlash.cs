using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DamageFlash : MonoBehaviour
{
    [SerializeField] private Image damageImage;
    [SerializeField] private float flashDuration = 0.5f;
    [SerializeField] private float maxAlpha = 0.4f; // ne kadar kýrmýzý olsun
    [SerializeField] AudioSource damageSound;

    private Coroutine currentFlash;

    public void ShowDamage()
    {
        if (currentFlash != null)
            StopCoroutine(currentFlash);

        currentFlash = StartCoroutine(Flash());
    }

    private IEnumerator Flash()
    {
        damageSound.Play();
        // Baþta alfa yüksek
        Color c = damageImage.color;
        c.a = maxAlpha;
        damageImage.color = c;

        // Yavaþça sýfýra iner
        float t = 0;
        while (t < flashDuration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(maxAlpha, 0, t / flashDuration);
            damageImage.color = c;
            yield return null;
        }

        // tamamen sýfýrla
        c.a = 0;
        damageImage.color = c;
        currentFlash = null;
    }
}
