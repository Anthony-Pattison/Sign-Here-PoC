using UnityEngine;

[CreateAssetMenu(fileName = "CandidateObject", menuName = "Scriptable Objects/CandidateObject")]
public class CandidateObject : ScriptableObject
{
    public string candidateName = "";

    [Header("Candidates contract terms")]
    public contractPay desiredPay = contractPay.None;
    public contractLength desiredLenght = contractLength.None;
    public contractBenefits desiredBenefits = contractBenefits.None;
    [Range(0,1)]
    public float desperationThreshold = 0.0f;

    public ContractVariables candidateVariables()
    {
        return new ContractVariables(desiredPay, desiredLenght, desiredBenefits);
    }
}
