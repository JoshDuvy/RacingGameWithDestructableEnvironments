using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class timeRequiredTextScript : MonoBehaviour
{
    public TimeDataController TimeData;
    public Text self;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //Set self to be the players fastest time
        self.text = "" + (TimeData.playerFastestTime.ToString("0"));

    }
}
