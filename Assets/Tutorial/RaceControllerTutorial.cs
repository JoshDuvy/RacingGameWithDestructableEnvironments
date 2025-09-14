using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityStandardAssets.Vehicles.Car;
using UnityEngine.SceneManagement;

public class RaceControllerTutorial : MonoBehaviour
{
    RaceState raceState;
    public GameObject playerCar;
    private bool finishPosition;

    //public text references
    public Text timeText;
    public Text resultText;
    public Text tutorialText;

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
        StartCoroutine(tutorialTextGenerator());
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
        int countdown = 3;
        while (countdown > 0)
        {
            yield return new WaitForSeconds(1);
        }
        SceneManager.LoadScene(0);
    }

    IEnumerator tutorialTextGenerator()
    {
        //display help to the users
        tutorialText.text = "Welcome To The Tutorial";
        yield return new WaitForSeconds(5);
        tutorialText.text = "Use WASD keys to Move Around";
        yield return new WaitForSeconds(5);
        tutorialText.text = "The Number at the top of the screen is your time";
        yield return new WaitForSeconds(5);
        tutorialText.text = "The number at the right of the car is the Junk Level";
        yield return new WaitForSeconds(5);
        tutorialText.text = "this value will drain to power your abilities";
        yield return new WaitForSeconds(5);
        tutorialText.text = "ram into builds to destroy them";
        yield return new WaitForSeconds(5);
        tutorialText.text = "picking up debris in close proximity using the SPACE key will increase your Junk Level";
        yield return new WaitForSeconds(10);
        tutorialText.text = "Left Mouse Button is a speed boost";
        yield return new WaitForSeconds(5);
        tutorialText.text = "Right Mouse Buttom Fires a Projectile which can damage buildings";
        yield return new WaitForSeconds(5);
        tutorialText.text = "Middle Mouse Button is a short range ram which causes heavy damage to buildings";
        yield return new WaitForSeconds(5);
        tutorialText.text = "Remeber all these abilities use the Junk Level, so refill it with space";
        yield return new WaitForSeconds(5);
        tutorialText.text = "Esc Key will end the Tutorial (and any level)";
        yield return new WaitForSeconds(5);
        tutorialText.text = "r key will restart the current level";
        yield return new WaitForSeconds(5);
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
                endCountdown();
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
