using System.Collections;
using UnityEngine;

public class Bell : MonoBehaviour
{
    [Header("Animation Variables")]
    [SerializeField] float travelDepthWhenClicked, timeToTravelBack;
    [SerializeField] Transform bellTop;
    private Vector3 restPosition;
    [Header("Functionality Variables")]
    private bool bellAlreadyRung = false;
    private Coroutine bellRingRoutine;
    private void OnEnable()
    {
        restPosition = bellTop.position;
    }
    public void RingBell()
    {
        //TODO: implement sound effect here
        if (!bellAlreadyRung) CandidateMovement.OnBellRing?.Invoke();

        bellAlreadyRung = true;
        if (bellRingRoutine != null) StopCoroutine(bellRingRoutine);
        bellRingRoutine = StartCoroutine(BellPressedRoutine());
    }
    private IEnumerator BellPressedRoutine()
    {
        bellTop.position = restPosition + Vector3.down * travelDepthWhenClicked;
        float timePassed = 0;
        while (timePassed < timeToTravelBack)
        {
            bellTop.position = Vector3.Lerp(restPosition + Vector3.down * travelDepthWhenClicked, restPosition, timePassed / timeToTravelBack);
            timePassed += Time.deltaTime;
            yield return null;
        }
    }
    private void OnMouseDown()
    {
        RingBell();
    }
}
