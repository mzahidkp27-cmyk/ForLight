using UnityEngine;

public class PlayerAtack : MonoBehaviour
{
    [SerializeField] GameObject enemy;   // Saldýrýlacak düþman
    [SerializeField] AudioSource kýlýc;
    
    // Kýlýç sesi
    int healt = 5;                        // Enemy caný

    bool control = false;                 // Düþmana temas edildi mi?

    private void Update()
    {
        // Fare týklayýnca kýlýç sesi çal
        if (Input.GetMouseButtonDown(0))
        {
            kýlýc.Play();

            // Düþmana yakýnsa can azalt
            if (control)
            {
                healt--;

                // Can 0 ise düþmaný yok et
                if (healt < 1 && enemy != null)
                {
                    
                    Invoke("desdjx", 1);
                }
            }
        }
    }

    private void desdjx()
    {
        Destroy(enemy);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Player tag’i ile kontrol et
        if (collision.gameObject.tag == "Player")
        {
            control = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            control = false;
        }
    }
}
