using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class EnemyFollow2D_Damage_Spike : MonoBehaviour
{
    public Transform player;
    public float chaseRange = 10f;
    public float stopDistance = 5f;
    public float moveSpeed = 3f;
    public float damageDelay = 3f; // Her hasar arasý süre
    public int health = 3;         // Düþmanýn caný

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator anim;
    private float startY;

    private bool canDamage = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        startY = rb.position.y;

        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }

    void FixedUpdate()
    {
        if (player == null) return;

        Vector2 playerPos2D = player.position;
        float distance = Vector2.Distance(rb.position, playerPos2D);

        if (distance > chaseRange)
        {
            anim.SetBool("isWalking", false);
            anim.SetBool("isAttacking", false);
        }
        else if (distance > stopDistance)
        {
            anim.SetBool("isWalking", true);
            anim.SetBool("isAttacking", false);

            Vector2 direction = (playerPos2D - rb.position).normalized;
            Vector2 newPos = rb.position + direction * moveSpeed * Time.fixedDeltaTime;
            newPos.y = startY;
            rb.MovePosition(newPos);

            if (sr != null)
                sr.flipX = direction.x < 0;
        }
        else
        {
            anim.SetBool("isWalking", false);
            anim.SetBool("isAttacking", true);

            if (canDamage)
            {
                canDamage = false;
                StartCoroutine(DelayedDamage());
            }
        }
    }

    private IEnumerator DelayedDamage()
    {
        yield return new WaitForSeconds(damageDelay);

        Spike spikeScript = FindFirstObjectByType<Spike>();
        if (spikeScript != null)
        {
            spikeScript.Healtvalue--;
            FindObjectOfType<DamageFlash>().ShowDamage();
        }

        canDamage = true;
    }

    // ================== BURADA YENÝ KISIM ==================
    public void TakeDamage(int amount)
    {
        health -= amount;
        if (health <= 0)
            Die();
    }

    private void Die()
    {
        // Spawner’a haber gönder
        EnemyActivatorSequence spawner = FindFirstObjectByType<EnemyActivatorSequence>();
        if (spawner != null)
            spawner.EnemyDied();

        Destroy(gameObject); // Düþmaný yok et
    }
}
