using UnityEngine;
using UnityEngine.Events;
public enum candidateState 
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
    [SerializeField] candidateState _currentState = (candidateState)1;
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
       CandidateProcessor.instance.UE_changeCandidateState.AddListener(triggerDialuge);    
    }

    public void triggerDialuge(candidateState cs)
    {
        _currentState = cs;

        switch (cs)
        {
            case candidateState.IntroducingDialogue:
                intiTextDisplay(_textWritter, _introText);
                _currentState = candidateState.Waiting;
                break;
            case candidateState.ExitDialogueSucceed:
                intiTextDisplay(_textWritter, _exitSucceedText);
                break;
            case candidateState.ExitDialogueFail:
                intiTextDisplay(_textWritter, _exitFailedText);
                break;
            default:
                Debug.Log($"Error with candidate {gameObject.name}, missing dialuge or sate case");
                break;
        }
    }

    void intiTextDisplay(textTestScript textManager, textDisplayManager textContainer)
    {
        textManager.testText = textContainer;
        textManager.writeText();
    }
}
