using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityStandardAssets.Vehicles.Car;
using UnityEngine.SceneManagement;

public class RaceControl : MonoBehaviour
{
    RaceState raceState;
    public GameObject playerCar;
    private bool finishPosition;

    //public text references
    public Text timeText;
    public Text resultText;

    //Save results
    public TimeDataController TimeControl;

    //Floats for player times
    public float startTime;
    enum RaceState
    {
        START,
        LAP1,
        LAP2,
        FINISHED
    };
    void Start()
    {
        StartCoroutine(startCountdown());
        raceState = RaceState.START;
    }
    IEnumerator startCountdown()
    {
        int countdown = 3;
        while (countdown > 0)
        {
            resultText.text = "" + countdown;
            countdown--;
            yield return new WaitForSeconds(1);
        }
        raceState = RaceState.LAP1;
        startTime = Time.time;
        resultText.text = "RACE";
        yield return new WaitForSeconds(1);
        resultText.enabled = false;

        //Start player car and AI cars
        
        playerCar.GetComponent<CarController>().enabled = true;
        GameObject[] AICars = GameObject.FindGameObjectsWithTag("AIPlayer");
        foreach (GameObject car in AICars)
        {
            car.GetComponent<CarAIControl>().enabled = true;
        }

    }
    IEnumerator endCountdown()
    {
        //end the game and return to menu
        int x = 3;
        while (x > 0)
        {
            yield return new WaitForSeconds(1);
            x -= 1;
        }
        SceneManager.LoadScene(1);
    }
    void Update()
    {
        if (raceState == RaceState.LAP1)
        {
            timeText.text = "" + (Time.time - startTime);

            GameObject[] Lap1Waypoints = GameObject.FindGameObjectsWithTag("Lap1Waypoints");
            foreach (GameObject waypoint in Lap1Waypoints)
            {
                waypoint.GetComponent<BoxCollider>().enabled = true;
                waypoint.GetComponent<MeshRenderer>().enabled = true;
            }
        }
        if (raceState == RaceState.LAP2)
        {
            timeText.text = "" + (Time.time - startTime);

            GameObject[] Lap2Waypoints = GameObject.FindGameObjectsWithTag("Lap2Waypoints");
            foreach (GameObject waypoint in Lap2Waypoints)
            {
                waypoint.GetComponent<BoxCollider>().enabled = true;
                waypoint.GetComponent<MeshRenderer>().enabled = true;
            }
        }
        if (raceState == RaceState.FINISHED)
        {
            TimeControl.SetTime(Time.time - startTime, finishPosition);
            resultText.enabled = true;
            if (finishPosition == true)
            {
                resultText.text = "WIN";
                
            }
            else
            {
                resultText.text = "LOSE";
            }
            StartCoroutine(endCountdown());
        }
    }
    public void WaypointHit()
    {

        GameObject[] Lap1WaypointS = GameObject.FindGameObjectsWithTag("Lap1Waypoints");
        GameObject[] Lap2WaypointS = GameObject.FindGameObjectsWithTag("Lap2Waypoints");
        //Debug.Log(Lap1WaypointS.Length);
        Debug.Log(Lap2WaypointS.Length);
        if (Lap1WaypointS.Length == 1)
        {
            raceState = RaceState.LAP2;
        }
        if (Lap2WaypointS.Length == 1)
        {
            if (raceState != RaceState.FINISHED)
            {
                finishPosition = true;
               
                raceState = RaceState.FINISHED;
                
            }
        }
    }
    public void AIFinish()
    {
        if (raceState != RaceState.FINISHED)
        {
            finishPosition = false;
            raceState = RaceState.FINISHED;
        }
    }
}
