using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class breakerPowerUpScript : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Destroy(gameObject, 0.1F);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerStay(Collider other)
    {
        other.GetComponent<Rigidbody>().AddForce(90,90,0 * 2000.0f, ForceMode.Impulse);
    }
}
