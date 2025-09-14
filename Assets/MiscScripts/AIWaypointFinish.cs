using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.Vehicles.Car;

public class AIWaypointFinish : MonoBehaviour
{
    public RaceControl raceControl;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {

        if (other.GetComponent<AIType>() != null)
        {
            raceControl.AIFinish();
        }
    }
}
