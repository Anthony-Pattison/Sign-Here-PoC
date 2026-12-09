using TMPro;
using UnityEngine;

public class ContractPresenter : MonoBehaviour
{

    [Header("Candidate Object")]
    [SerializeField] CandidateProcessor _candidateProcesser;

    [Header("Contract References")]
    [Space(5.5f)]
    [SerializeField] ContractProcesser _contractProcesser;

    [Header("Dropdown Values")]
    [SerializeField] TMP_Dropdown _payDropdown;
    [SerializeField] TMP_Dropdown _lengthDropdown;
    [SerializeField] TMP_Dropdown _benefitsDropdown;

    [Header("Text for displaying")]
    [SerializeField] TextMeshProUGUI _candidateName;
    [SerializeField] TextMeshProUGUI _candidatePay;
    [SerializeField] TextMeshProUGUI _candidateLength;
    [SerializeField] TextMeshProUGUI _candidateBenefit;

    contractPay conPay;
    contractLength conLen;
    contractBenefits conBene;

    private void Start()
    {
        _candidateProcesser.UE_newCandidate.AddListener(setContractVaribles);
    }

    public void payChange(int payIndex)
    {
        Debug.Log(payIndex);
        conPay = (contractPay)payIndex + 1;
    }

    public void lengthChange(int lengthIndex)
    {
        Debug.Log(lengthIndex);
        conLen = (contractLength)lengthIndex + 1;
    }
    public void benefitsChange(int benefitsIndex)
    {
        Debug.Log(benefitsIndex);
        conBene = (contractBenefits)benefitsIndex + 1;
    }
    
    public void confirmContract()
    {
        ContractVariables contractVariables = new ContractVariables(conPay, conLen, conBene);
        _contractProcesser.UE_presentContract.Invoke(contractVariables);
    }

    
    void setContractVaribles(CandidateObject _candidateObject)
    {
        _candidateName.text = _candidateObject.candidateName;
        _candidatePay.text = _candidateObject.desiredPay.ToString();
        _candidateLength.text = _candidateObject.desiredLenght.ToString();
        _candidateBenefit.text = _candidateObject.desiredBenefits.ToString();
    }
}
