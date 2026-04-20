using UnityEngine;



    public class MainMenuController : MonoBehaviour

    {
    public GameObject helpPanel;
    // 게임 나가기 버튼용 함수
    public void QuitGame()
        {
            Debug.Log("게임 종료 버튼이 클릭되었습니다.");
            Application.Quit();
        }
    public void OpenHelp()
    {
        helpPanel.SetActive(true);
    }

    // 도움말 닫기 버튼 (도움말 창 안의 X 버튼에 연결)
    public void CloseHelp()
    {
        helpPanel.SetActive(false);
    }
    
}

