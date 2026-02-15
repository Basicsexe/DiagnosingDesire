using UnityEngine;

public class NextPage : MonoBehaviour
{
    public GameObject page1;
    public GameObject page2;

    public GameObject folder;
    public GameObject WhiteBoard;
    public void ChangeScene()
    {
        page1.SetActive(false);
        page2.SetActive(true);
        WhiteBoard.SetActive(false);
        folder.SetActive(true);
    }

    public void Changeback()
    {
        page1.SetActive(true);
        page2.SetActive(false);
        WhiteBoard.SetActive(false);
        folder.SetActive(true);
    }

    public void toWhiteBoard()
    {
        page1.SetActive(false);
        page2.SetActive(false);
        WhiteBoard.SetActive(true);
        folder.SetActive(false);
    }

    public void leaveWhiteBoard()
    {
        page1.SetActive(false);
        page2.SetActive(true);
        WhiteBoard.SetActive(false);
        folder.SetActive(true);
    }

}
