using System;
using System.Collections;
using UnityEngine;

public class CandidateMovement : MonoBehaviour
{
    [SerializeField] Transform windowPosition, leavePosition;
    [SerializeField] float timeToReachPosition;
    public static Action OnBellRing, OnEvaluateContract;

    private float timePassed;
    private void OnEnable()
    {
        OnBellRing = () => StartWalking(windowPosition.position);
        OnEvaluateContract = () => StartWalking(leavePosition.position);
    }
    private void StartWalking(Vector3 destination)
    {
        StartCoroutine(MoveCandidateToPosition(destination));
    }
    private IEnumerator MoveCandidateToPosition(Vector3 destination)
    {
        Vector3 startPos = transform.position;
        timePassed = 0;
        while(timePassed < timeToReachPosition)
        {
            timePassed += Time.deltaTime;

            transform.position = Vector3.Lerp(startPos, destination, timePassed);
            yield return null;
        }
        
    }
}
