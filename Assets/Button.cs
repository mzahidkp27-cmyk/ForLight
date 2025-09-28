using UnityEngine;
using UnityEngine.SceneManagement;

public class Button : MonoBehaviour
{
    public void click()
    {
        SceneManager.LoadScene(1);
    }
    public void click2()
    {
        SceneManager.LoadScene(2);

    }
    public void click3()
    {
        SceneManager.LoadScene(2);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created

}
