using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class DayFinished : MonoBehaviour
{
    //Update Change Log if you make any changes to this script. Please include the date, time,
    //your name, and a brief description of the change made.

    //Change Log:
    //2026/12/09 - 8:31PM - Aariz - Finished DailyScore coroutine: results pop in/out, move the slider, final score
    //2026/12/07 7:48PM - Aariz - Creating functionality for day complete bar
    // 2026/12/06 - 7:56PM - Aariz - Created script

    //Script Functionality:
    // When a day is finished, script will collect canidate final choices and cumulate values into a presented bar 
    // that shows player final results for the day. Script takes placeholder information from other scripts for now and waits for functionality
    //other scripts
    [SerializeField] string nextSceneName;

    [Header("References")]
    PlaceHolderData placeHolderData;

    [Header("UI")]
    public RectTransform[] shakeTexts; //The title text that says "Day Complete" at the top of the screen
    public float shakeDuration = 0.25f;
    public float punchScale = 1.1f;
    public Slider scoreBar; //The bar that fills as results are added
    public TMP_Text[] resultTexts; //3 texts on the left, in order: salary, benefits, length (show what was reached)
    public TMP_Text[] quotaTexts; //3 texts on the right, same order (show the quota)
    public TMP_Text scoreText; //Final number score shown at the end

    [Header("Variables")]
    int quotaSalary;

    int quotaBenefits;

    int quotaLength;

    void Start()
    {
        placeHolderData = GetComponent<PlaceHolderData>();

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

    public void StartDailyScore()
    {
        StartCoroutine(DailyScore());
    }

    public IEnumerator DailyScore()
    {
        Debug.Log("DayFinished: DailyScore started");

        //Stops with a clear message if something wasn't assigned in the Inspector
        if (scoreBar == null || scoreText == null || resultTexts.Length < 3 || quotaTexts.Length < 3)
        {
            Debug.LogError("DayFinished: assign scoreBar, scoreText, 3 resultTexts and 3 quotaTexts in the Inspector");
            yield break;
        }

        scoreBar.value = 0.5f; //Bar starts in the middle. Good results push it up, bad results pull it down
        scoreText.gameObject.SetActive(false);
        foreach (TMP_Text t in resultTexts) t.gameObject.SetActive(false);
        foreach (TMP_Text t in quotaTexts) t.gameObject.SetActive(false);

        yield return new WaitForSeconds(1f);

        //Title text shakes to start the screen
        foreach (RectTransform title in shakeTexts) StartCoroutine(Shake(title));

        yield return new WaitForSeconds(shakeDuration);

        //Each result pops in, moves the bar, then pops out. Order: salary, benefits, length
        yield return ShowResult(resultTexts[0], quotaTexts[0], "Salary", "$" + quotaSalary + "k", "$" + placeHolderData.reachedSalary + "k", quotaSalary, placeHolderData.reachedSalary);
        yield return ShowResult(resultTexts[1], quotaTexts[1], "Benefits", quotaBenefits + "/3", placeHolderData.reachedBenefits + "/3", quotaBenefits, placeHolderData.reachedBenefits);
        yield return ShowResult(resultTexts[2], quotaTexts[2], "Length", quotaLength + " months", placeHolderData.reachedLength + " months", quotaLength, placeHolderData.reachedLength);

        //Final number score based on where the bar ended up (0 - 1000)
        int finalScore = Mathf.RoundToInt(scoreBar.value * 1000f);
        scoreText.gameObject.SetActive(true);
        yield return Pop(scoreText.rectTransform, 0.4f, 0f, 1f);

        //Count the score up from 0
        float timer = 0f;
        while (timer < 1.5f)
        {
            timer += Time.deltaTime;
            scoreText.text = "SCORE: " + Mathf.RoundToInt(Mathf.Lerp(0, finalScore, timer / 1.5f));
            yield return null;
        }
        scoreText.text = "SCORE: " + finalScore;
        StartCoroutine(Shake(scoreText.rectTransform));
        StartCoroutine(EndDay());
    }

    //Shows one "quota vs reached" line, then adds its result to the bar
    IEnumerator ShowResult(TMP_Text text, TMP_Text quotaText, string label, string quotaString, string reachedString, int quota, int reached)
    {
        //Reached pops in first on the left and stays there
        text.color = Color.white;
        text.text = label + "\nReached: " + reachedString;
        text.gameObject.SetActive(true);
        yield return Pop(text.rectTransform, 0.4f, 0f, 1f); //Pop in

        yield return new WaitForSeconds(1f); //Pause, then the quota pops in on the right

        //Quota higher than reached = green (bar goes up), lower = red (bar goes down)
        bool good = quota >= reached;
        Color resultColor = good ? Color.green : Color.red;
        text.color = resultColor;
        quotaText.color = resultColor;
        quotaText.text = "\nQuota: " + quotaString; //Starts with a new line so it lines up with the reached line
        quotaText.gameObject.SetActive(true);
        StartCoroutine(Pop(quotaText.rectTransform, 0.4f, 0f, 1f));
        StartCoroutine(Shake(text.rectTransform)); //Reached text gives a little pop too

        //Bar moves by how far reached was from quota. Each result can move it up to 1/6 of the bar
        float change = Mathf.Clamp((float)(quota - reached) / quota, -1f, 1f) / 6f;
        if (quota == reached) change = 0.05f; //Hitting the quota exactly still gives the bar a small boost
        yield return MoveBar(scoreBar.value + change);

        yield return new WaitForSeconds(0.5f);
        StartCoroutine(Pop(quotaText.rectTransform, 0.3f, 1f, 0f)); //Pop out both
        yield return Pop(text.rectTransform, 0.3f, 1f, 0f);
        text.gameObject.SetActive(false);
        quotaText.gameObject.SetActive(false);
    }

    //Smoothly slides the bar to a new value
    IEnumerator MoveBar(float target)
    {
        float start = scoreBar.value;
        float timer = 0f;
        while (timer < 0.8f)
        {
            timer += Time.deltaTime;
            scoreBar.value = Mathf.Lerp(start, Mathf.Clamp01(target), timer / 0.8f);
            yield return null;
        }
        scoreBar.value = Mathf.Clamp01(target);
    }

    //Scales a UI element from one size to another, overshooting by punchScale on the way in
    IEnumerator Pop(RectTransform rect, float duration, float from, float to)
    {
        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration;
            float scale = Mathf.Lerp(from, to, t);
            if (to > from) scale += Mathf.Sin(t * Mathf.PI) * (punchScale - 1f); //Overshoot bounce when coming in
            rect.localScale = Vector3.one * scale;
            yield return null;
        }
        rect.localScale = Vector3.one * to;
    }

    //Quick little scale pop on a UI element, then back to normal
    IEnumerator Shake(RectTransform rect)
    {
        float timer = 0f;
        while (timer < shakeDuration)
        {
            timer += Time.deltaTime;
            rect.localScale = Vector3.one * (1f + Mathf.Sin(timer / shakeDuration * Mathf.PI) * (punchScale - 1f));
            yield return null;
        }
        rect.localScale = Vector3.one;
    }
    IEnumerator EndDay()
    {
        yield return new WaitForSeconds(3);
        if (nextSceneName != "") SceneManager.LoadScene(nextSceneName);
    }
}
