using System;
using UnityEngine;

public class ContractSender : MonoBehaviour
{
    [SerializeField] float force;
    public void SendContract()
    {
        GetComponent<Rigidbody>().AddForce(Vector3.left * force);
    }
}
