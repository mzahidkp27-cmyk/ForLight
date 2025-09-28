using UnityEngine;
using UnityEngine.Rendering.Universal;

public class EnemyDeath : MonoBehaviour
{
    [SerializeField] GameObject energy1Model;
    [SerializeField] GameObject energy2Model;
    [SerializeField] GameObject energy3Model;
    [SerializeField] GameObject obj2;
    [SerializeField] GameObject obj3;

    [SerializeField] GameObject lightPrefab;
    [SerializeField] float lightDuration = 1f;
    [SerializeField] float fadeTime = 1f;

    private bool isPlayerNear = false;
    private bool activated = false;

    private void Update()
    {
        if (isPlayerNear && !activated && Input.GetKeyDown(KeyCode.E))
        {
            activated = true;
            energy2Model.SetActive(true); // Sadece açýlacak olan açýlýr

            SpawnLight();

            // 1 saniye sonra objeleri yok et ve obj3 aktif et
            Invoke(nameof(FinishObjects), 1f);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            isPlayerNear = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            isPlayerNear = false;
    }

    private void FinishObjects()
    {
        Destroy(energy1Model);
        Destroy(energy3Model);
        Destroy(obj2);

        if (obj3 != null)
            obj3.SetActive(true);
    }

    private void SpawnLight()
    {
        GameObject lightObj = Instantiate(lightPrefab, transform.position, Quaternion.identity);
        Light2D lightComp = lightObj.GetComponent<Light2D>();

        if (lightComp != null)
            StartCoroutine(FadeLight(lightComp));
    }

    private System.Collections.IEnumerator FadeLight(Light2D lightComp)
    {
        yield return new WaitForSeconds(lightDuration);

        float startIntensity = lightComp.intensity;
        float t = 0;

        while (t < fadeTime)
        {
            t += Time.deltaTime;
            lightComp.intensity = Mathf.Lerp(startIntensity, 0, t / fadeTime);
            yield return null;
        }

        Destroy(lightComp.gameObject);
    }
}
