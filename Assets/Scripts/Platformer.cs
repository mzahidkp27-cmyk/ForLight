using UnityEngine;

public class HorizontalPlatform : MonoBehaviour
{
    public float speed = 2f;      // Platform hýzý
    public float pointA = -3f;    // Baþlangýç X
    public float pointB = 3f;     // Bitiþ X
    private int direction = 1;    // 1 = saða, -1 = sola

    void Update()
    {
        // Platformu X ekseninde hareket ettir
        transform.position += Vector3.right * speed * direction * Time.deltaTime;

        // Hedefe ulaþtýysa yön deðiþtir
        if (transform.position.x >= pointB)
            direction = -1;
        else if (transform.position.x <= pointA)
            direction = 1;

        // Clamp ile sýnýrlarý güvenceye al
        float clampedX = Mathf.Clamp(transform.position.x, pointA, pointB);
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }
}
