using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class SatisfactionBar : MonoBehaviour
{
    [SerializeField] Image _satisfactionBarImage;
    [SerializeField] float _satisfactionValue;

    [SerializeField] Color _lowSatisfactionColor;
    [SerializeField] Color _highSatisfactionColor;

    public static UnityEvent UE_satisfactionBarChange;

    [ContextMenu("changeValue")]
    void changeSasBar()
    {
        StartCoroutine(changeValueDisplay(_satisfactionValue, _satisfactionBarImage));
    }
    IEnumerator changeValueDisplay(float value, Image background)
    {
        float t = 0;
        
        while (t < value) 
        {
            t += .5f * Time.deltaTime;
            Debug.Log(t / 1);
            background.color = Color.Lerp(_lowSatisfactionColor, _highSatisfactionColor, t/1);
            yield return null;
        } 

    }

}
