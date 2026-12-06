using System;
using UnityEngine;
using UnityEngine.Events;

public class ContractProcesser : MonoBehaviour
{
    [SerializeField] CandidateObject _currentCandidate;

    public UnityEvent UE_newCandidate;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void setCandidate(CandidateObject _newCandidate)
    {
        UE_newCandidate?.Invoke();
    }
}
