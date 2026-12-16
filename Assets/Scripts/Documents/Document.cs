using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Document : MonoBehaviour
{
    [SerializeField] Memo memoInfo;
    [SerializeField] Canvas documentCanvas;
    [SerializeField] TMP_Text textbox;
    private bool isOpen = false;
    [SerializeField] bool isContract;
    private void Start()
    {
        if(memoInfo != null)
        {
            textbox.text = memoInfo.Text.ToString();
        }
    }
    private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && !isOpen && !isContract) documentCanvas.enabled = false;
        isOpen = false;
    }
    private void OnMouseDown()
    {
        Debug.Log("Click detected");
        documentCanvas.enabled = true;
        isOpen = true;
    }

}
