using UnityEngine;

public class SimpleMove2D : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 10f;
    bool control = false;
    Animator animator;  
    Rigidbody2D rb;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Sa�sol hareket
        float move = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(move * speed, rb.linearVelocity.y);

        // Z�plama (Space)
        if (Input.GetKeyDown(KeyCode.Space) && control == true)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            control = false;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Zemin")
        {
            control = true;
        }
    }
}
