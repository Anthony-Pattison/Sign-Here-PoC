using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class CandidateMovement : MonoBehaviour
{
    [SerializeField] ContractSender _contractSender;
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
            CandidateProcessor.instance.UE_changeCandidateState.Invoke(CandidateState.IntroducingDialogue);
            _contractSender.SendContract();
        } else
        {
            PlaceHolderData.Instance.CompleteDayUI();
        }
        
    }

    private void ClearAction(Action _action)
    {
        Debug.Log("Called clear event");
        _action = null;
    }
}
