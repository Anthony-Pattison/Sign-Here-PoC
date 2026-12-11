using UnityEngine;
using System.Collections;
public class BellKnob : MonoBehaviour
{
    [SerializeField] float distToGoDownWhenClicked, animationTime;
    private Vector3 restPosition;
    private bool bellAlreadyRung = false;
    private Coroutine bellRingRoutine;
    private void Start()
    {
        restPosition = transform.position;
    }
    public void RingBell()
    {
        //implement sound effect here
        if(!bellAlreadyRung) CandidateMovement.OnBellRing?.Invoke();

        bellAlreadyRung = true;
        if (bellRingRoutine != null) StopCoroutine(bellRingRoutine);
        bellRingRoutine = StartCoroutine(BellPressedRoutine());
    }
    private IEnumerator BellPressedRoutine()
    {
        transform.position = restPosition + Vector3.down * distToGoDownWhenClicked;
        float timePassed = 0;
        while (timePassed < animationTime)
        {
            transform.position = Vector3.Lerp(restPosition + Vector3.down * distToGoDownWhenClicked, restPosition, timePassed / animationTime);
            timePassed += Time.deltaTime;
            yield return null;
        }
    }
}
