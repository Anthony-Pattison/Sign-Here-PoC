using System.Collections;
using UnityEngine;

public class DayFinished : MonoBehaviour
{
    //Update Change Log if you make any changes to this script. Please include the date, time,
    //your name, and a brief description of the change made.

    //Change Log:
    // 2026/12/06 - 7:56PM - Aariz - Created script

    //Script Functionality:
    // When a day is finished, script will collect canidate final choices and cumulate values into a presented bar 
    // that shows player final results for the day. Script takes placeholder information from other scripts for now and waits for functionality
    //other scripts

    [Header("References")]
    PlaceHolderData placeHolderData;

    [Header("Variables")]
    int quotaSalary;

    int quotaBenefits;

    int quotaLength;

    void Start()
    {
        placeHolderData.GetComponent<PlaceHolderData>();

        //---------------------------------------------------------------------------------------------------------
        //Determine the quotas for the day to see if player meets, lowballs, or exceeds the candidate's expectations
        //---------------------------------------------------------------------------------------------------------
        quotaBenefits = placeHolderData.reachedBenefits; //Same value, so player and candidate agree on benefits
        quotaLength = Mathf.CeilToInt(placeHolderData.reachedLength * 0.75f); // Makes desired length 75% of the reached length, making candidate get their deal over players shorter deal
        quotaSalary = Mathf.CeilToInt(placeHolderData.reachedSalary * 1.25f); //Candidate wants 25% more than the player offered, so player saves money
        //Mathf. ceil to int rounds up to nearest whole number
    }

    void Update()
    {
        
    }

    //public IEnumerator DailyScore()
    //{

    //}
}
