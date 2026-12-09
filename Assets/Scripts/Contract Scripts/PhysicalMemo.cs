using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PhysicalMemo : MonoBehaviour
{
    [SerializeField] Memo memoInfo;
    [SerializeField] Canvas memoCanvas;
    [SerializeField] TMP_Text textbox;
    private bool justOpened = false;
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
        if (Mouse.current.leftButton.wasPressedThisFrame && !justOpened && !isContract) memoCanvas.enabled = false;
        justOpened = false;
    }
    private void OnMouseDown()
    {
        memoCanvas.enabled = true;
        justOpened = true;
    }

}
