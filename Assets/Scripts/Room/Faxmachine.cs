using System;
using System.Collections;
using UnityEngine;

public class Faxmachine : MonoBehaviour
{
    [SerializeField] Document memo;
    [SerializeField] float printTime, printDist, throwDist;
    public static Action<Document> OnPrintDocument;
    private Coroutine printingRoutine;
    private void OnEnable()
    {
        OnPrintDocument += HandlePrintDocument;
    }
    private void OnDisable()
    {
        OnPrintDocument -= HandlePrintDocument;
    }
    private void Start()
    {
        OnPrintDocument.Invoke(memo);
    }
    private void HandlePrintDocument(Document document)
    {
        if(printingRoutine != null)
        {
            Debug.Log("Already printing something");
        }
        printingRoutine = StartCoroutine(PrintOutDocument(document));
    }
    private IEnumerator PrintOutDocument(Document document)
    {
        Vector3 startPos = document.transform.position = transform.position;
        float currentTime = 0;
        Rigidbody docRB = document.GetComponent<Rigidbody>();
        while (currentTime < printTime)
        {
            currentTime += Time.deltaTime;
            document.transform.position = Vector3.Lerp(startPos, transform.right * printDist + startPos, (currentTime / printTime));
            docRB.linearVelocity = Vector3.zero;
            yield return null;
        }
        printingRoutine = null;
    }
}
