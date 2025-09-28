using UnityEngine;
using UnityEngine.Rendering.Universal; // 2D Lights için

public class LightFadeIn : MonoBehaviour
{
    public Light2D spotLight;      // Sahneye eklediðin 2D Spot Light
    public float fadeDuration = 2f; // Iþýðýn tamamen açýlma süresi

    private void OnEnable()
    {
        if (spotLight != null)
        {
            spotLight.intensity = 0; // Baþlangýçta kapalý
            StartCoroutine(FadeInLight());
        }
    }

    private System.Collections.IEnumerator FadeInLight()
    {
        float elapsed = 0f;
        float startIntensity = 0f;
        float targetIntensity = 1f; // Iþýðýn maksimum yoðunluðu

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            spotLight.intensity = Mathf.Lerp(startIntensity, targetIntensity, elapsed / fadeDuration);
            yield return null;
        }

        spotLight.intensity = targetIntensity; // Son durumu kesinleþtir
    }
}
