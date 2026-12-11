using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class CandidateMovement : MonoBehaviour
{
    [SerializeField] ContractSender _contractSender;
    [SerializeField] Transform windowPosition, leavePosition;
    [SerializeField] float timeToReachPosition;
    public static Action OnCallCandidateToWindow, OnEvaluateContract;
    private float timePassed;
    private void OnEnable()
    {
        OnCallCandidateToWindow = () =>
        {
            StartWalking(windowPosition.position);
        };
        OnEvaluateContract = () => {
            StartWalking(leavePosition.position);
        };
    }
    public void HandleEvaluateContract()
    {
        OnEvaluateContract?.Invoke();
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
        if (destination == windowPosition.position)
        {
            CandidateProcessor.Instance.UE_ChangeCandidateState.Invoke(CandidateState.IntroducingDialogue);
            _contractSender.SendContract();
        } else
        {
            PlaceHolderData.Instance.CompleteDayUI();
        }
    }
}
