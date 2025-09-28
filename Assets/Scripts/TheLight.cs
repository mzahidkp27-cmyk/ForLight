using UnityEngine;
using UnityEngine.SceneManagement;

public class TheLight : MonoBehaviour
{
    [SerializeField] GameObject GameObject;
    [SerializeField] GameObject asdkja;
    [SerializeField] GameObject material;
    [SerializeField] GameObject Light;
    [SerializeField] GameObject LightLight; 
    [SerializeField] GameObject LightLightLight;
    [SerializeField] GameObject LightLightLight1;
    [SerializeField] Camera cam;
    bool control;
    int activescene;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        activescene = SceneManager.GetActiveScene().buildIndex;
    }

    // Update is called once per frame
    void Update()
    {
        if(control && Input.GetKeyDown(KeyCode.E))
        {
            LightLightLight1.SetActive(false);
            LightLightLight.SetActive(true);
            material.SetActive(true);
            Light.SetActive(true);
            GameObject.SetActive(false);
            asdkja.SetActive(false);
            LightLight.SetActive(false);
            cam.backgroundColor = Color.white;
            Invoke("asjbkdja", 1);
        }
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
    void asjbkdja()
    {
        SceneManager.LoadScene(activescene+1);
    }


}
