using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class SatisfactionBar : MonoBehaviour
{
    [SerializeField] CandidateProcessor _candidateProcesser;
    [SerializeField] Image _satisfactionBarImage;
    [SerializeField] Transform _desperationBar;
    [SerializeField] float _satisfactionValue;

    [SerializeField] Color _lowSatisfactionColor;
    [SerializeField] Color _highSatisfactionColor;

    public UnityEvent<float> UE_satisfactionBarChange;
    public UnityEvent<float> UE_setDesiredBar;

    [SerializeField] RectTransform _desperationHeight;
    [SerializeField] RectTransform _desperationLow;
    public Action BarEnabled;
    float desperation = 0;
    float previousSas = 0f;
    Coroutine barChangeRoutine;

    private void Awake()
    {
        UE_satisfactionBarChange.AddListener(changeSasBar);
        _candidateProcesser.UE_NewCandidate.AddListener(setDesperation);
        CandidateProcessor.Instance.UE_CandidateInteraction.AddListener(ShowSatisfactionBar);
        gameObject.SetActive(false);
        setBarColor(_lowSatisfactionColor);
    }
    private void OnEnable()
    {
        BarEnabled?.Invoke();
    }
    void ShowSatisfactionBar()
    {
        gameObject.SetActive(true);
        CandidateProcessor.Instance.UE_CandidateInteraction.RemoveListener(ShowSatisfactionBar);
    }
    void setBarColor(Color desiredColor)
    {
        _satisfactionBarImage.color = desiredColor;
    }
    void changeSasBar(float value)
    {
        value = Mathf.Clamp(value, 0, 1);
        barChangeRoutine = StartCoroutine(changeValueDisplay(value, _satisfactionBarImage));
    }
    private void setDesperation(CandidateData person)
    {
        desperation = person.desperationThreshold;
        _desperationBar.position = Vector3.Lerp(_desperationLow.position, _desperationHeight.position, _candidateProcesser.GetCurrentCandidate().desperationThreshold / 1);
    }

    public void HandleDesperation(float desperation)
    {
        StartCoroutine(setDesperation(desperation));
    }

    IEnumerator setDesperation(float value)
    {
        float t = 0;

        while (t < value)
        {
            t += .1f * Time.deltaTime;
            yield return null;
        }
    }

    IEnumerator changeValueDisplay(float value, Image background)
    {
        float t = previousSas;
        while (t < value)
        {
            t += .5f * Time.deltaTime;
            background.fillAmount = t / 1;
            background.color = (t<desperation)? _lowSatisfactionColor : _highSatisfactionColor;
            previousSas = value;
            if (t == value)
                StopCoroutine(barChangeRoutine);
            yield return null;
        }

        while (t > value)
        {
            t -= .5f * Time.deltaTime;
            background.fillAmount = t / 1;
            background.color = (t < desperation) ? _lowSatisfactionColor : _highSatisfactionColor;
            previousSas = value;
            if (t == value)
                StopCoroutine(barChangeRoutine);
            yield return null;
        }
    }

}
