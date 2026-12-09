using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class CandidateMovement : MonoBehaviour
{
    [SerializeField] Transform windowPosition, leavePosition;
    [SerializeField] float timeToReachPosition;
    public static Action OnBellRing, OnEvaluateContract;
    private float timePassed;
    private void OnEnable()
    {
        OnBellRing = () =>
        {
            StartWalking(windowPosition.position);
            ClearAction(OnBellRing);
        };
        OnEvaluateContract = () => {
            StartWalking(leavePosition.position);
            ClearAction(OnEvaluateContract);
        };
    }
    private void StartWalking(Vector3 destination)
    {
        Debug.Log("Called walking");
        StartCoroutine(MoveCandidateToPosition(destination));
    }
    private IEnumerator MoveCandidateToPosition(Vector3 destination)
    {
        Vector3 startPos = transform.position;
        timePassed = 0;
        while(timePassed < timeToReachPosition)
        {
            timePassed += Time.deltaTime;

            transform.position = Vector3.Lerp(startPos, destination, timePassed/timeToReachPosition);
            yield return null;
        }
    }
    private void ClearAction(Action _action)
    {
        Debug.Log("Called clear event");
        _action = null;
    }
}
