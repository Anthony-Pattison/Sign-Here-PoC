using UnityEngine;

[CreateAssetMenu(fileName = "CandidateData", menuName = "Scriptable Objects/CandidateData")]
public class CandidateData : ScriptableObject
{
    public string candidateName = "";

    [Header("Candidates contract terms")]
    public Pay desiredPay = Pay.None;
    public Length desiredLength = Length.None;
    public Benefits desiredBenefits = Benefits.None;
    [Range(0,1)]
    public float desperationThreshold = 0.0f;

    public ContractVariables candidateVariables()
    {
        return new ContractVariables(desiredPay, desiredLength, desiredBenefits);
    }
}
