using UnityEngine;
using UnityEngine.Events;

public class CandidateProcessor : MonoBehaviour
{
    [SerializeField] CandidateObject _currentCandidate;
    [SerializeField] ContractProcesser _processer;

    public UnityEvent<CandidateObject> UE_newCandidate;
    public float satisfactionValue;

    private void Start()
    {
        _processer.UE_presentContract.AddListener(validateContract);
    }

    private void OnValidate()
    {
        setCandidate();
    }

    public void setCandidate()
    {
        UE_newCandidate?.Invoke(_currentCandidate);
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
}
