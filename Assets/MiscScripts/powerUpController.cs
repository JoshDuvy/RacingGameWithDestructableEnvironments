using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityStandardAssets.Cameras;
using UnityEngine.SceneManagement;

public class powerUpController : MonoBehaviour
{
    //variables for junk capture
    private GameObject raycastHitObjects;
    public LayerMask absorbableObjects;
    public float junkLevel;

    //player car variable
    public GameObject playerCar;

    //transforms for player locations
    public Transform powerUpTransform;
    public Transform powerUpTransformBreaker;

    //missile gameobject
    public GameObject missile;

    //breaker powerup
    public GameObject breaker;

    //junklevel text
    public Text junkLevelText;
    public int currentLevel;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //update junk level text
        junkLevelText.text = "" + junkLevel;

        //end or restart level
        if (Input.GetButtonDown("r"))
        {
            SceneManager.LoadScene(currentLevel);
        }
        if (Input.GetButtonDown("esc"))
        {
            SceneManager.LoadScene(1);
        }

            //absorb gameobjects to generate power up abilities
            if (Input.GetButtonDown("space"))
        {
            RaycastHit colliderHit;
            if (Physics.Raycast(transform.position,
            transform.forward,
           out colliderHit,
            10.0f,
           absorbableObjects))
            {
                raycastHitObjects = colliderHit.collider.gameObject;
                if (raycastHitObjects.GetComponent<Rigidbody>().mass == 1)
                {
                    junkLevel += 20;
                }
                else
                {
                    junkLevel += raycastHitObjects.GetComponent<Rigidbody>().mass;
                }
                Destroy(colliderHit.collider.gameObject);
            }
        }
        //speed boost power up
        if (Input.GetButton("Fire1") == true && junkLevel > 0)
        {
            playerCar.GetComponent<Rigidbody>().AddForce(transform.forward * 100.0f, ForceMode.Impulse);
            junkLevel -= 1;
            //make camera trail player
            GameObject x = GameObject.FindGameObjectWithTag("MainCamera");
            x.GetComponent<AutoCam>().m_MoveSpeed = 10;
        }

        if (Input.GetButton("Fire1") == false)
        {

            GameObject x = GameObject.FindGameObjectWithTag("MainCamera");
            if (x.GetComponent<AutoCam>().m_MoveSpeed < 90)
            {
                x.GetComponent<AutoCam>().m_MoveSpeed += 1;
            }
        }

        //fire missiles
        if (Input.GetButtonDown("Fire2") == true && junkLevel > 19)
        {
            Instantiate(missile,
            powerUpTransform.position,
            Camera.main.transform.rotation);

            junkLevel -= 20;
        }
        //breaker power up
        if (Input.GetButtonDown("Fire3") == true && junkLevel > 39)
        {
            Instantiate(breaker,
            powerUpTransformBreaker.position,
            Camera.main.transform.rotation);

            junkLevel -= 40;
        }
    }
}
