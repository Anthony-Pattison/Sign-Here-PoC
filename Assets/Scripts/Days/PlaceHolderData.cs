using UnityEngine;

public class PlaceHolderData : MonoBehaviour
{
    //Update Change Log if you make any changes to this script. Please include the date, time,
    //your name, and a brief description of the change made.

    //Change Log:
    // 2026/12/06 - 8:03PM - Aariz - Created script

    //Script Functionality:
    // Holds place holder data for the day finished script.
    public static PlaceHolderData Instance;

    [Header("References")]
    public GameObject[] UI;
    public DayFinished dayFinished;

    [Header("Variables")]
    public int reachedSalary;
    public int reachedBenefits;
    public int reachedLength;

    void Start()
    {
        Instance = this;
        //PLACEHOLDER DATA FOR NOW, WILL BE REPLACED WITH FINAL VALUES FROM OTHER SCRIPTS
        reachedSalary = 90; //$90k salary
        reachedBenefits = 2; // 2/3 benefits agreed on
        reachedLength = 12; // 12 month contract
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CompleteDayUI()
    {
        UI[0].SetActive(false);
        UI[1].SetActive(true);
        dayFinished.StartDailyScore();
    }
}
