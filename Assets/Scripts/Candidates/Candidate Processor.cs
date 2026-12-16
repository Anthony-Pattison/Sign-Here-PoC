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

    public void ValidateContract(ContractVariables incomingContract)
    {
        ContractVariables candidatesVariables = new ContractVariables(_currentCandidate.desiredPay, _currentCandidate.desiredLength, _currentCandidate.desiredBenefits);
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
        return satisfactionValue >= _currentCandidate.desperationThreshold;
    }
    public CandidateData GetCurrentCandidate()
    {
        return _currentCandidate;
    }
}
