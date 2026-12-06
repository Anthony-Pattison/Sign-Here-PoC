using TMPro;
using UnityEngine;

public class ContractPresenter : MonoBehaviour
{

    [Header("Candidate Object")]
    [SerializeField] CandidateObject _candidateObject;

    [Header("Contract References")]
    [Space(5.5f)]

    [Header("Dropdown Values")]
    [SerializeField] TMP_Dropdown _payDropdown;
    [SerializeField] TMP_Dropdown _lengthDropdown;
    [SerializeField] TMP_Dropdown _benefitsDropdown;

    [Header("Text for displaying")]
    [SerializeField] TextMeshProUGUI _candidateName;
    [SerializeField] TextMeshProUGUI _candidatePay;
    [SerializeField] TextMeshProUGUI _candidateLength;
    [SerializeField] TextMeshProUGUI _candidateBenefit;

    public void payChange(int payIndex)
    {
        Debug.Log(payIndex);
    }

    public void lengthChange(int lengthIndex)
    {
        Debug.Log(lengthIndex);
    }
    public void benefitsChange(int benefitsIndex)
    {
        Debug.Log(benefitsIndex);
    }

    private void OnValidate()
    {
        setContractVaribles();
    }
    void setContractVaribles()
    {
        _candidateName.text = _candidateObject.candidateName;
        _candidatePay.text = _candidateObject.desiredPay.ToString();
        _candidateLength.text = _candidateObject.desiredLenght.ToString();
        _candidateBenefit.text = _candidateObject.desiredBenefits.ToString();
    }
}
