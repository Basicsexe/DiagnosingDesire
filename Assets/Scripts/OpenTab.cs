using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
public class OpenTab : MonoBehaviour
{
    public int inputNum;
    public TextMeshProUGUI output;
    public GameObject CurrentTab;
    public string where;
    public TMP_Dropdown dropdown;

    public float duration;
    public float resultTime;
    public string result;

    int selected = 0;
    string option = "House";

    public void HandleInputData(int val)
    {
        string characterName = dropdown.options[val].text;
        // Remove strikethrough tags for the name check
        characterName = characterName.Replace("<s>", "").Replace("</s>", "");
        
        // Check if character is busy
        if (ScheduleManager.IsCharacterBusy(characterName))
        {
            Debug.LogWarning($"{characterName} is currently busy and cannot be selected.");
            dropdown.SetValueWithoutNotify(selected); // revert to previous selection
            return;
        }
        
        selected = val;
        option = characterName;
        Debug.Log("Selected: " + selected + ", Option: " + option);
    }
    public void TabOpen()
    {
        CurrentTab.SetActive(true);
        
        // Update dropdown options to show which characters are busy
        for (int i = 0; i < dropdown.options.Count && i < ScheduleManager.CharacterNames.Length; i++)
        {
            string characterName = ScheduleManager.CharacterNames[i];
            string displayText = characterName;
            
            if (ScheduleManager.IsCharacterBusy(characterName))
            {
                displayText = "<s>" + characterName + "</s>"; // strikethrough
            }
            
            dropdown.options[i].text = displayText;
        }
        dropdown.RefreshShownValue();
    }

    public void CloseTab()
    {
        CurrentTab.SetActive(false);
    }

    public void changeSend()
    {
        GlobalVars.whereUAre = where;
        // Use the selected option string (from dropdown) so selection can be changed by name
        string opt = (option ?? "").Trim().ToLower();
        if (ScheduleManager.IsCharacterBusy(opt)) return;
        switch (opt)
        {
            case "house":
                GlobalVars.currentPerson = 0;
                GlobalVars.isHouseAvailable = false;
                Debug.Log("House selected (by name)");
                ScheduleManager.AddCharSchedule("House", duration);
                break;
            case "wilson":
                GlobalVars.currentPerson = 1;
                GlobalVars.isWilsonAvailable = false;
                Debug.Log("Wilson selected (by name)");
                ScheduleManager.AddCharSchedule("Wilson", duration);
                break;
            case "cameron":
                GlobalVars.currentPerson = 2;
                GlobalVars.isCameronAvailable = false;
                Debug.Log("Cameron selected (by name)");
                ScheduleManager.AddCharSchedule("Cameron", duration);
                break;
            case "foreman":
                GlobalVars.currentPerson = 3;
                GlobalVars.isForemanAvailable = false;
                Debug.Log("Foreman selected (by name)");
                ScheduleManager.AddCharSchedule("Foreman", duration);
                break;
            case "chase":
                GlobalVars.currentPerson = 4;
                GlobalVars.isChaseAvailable = false;
                Debug.Log("Chase selected (by name)");
                ScheduleManager.AddCharSchedule("Chase", duration);
                break;
            default:
                // fallback to numeric selection if name doesn't match
                Debug.LogWarning($"Unrecognized option '{option}' — falling back to numeric selection {selected}.");
                if (selected >= 0 && selected <= 4)
                {
                    GlobalVars.currentPerson = selected;
                }
                break;

        }

        ScheduleManager.AddEventSchedule(where + " result", result, resultTime + duration);
        CurrentTab.SetActive(false);
        SceneManager.LoadScene(inputNum);
    }
}
