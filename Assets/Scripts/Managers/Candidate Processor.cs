using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class CandidateProcessor : MonoBehaviour
{
    public static CandidateProcessor instance;
    [SerializeField] CandidateObject _currentCandidate;
    [SerializeField] ContractProcesser _processer;

    public UnityEvent<CandidateObject> UE_newCandidate;
    public UnityEvent<candidateState> UE_changeCandidateState;
    public float satisfactionValue;

    [Header("debuging")]
    [SerializeField] candidateState triggerState;
    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        _processer.UE_presentContract.AddListener(validateContract);
        _processer.UE_contractValueChange.AddListener(validateContract);
        UE_newCandidate?.Invoke(_currentCandidate);
    }

    private void OnValidate()
    {
        setCandidate(_currentCandidate);
    }
    [ContextMenu("Trigger state")]
    public void triggerStart()
    {
        UE_changeCandidateState.Invoke(triggerState);
    }

    public void setCandidate(CandidateObject newCandidate)
    {
        UE_newCandidate?.Invoke(newCandidate);
    }

    private void validateContract(ContractVariables incomingContract)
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

    public bool accepted()
    {
        return satisfactionValue >= 1;
    }
    public CandidateObject getCurrentCandidate()
    {
        return _currentCandidate;
    }
}
