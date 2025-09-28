using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyActivatorSequence : MonoBehaviour
{
    [Header("Spawner Ayarları")]
    public GameObject[] enemies;   // Düşman objelerini Inspector’a ekle
    public float interval = 5f;    // Kaç saniyede bir aktif olacak
    public string nextSceneName;   // Sonraki sahnenin adı

    private int currentIndex = 0;  // Hangi düşman sırada
    private float timer = 0f;      // Zaman sayacı
    private int aliveEnemies = 0;  // Şu anda yaşayan düşman sayısı

    void Start()
    {
        // Başlangıçta tüm düşmanlar kapalı
        foreach (var e in enemies)
            e.SetActive(false);
    }

    void Update()
    {
        // Eğer daha açılmamış düşman kaldıysa
        if (currentIndex < enemies.Length)
        {
            timer += Time.deltaTime;

            if (timer >= interval)
            {
                enemies[currentIndex].SetActive(true);
                aliveEnemies++; // Yaşayan düşman sayısını artır
                currentIndex++;
                timer = 0f;
            }
        }
    }

    // Bu metod EnemyFollow2D_Damage_Spike.Die() tarafından çağrılıyor
    public void EnemyDied()
    {
        aliveEnemies--;

        // Eğer açılacak düşman kalmadı ve yaşayan da kalmadı → sahne değiştir
        if (aliveEnemies <= 0 && currentIndex >= enemies.Length)
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
