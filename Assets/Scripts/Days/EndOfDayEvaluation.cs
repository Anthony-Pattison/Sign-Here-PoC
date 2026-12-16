using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class EndOfDayEvaluation : MonoBehaviour
{
    [SerializeField] CanvasGroup Expenses, Income, NetChange;
    [SerializeField] Slider savingsBar;
    [SerializeField] float lingerTime, savingsBarStartAmount;
    [Header("Saivngs Bar Change Amounts")]
    [SerializeField] float expensesDecreaseAmount;
    [SerializeField] float incomeIncreaseAmount;
    private void OnEnable()
    {
        StartCoroutine(ShowCanvasGroupsInSequence());
    }
    private IEnumerator ShowCanvasGroupsInSequence()
    {
        Debug.Log("Coroutine running");
        savingsBar.gameObject.SetActive(true);
        yield return new WaitForSeconds(lingerTime);

        Expenses.alpha = 1;
        yield return ChangeSliderValue(expensesDecreaseAmount);

        Income.alpha = 1;
        yield return ChangeSliderValue(incomeIncreaseAmount);

        NetChange.alpha = 1;
    }
    private IEnumerator ChangeSliderValue(float changeAmount)
    {
        float timePassed = 0;
        float startValue = savingsBar.value;
        while (timePassed < lingerTime)
        {
            timePassed += Time.deltaTime;
            savingsBar.value = Mathf.Lerp(startValue, startValue + changeAmount, timePassed / lingerTime);
            yield return null;
        }
    }
}
