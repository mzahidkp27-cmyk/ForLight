using UnityEngine;

public class EnemyMove : MonoBehaviour
{
    Rigidbody2D rb;
    [SerializeField] float Speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.AddForce (Vector2.left*Time.deltaTime*Speed);
        
    }
}
