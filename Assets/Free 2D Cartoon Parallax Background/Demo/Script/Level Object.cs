

using UnityEngine;
using UnityEngine.SceneManagement;
public class Level_ : MonoBehaviour
{
    public string nextLevel;
    public void MoveToNextLevel()
    {
        SceneManager.LoadScene(nextLevel);
    }
}
