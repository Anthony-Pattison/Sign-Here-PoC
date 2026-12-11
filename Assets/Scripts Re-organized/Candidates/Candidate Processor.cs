using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class CandidateProcessor : MonoBehaviour
{
    public static CandidateProcessor instance;
    [SerializeField] CandidateData _currentCandidate;
    [SerializeField] ContractProcesser _processer;

    public UnityEvent<CandidateData> UE_newCandidate;
    public UnityEvent<CandidateState> UE_changeCandidateState;
    public float satisfactionValue;

    [Header("debugging")]
    [SerializeField] CandidateState triggerState;
    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        _processer.UE_presentContract.AddListener(ValidateContract);
        UE_newCandidate?.Invoke(_currentCandidate);
    }

    private void OnValidate()
    {
        SetCandidate(_currentCandidate);
    }
    [ContextMenu("Trigger state")]
    public void TriggerState()
    {
        UE_changeCandidateState.Invoke(triggerState);
    }

    public void SetCandidate(CandidateData newCandidate)
    {
        UE_newCandidate?.Invoke(newCandidate);
    }

    public void ValidateContract(ContractVariables incomingContract)
    {
        ContractVariables candidatesVariables = new ContractVariables(_currentCandidate.desiredPay, _currentCandidate.desiredLenght, _currentCandidate.desiredBenefits);
        Debug.Log($"before math {candidatesVariables.payValue} {incomingContract.payValue}");

        float payValue = (int)incomingContract.payValue / (int)candidatesVariables.payValue;
        float lenValue = (int)incomingContract.lenValue / (int)candidatesVariables.lenValue;
        float beneValue = (int)incomingContract.beneValue / (int)candidatesVariables.beneValue;
        Debug.Log($"after math {payValue} {lenValue} {beneValue}");
        float finalEvaluation = (payValue + lenValue + beneValue) / 3;
        satisfactionValue = finalEvaluation;
    }
    public bool Accepted()
    {
        return satisfactionValue >= 1;
    }
    public CandidateData GetCurrentCandidate()
    {
        return _currentCandidate;
    }
}
