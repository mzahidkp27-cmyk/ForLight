using Unity.Cinemachine;
using UnityEngine;

public class sarsıntı : MonoBehaviour
{
    CinemachineImpulseSource CinemachineImpulseSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CinemachineImpulseSource = GetComponent<CinemachineImpulseSource>();    
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            CinemachineImpulseSource.GenerateImpulse(0.1f);
        }
    }
}
