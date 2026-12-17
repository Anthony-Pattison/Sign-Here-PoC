using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class IncomeFloater : MonoBehaviour
{
    private float value;
    private Color color;
    [SerializeField] float distToFloatUp, animationTime, xOffset;
    private Slider savingsBar;
    private Transform savingsBarHandle;
    public UnityEvent UE_AnimationsToDoOnSpawn;
    public IncomeFloater(float _value, Color _color, Slider _savingsBar)
    {
        value = _value;
        color = _color;
        savingsBar = _savingsBar;
        savingsBarHandle = savingsBar.transform.GetChild(2).GetChild(0);
    }
    private void OnEnable()
    {
        GetComponent<TMP_Text>().text = ((value < 0)?"-$":"+$" )+ value;
        transform.position = savingsBarHandle.position + Vector3.right*xOffset;
        UE_AnimationsToDoOnSpawn.Invoke();
    }
    public void DoFloatRoutine()
    {
        StartCoroutine(FloatUpRoutine());
    }
    public void DoFadeRoutine()
    {
        StartCoroutine(FadeRoutine());
    }
    public void DoWiggleRoutine()
    {
        StartCoroutine(WiggleRoutine());
    }
    private IEnumerator FloatUpRoutine()
    {
        float timePassed = 0;
        Vector3 startPos = transform.position;
        while (timePassed < animationTime)
        {
            timePassed += Time.deltaTime;
            transform.position = Vector3.Lerp(startPos, startPos + Vector3.up * distToFloatUp, timePassed / animationTime);
            yield return null;
        }
    }
    private IEnumerator FadeRoutine()
    {
        float timePassed = 0;
        CanvasGroup _canvasGroup = GetComponent<CanvasGroup>();
        while (timePassed < animationTime)
        {
            timePassed += Time.deltaTime;
            _canvasGroup.alpha = Mathf.Lerp(1, 0, timePassed / animationTime);
            yield return null;
        }
    }
    private IEnumerator WiggleRoutine()
    {
        float timePassed = 0;
        while (timePassed < animationTime)
        {
            timePassed += Time.deltaTime;
            transform.position += Vector3.right * Mathf.Cos(timePassed);
            yield return null;
        }
    }

}
