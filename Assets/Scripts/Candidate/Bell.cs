using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Bell : MonoBehaviour
{
    [SerializeField] float distToGoDownWhenClicked, animationTime;
    private Vector3 restPosition;
    private Coroutine bellPressCoroutine;

    private void Start()
    {
        restPosition = transform.position;
    }
    private void OnMouseDown()
    {
        if (bellPressCoroutine != null) StopCoroutine(bellPressCoroutine);
        bellPressCoroutine = StartCoroutine(BellPressedRoutine());
        CandidateMovement.OnBellRing?.Invoke();
    }
    private IEnumerator BellPressedRoutine()
    {
        transform.position = restPosition;
        float timePassed = 0;
        while(timePassed < animationTime/2)
        {
            transform.position = Vector3.Lerp(restPosition, restPosition + Vector3.down * distToGoDownWhenClicked, timePassed/(animationTime/2));
            timePassed += Time.deltaTime;
            yield return null;
        }
        while (timePassed < animationTime)
        {
            transform.position = Vector3.Lerp(restPosition + Vector3.down * distToGoDownWhenClicked, restPosition, timePassed/animationTime);
            timePassed += Time.deltaTime;
            yield return null;
        }
        this.enabled = false;
    }
}
