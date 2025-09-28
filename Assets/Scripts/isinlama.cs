using UnityEngine;
using UnityEngine.SceneManagement;

public class isinlama : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            SceneManager.LoadScene(6);
        }
    }

}
