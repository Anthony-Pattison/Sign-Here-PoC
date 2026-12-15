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
    float desperation = 0;
    float previousSas = 0f;
    Coroutine barChangeRoutine;

    private void Awake()
    {
        UE_satisfactionBarChange.AddListener(changeSasBar);
        _candidateProcesser.UE_NewCandidate.AddListener(setDesperation);
        setBarColor(_lowSatisfactionColor);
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
        HandleDesperation(desperation);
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
            _desperationBar.position = Vector3.Lerp(_desperationLow.position, _desperationHeight.position, t / 1);
            yield return null;
        }
    }

    IEnumerator changeValueDisplay(float value, Image background)
    {
        float t = previousSas;
        while (t < value)
        {
            t += .5f * Time.deltaTime;
            background.color = Color.Lerp(_lowSatisfactionColor, _highSatisfactionColor, t / desperation);
            background.fillAmount = t / 1;
            previousSas = value;
            if (t == value)
                StopCoroutine(barChangeRoutine);
            yield return null;
        }

        while (t > value)
        {
            t -= .5f * Time.deltaTime;
            background.color = Color.Lerp(_lowSatisfactionColor, _highSatisfactionColor, t / desperation);
            background.fillAmount = t / 1;
            previousSas = value;
            if (t == value)
                StopCoroutine(barChangeRoutine);
            yield return null;
        }
    }

}
