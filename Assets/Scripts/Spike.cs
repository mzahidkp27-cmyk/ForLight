using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class Spike : MonoBehaviour
{
    public int Healtvalue = 4;
    [SerializeField] Transform SpawnPos;
    [SerializeField] GameObject Player;
    [SerializeField] GameObject Healt1;
    [SerializeField] GameObject Healt2;
    [SerializeField] GameObject Healt3;
    [SerializeField] GameObject Healt4;
    [SerializeField] GameObject Gameover;
    

    private void Update()
    {
        if (Healtvalue == 4)
        {
            Debug.Log("Canfull");
        }
        if (Healtvalue == 3)
        {
            Healt1.SetActive(false);
        }
        if (Healtvalue == 2)
        {
            Healt2.SetActive(false);
        }
        if (Healtvalue == 1)
        {
            Healt3.SetActive(false);
        }
        if (Healtvalue == 0)
        {
            Healt4.SetActive(false);
            SceneManager.LoadScene(5);
            Debug.Log("GameOver");

            // burda artýk istersen sahneyi resetleyebilirsin
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Player.transform.position = SpawnPos.position;
            Healtvalue--;
            FindObjectOfType<DamageFlash>().ShowDamage();



        }
    }

  
}
