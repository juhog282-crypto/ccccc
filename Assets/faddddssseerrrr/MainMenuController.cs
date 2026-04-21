using UnityEngine;



    public class MainMenuController : MonoBehaviour

    {
    public GameObject helpPanel;
   
    public void QuitGame()
        {
            Debug.Log("게임 종료 버튼이 클릭되었습니다.");
            Application.Quit();
        }
    public void OpenHelp()
    {
        helpPanel.SetActive(true);
    }

    
    public void CloseHelp()
    {
        helpPanel.SetActive(false);
    }
    
}

