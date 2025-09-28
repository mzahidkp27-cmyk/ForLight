using UnityEngine;

public class EnemyAndPlayerCollision : MonoBehaviour
{
   
    Spike spike;
    [SerializeField] GameObject Player;
    [SerializeField] Transform SpawnPos;
    private void Start()
    {
        spike = FindFirstObjectByType<Spike>();
    }

    // Update is called once per frame
   
}
