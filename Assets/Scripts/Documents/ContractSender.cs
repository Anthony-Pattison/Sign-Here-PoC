using System;
using UnityEngine;

public class ContractSender : MonoBehaviour
{
    [SerializeField] float force;
    private void Start()
    {
        CandidateProcessor.Instance.UE_CandidateInteraction.AddListener(SendContract);
    }
    public void SendContract()
    {
        GetComponent<Rigidbody>().AddForce(Vector3.left * force);
        CandidateProcessor.Instance.UE_CandidateInteraction.RemoveListener(SendContract);
    }
}
