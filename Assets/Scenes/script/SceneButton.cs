using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneButton : MonoBehaviour
{
    public void GoSelection()
    {
        SceneManager.LoadScene("selection");
    }

    public void GoTohome()
    {
        SceneManager.LoadScene("home");
    }
    
    
}