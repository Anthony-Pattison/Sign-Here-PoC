using System.Xml.Serialization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class CandidateProcessor : MonoBehaviour
{
    public static CandidateProcessor Instance;
    [SerializeField] CandidateData _currentCandidate;
    [SerializeField] ContractProcesser _processer;

    public UnityEvent<CandidateData> UE_NewCandidate;
    public UnityEvent UE_CandidateInteraction;
    public UnityEvent<CandidateState> UE_ChangeCandidateState;
    public float satisfactionValue;

    [Header("debugging")]
    [SerializeField] CandidateState triggerState;
    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        _processer.UE_presentContract.AddListener(ValidateContract);
        UE_NewCandidate?.Invoke(_currentCandidate);
    }

    private void OnValidate()
    {
        SetCandidate(_currentCandidate);
    }
    [ContextMenu("Trigger state")]
    public void TriggerState()
    {
        UE_ChangeCandidateState.Invoke(triggerState);
    }

    public void SetCandidate(CandidateData newCandidate)
    {
        UE_NewCandidate?.Invoke(newCandidate);
    }

    public void ValidateContract(ContractVariables incomingTerms)
    {
        ContractVariables candidatesTerms = new ContractVariables(_currentCandidate.desiredPay, _currentCandidate.desiredLength, _currentCandidate.desiredBenefits);
        ContractVariables candidateNeededTerms = _currentCandidate.requiredVariables();

        Debug.Log($"before math {candidatesTerms.payValue} {incomingTerms.payValue}");

        if (!ChecKCandidateNeeds(candidateNeededTerms, incomingTerms))
        {
            satisfactionValue = 0;
            return;
        }

        float payValue = (float)incomingTerms.payValue / (float)candidatesTerms.payValue;
        float lenValue = (float)incomingTerms.lenValue / (float)candidatesTerms.lenValue;
        float beneValue = (float)incomingTerms.beneValue / (float)candidatesTerms.beneValue;
        Debug.Log($"after math {payValue} {lenValue} {beneValue}");
        float finalEvaluation = (payValue + lenValue + beneValue) / 3;
        satisfactionValue = finalEvaluation;
    }
    public bool Accepted()
    {
        return satisfactionValue >= _currentCandidate.desperationThreshold;
    }
    public CandidateData GetCurrentCandidate()
    {
        return _currentCandidate;
    }
    private bool ChecKCandidateNeeds(ContractVariables candidateRequirements, ContractVariables playerTerms)
    {
        if (candidateRequirements.beneValue > playerTerms.beneValue)
        {
            return false;
        }
        if (candidateRequirements.payValue > playerTerms.payValue)
        {
            return false;
        }
        if (candidateRequirements.lenValue > playerTerms.lenValue)
        {
            return false;
        }

        return true;
    }
}
