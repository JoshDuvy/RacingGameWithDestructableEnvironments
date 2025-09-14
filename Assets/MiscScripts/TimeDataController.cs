using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "timeData", menuName = "ScriptableObjects/timeDataController", order = 1)]
public class TimeDataController : ScriptableObject
{
    //set fastest time in inspector, this is needed for level unlock, create new data object per level
    public float playerFastestTime = 0.0F;
    public float defaultFastestTime;
    public float unlockTime;
    public bool playerFinishPosition;

    public void SetTime(float completitionTime, bool finishPosition)
    {
        playerFinishPosition = finishPosition;
        if (playerFastestTime >= completitionTime)
        {
            playerFastestTime = completitionTime;
        }
    }
}