using System;
using UnityEngine;

[Serializable]
public struct requiredTerm
{
    public Pay requredPay;
    public Length requredLength;
    public Benefits requredBenefits;
}

[CreateAssetMenu(fileName = "CandidateData", menuName = "Scriptable Objects/CandidateData")]
public class CandidateData : ScriptableObject
{
    public string candidateName = "";

    [Header("Candidates contract terms")]
    public Pay desiredPay;
    public Length desiredLength;
    public Benefits desiredBenefits;
    [Range(0,1)]
    public float desperationThreshold = 0.0f;
    [Header("Candidates required terms")]
    public requiredTerm neededTerms;

    public ContractVariables candidateVariables()
    {
        return new ContractVariables(desiredPay, desiredLength, desiredBenefits);
    }

    public ContractVariables requiredVariables()
    {
        return new ContractVariables(neededTerms.requredPay, neededTerms.requredLength, neededTerms.requredBenefits);
    }
   }
