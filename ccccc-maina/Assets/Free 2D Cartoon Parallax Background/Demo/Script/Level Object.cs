

using UnityEngine;
using UnityEngine.SceneManagement;
public class Level_Object : MonoBehaviour
{
    public string nextlevel;
    public void MoveToNextLevel()
    {
        SceneManager.LoadScene(nextlevel);
    }
 
}


