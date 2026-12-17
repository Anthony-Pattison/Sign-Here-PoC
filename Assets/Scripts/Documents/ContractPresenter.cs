using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class ContractPresenter : MonoBehaviour
{
    [SerializeField] textWriter _textWriter;
    [SerializeField] CandidateMovement _candidateMovement;
    [SerializeField] SatisfactionBar _bar;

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

    Pay conPay;
    Length conLen;
    Benefits conBene;

    private void Start()
    {
        _bar.BarEnabled = () =>
        {
            TriggerBar();
        };
        _candidateProcesser.UE_NewCandidate.AddListener(setContractVaribles);
    }
    void TriggerBar()
    {
        conPay = (Pay)1;
        conLen = (Length)1;
        conBene = (Benefits)1;
        saifactionBarEvaluate();
    }
    public void payChange(int payIndex)
    {
        Debug.Log(payIndex);
        conPay = (Pay)payIndex + 1;
        saifactionBarEvaluate();
    }

    public void lengthChange(int lengthIndex)
    {
        Debug.Log(lengthIndex);
        conLen = (Length)lengthIndex + 1;
        saifactionBarEvaluate();
    }

    public void benefitsChange(int benefitsIndex)
    {
        Debug.Log(benefitsIndex);
        conBene = (Benefits)benefitsIndex + 1;
        saifactionBarEvaluate();
    }

    private void saifactionBarEvaluate()
    {
        _candidateProcesser.ValidateContract(getContract());
        _bar.UE_satisfactionBarChange.Invoke(_candidateProcesser.satisfactionValue);
    }
    private ContractVariables currentCandidateVaribles()
    {
        return _candidateProcesser.GetCurrentCandidate().candidateVariables();
    }

    public void endCandidate()
    {
        CandidateState state = CandidateState.None;

        if (CandidateProcessor.Instance.Accepted())
        {
            state = CandidateState.ExitDialogueSucceed;
        }
        else
        {
            state = CandidateState.ExitDialogueFail;
        }

        CandidateProcessor.Instance.UE_ChangeCandidateState.Invoke(state);
        StartCoroutine(text());
    }

    IEnumerator text()
    {
        while (!_textWriter.doneDisplaying)
        {
            yield return null;
        }
        _candidateMovement.HandleEvaluateContract();

    }

    public void confirmContract()
    {
        ContractVariables contractVariables = new ContractVariables(conPay, conLen, conBene);
        _contractProcesser.UE_presentContract.Invoke(contractVariables);
    }


    void setContractVaribles(CandidateData _candidateObject)
    {
        _candidateName.text = _candidateObject.candidateName;
        _candidateName.fontSize = 20;
        _candidatePay.text = _candidateObject.desiredPay.ToString();
        _candidateLength.text = _candidateObject.desiredLength.ToString();
        _candidateBenefit.text = _candidateObject.desiredBenefits.ToString();
    }
    public ContractVariables getContract()
    {
        return new ContractVariables(conPay, conLen, conBene);
    }
}
