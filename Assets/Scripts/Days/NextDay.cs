using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NextDay : MonoBehaviour
{
    [SerializeField] string sceneToLoadTo;
    public void LoadNextDay()
    {
        SceneManager.LoadScene(sceneToLoadTo);
    }
}
