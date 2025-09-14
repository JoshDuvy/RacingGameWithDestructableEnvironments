using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Experimental.UIElements;
using UnityEngine.Assertions.Must;


public class ButtonLevelTransitionTime : MonoBehaviour
{
    //Int value for destination level
    public int targetLevel;
    public bool unlocked;

    public Transform offScreen;

    //If level needs to be unlocked use refernce a data point
    public TimeDataController TimeData;

    private Vector3 offScreenVec;
    private Vector3 OnScreenVec;

    public void Clicked(int targetLevel)
    {
        //Check if level is unlocked
        if (TimeData.playerFastestTime >= TimeData.unlockTime)
        {
            unlocked = true;
        }

        //Load level if unlocked
        if (unlocked == true)
        {
            SceneManager.LoadScene(targetLevel);
        }
    }
     void Start()
    {
        offScreenVec = offScreen.GetComponent<RectTransform>().position;
        OnScreenVec = gameObject.GetComponent<RectTransform>().position;


    }
    void Update()
    {
        if (unlocked == true)
        {
            gameObject.GetComponent<RectTransform>().position = OnScreenVec;
        }
        if (unlocked == false)
        {
            gameObject.GetComponent<RectTransform>().position = offScreenVec;
        }
    }
}