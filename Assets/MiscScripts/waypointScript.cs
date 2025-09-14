using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class waypointScript : MonoBehaviour
{
    public RaceControl raceControl;
    // Start is called before the first frame update
    private void OnTriggerEnter(Collider other)
    {

            if (other.GetComponent<PlayerType>() != null)
            {
                DestroyObject(gameObject);
            raceControl.WaypointHit();
            }
        }
    }
