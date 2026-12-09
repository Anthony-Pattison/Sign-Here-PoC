using Unity.VisualScripting;
using UnityEngine;

public class Bell : MonoBehaviour
{
    private void Update()
    {
        
    }
    private void OnMouseDown()
    {
        CandidateMovement.OnBellRing.Invoke();
    }
}
