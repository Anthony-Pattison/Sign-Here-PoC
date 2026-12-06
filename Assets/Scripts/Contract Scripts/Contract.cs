using TMPro;
using UnityEngine;

public class Contract : MonoBehaviour
{

    [Header("Candidate Object")]
    [SerializeField] CandidateObject _candidateObject;

    [Header("Contract References")]
    [SerializeField] TextMeshProUGUI _candidateName;
    [SerializeField] TextMeshProUGUI _candidatePay;
    [SerializeField] TextMeshProUGUI _candidateLength;
    [SerializeField] TextMeshProUGUI _candidateBenefit;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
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
