using System.Collections;
using UnityEngine;

public class Bell : MonoBehaviour
{
    [Header("Animation Variables")]
    [SerializeField] float travelDepthWhenClicked, timeToTravelBack;
    [SerializeField] Transform bellTop;
    private Vector3 bellTopRestPosition;
    [Header("Functionality Variables")]
    private bool bellAlreadyRung = false;
    private Coroutine bellRingRoutine;
    private void OnEnable()
    {
        bellTopRestPosition = bellTop.position;
    }
    private void OnMouseDown()
    {
        CallCandidate();
        PlayBellAnimation();
        PlayRingSound();
    }
    public void CallCandidate()
    {
        if (!bellAlreadyRung) CandidateMovement.OnCallCandidateToWindow?.Invoke();

        bellAlreadyRung = true;
    }
    private void PlayBellAnimation()
    {
        if (bellRingRoutine != null) StopCoroutine(bellRingRoutine);
        bellRingRoutine = StartCoroutine(BellAnimationRoutine());
    }
    private IEnumerator BellAnimationRoutine()
    {
        bellTop.position = bellTopRestPosition + Vector3.down * travelDepthWhenClicked;
        float timePassed = 0;
        while (timePassed < timeToTravelBack)
        {
            bellTop.position = Vector3.Lerp(bellTopRestPosition + (Vector3.down * travelDepthWhenClicked), bellTopRestPosition, (timePassed / timeToTravelBack));
            timePassed += Time.deltaTime;
            yield return null;
        }
    }
    private void PlayRingSound()
    {
        //TODO: implement sound effect here
    }
    
}
