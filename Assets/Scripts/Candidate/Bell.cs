using System.Collections;
using UnityEngine;

public class Bell : MonoBehaviour
{
    [SerializeField] BellKnob _bellKnob;
    private void OnMouseDown()
    {
        _bellKnob.RingBell();
    }
    
}
