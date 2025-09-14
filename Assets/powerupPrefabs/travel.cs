using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class travel : MonoBehaviour
{
    public float velo;
    // Start is called before the first frame update
    void Start()
    {
        Rigidbody missile = GetComponent<Rigidbody>();
        missile.velocity = transform.forward * velo;
    }

    // Update is called once per frame
    void Update()
    {
        Destroy(gameObject, 10);
    }
}
