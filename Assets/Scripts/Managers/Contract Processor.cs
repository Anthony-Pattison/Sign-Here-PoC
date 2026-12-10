using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class ContractProcesser : MonoBehaviour
{
    CandidateObject _currentCandidate;

    public UnityEvent<ContractVariables> UE_presentContract;
    public UnityEvent<ContractVariables> UE_contractValueChange;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
   
}
