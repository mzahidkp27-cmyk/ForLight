using UnityEngine;

public class Destroyer : MonoBehaviour
{
    Spike spike;
    [SerializeField] GameObject Player;
    [SerializeField] Transform SpawnPos;
    private void Start()
    {
       spike = FindFirstObjectByType<Spike>();
    }
    private void Update()
    {
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Player.transform.position = SpawnPos.position;
            spike.Healtvalue--;
            FindObjectOfType<DamageFlash>().ShowDamage();
        }
    }
}
