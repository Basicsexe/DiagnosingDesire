using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class EndGame : MonoBehaviour
{
    public GameObject Screen;
    public GameObject endScreen;

    public TMP_Text char1;

    public TMP_Text char2;

    public TMP_Text char3;

    public TMP_Text char4;

    public TMP_Text char5;

    public GameObject lose;

    public GameObject win;
    public TMP_Text playerNameText; // Optional: Add a field for player name

    public void EndGameFunction()
    {
        Screen.SetActive(false);
        endScreen.SetActive(true);
        lose.SetActive(true);
        win.SetActive(false);
        UpdateEndGameText();
    }

    public void EndGameFunction2()
    {
        Screen.SetActive(false);
        endScreen.SetActive(true);
        lose.SetActive(false);
        win.SetActive(true);
        UpdateEndGameText();
    }

    private void UpdateEndGameText()
    {
        char1.text = GlobalVars.houseAttraction.ToString();
        char2.text = GlobalVars.wilsonAttraction.ToString();
        char3.text = GlobalVars.cameronAttraction.ToString();
        char4.text = GlobalVars.foremanAttraction.ToString();
        char5.text = GlobalVars.chaseAttraction.ToString();
        
     
    }
    

}
