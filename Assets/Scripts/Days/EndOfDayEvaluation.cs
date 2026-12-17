using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class EndOfDayEvaluation : MonoBehaviour
{
    [SerializeField] CanvasGroup Expenses, Income, NetChange;
    [SerializeField] Slider savingsBar;
    [SerializeField] float lingerTime, savingsBarStartAmount;
    [Header("Saivngs Bar Change Amounts")]
    [SerializeField] float expensesDecreaseAmount;
    [SerializeField] float incomeIncreaseAmount;
    [SerializeField] Button nextDayButton;
    [SerializeField] SatisfactionBar satisfactionBar;
    private void OnEnable()
    {
        StartCoroutine(ShowCanvasGroupsInSequence());
    }
    private IEnumerator ShowCanvasGroupsInSequence()
    {
        satisfactionBar.gameObject.SetActive(false);
        yield return new WaitForSeconds(1);

        Expenses.alpha = 1;
        yield return ChangeSliderValue(expensesDecreaseAmount);
        yield return new WaitForSeconds(1);
        Income.alpha = 1;
        yield return ChangeSliderValue(incomeIncreaseAmount);
        nextDayButton.interactable = true;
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
            if (Mouse.current.leftButton.wasPressedThisFrame) timePassed = lingerTime;
            yield return null;
        }
    }
}
