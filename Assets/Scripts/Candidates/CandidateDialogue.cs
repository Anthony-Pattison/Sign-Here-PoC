using UnityEngine;
using UnityEngine.Events;
public enum CandidateState 
{
    None,
    WalkingUp,
    IntroducingDialogue,
    Waiting,
    ExitDialogueSucceed,
    ExitDialogueFail,
    Exiting,
}


public class CandidateDialogue : MonoBehaviour
{
    [SerializeField] CandidateState _currentState = (CandidateState)1;
    [SerializeField] textTestScript _textWritter;

    [Header("Text inputs")]
    [Tooltip("The text the candidate says when walking up to the player, if empty the")]
    [SerializeField] textDisplayManager _introText;
    [Tooltip("The text the candidate says when walking away from the player, if empty they say nothing")]
    [SerializeField] textDisplayManager _exitSucceedText;
    [Tooltip("The text the candidate says when walking away from the player, if empty they say nothing")]
    [SerializeField] textDisplayManager _exitFailedText;


    private void Start()
    {
       CandidateProcessor.Instance.UE_ChangeCandidateState.AddListener(TriggerDialuge);    
    }

    public void TriggerDialuge(CandidateState cs)
    {
        _currentState = cs;

        switch (cs)
        {
            case CandidateState.IntroducingDialogue:
                IntiTextDisplay(_textWritter, _introText);
                _currentState = CandidateState.Waiting;
                break;
            case CandidateState.ExitDialogueSucceed:
                IntiTextDisplay(_textWritter, _exitSucceedText);
                break;
            case CandidateState.ExitDialogueFail:
                IntiTextDisplay(_textWritter, _exitFailedText);
                break;
            default:
                Debug.Log($"Error with candidate {gameObject.name}, missing dialuge or sate case");
                break;
        }
    }

    void IntiTextDisplay(textTestScript textManager, textDisplayManager textContainer)
    {
        textManager.testText = textContainer;
        textManager.writeText();
    }
}
