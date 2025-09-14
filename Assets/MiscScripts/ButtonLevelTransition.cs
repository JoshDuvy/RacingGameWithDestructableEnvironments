using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class ButtonLevelTransition : MonoBehaviour
{
    //Int value for destination level
    public int targetLevel;
    public bool unlocked;

    //If level needs to be unlocked use refernce a data point
    public TimeDataController TimeData;

    public Transform offScreen;
    private Vector3 offScreenVec;
    private Vector3 OnScreenVec;

    public void Clicked(int targetLevel)
    {
        //Check if level is unlocked
        if (TimeData.playerFinishPosition == true)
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
        if (TimeData.playerFinishPosition == true)
        {
            unlocked = true;
            gameObject.GetComponent<RectTransform>().position = OnScreenVec;
        }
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