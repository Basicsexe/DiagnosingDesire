using UnityEngine;
using System.Collections;
using UnityEngine.Networking;
using System;


public class PatriotAIHandler : PatriotAIClient
{

    public GameObject textObject;
    public DateScript dateScript;

    void Start()
    {
        if (dateScript == null)
        {
            dateScript = FindObjectOfType<DateScript>();
            if (dateScript == null)
                Debug.LogWarning("DateScript not assigned on PatriotAIHandler and none found in scene.");
        }

        string staringMessage = "The past events were " + GlobalVars.progressLog + ". You are ";

        string characterName = "";
        if (GlobalVars.currentPerson == 0)
        {
            characterName = "House";
        }
        else if (GlobalVars.currentPerson == 1)
        {
            characterName = "Wilson";
        }
        else if (GlobalVars.currentPerson == 2)
        {
            characterName = "Cameron";
        }
        else if (GlobalVars.currentPerson == 3)
        {
            characterName = "Foreman";
        }
        else if (GlobalVars.currentPerson == 4)
        {
            characterName = "Chase";
        }

        staringMessage += characterName + " ";

        staringMessage += "and you are currently doing a" + GlobalVars.whereUAre;

        Ask(staringMessage);
    }

    public void Ask(string q) => CallAsk(q);

    protected override void OnAskResponse(AskResponse response)
    {
        Debug.Log("AI: " + (response?.result?.response ?? "<null>"));
        if (response == null)
        {
            Debug.LogError("OnAskResponse: response is null");
            return;
        }
        if (response.result == null)
        {
            Debug.LogError("OnAskResponse: response.result is null");
            return;
        }

        string respText = response.result.response ?? "";
        string[] messageComponents = respText.Split('|');

        string spriteName = "neutral";
        string messageString = respText;
        int deltaLove = 0;
        bool goodbye = false;

        if (respText.Length >= 3 && respText.Substring(0, 3).ToLower() == "bye")
        {
            respText = respText.Substring(4);
            messageComponents = respText.Split('|');
            
                Debug.Log("working");
                spriteName = messageComponents[0];
                messageString = messageComponents[1].Trim('"');
                int.TryParse(messageComponents[2], out deltaLove);

                dateScript.leaveDate();
                if (GlobalVars.currentPerson == 0)
                {
                    GlobalVars.houseAttraction += deltaLove;
                }
                else if (GlobalVars.currentPerson == 1)
                {
                    GlobalVars.wilsonAttraction += deltaLove;
                }
                else if (GlobalVars.currentPerson == 2)
                {
                    GlobalVars.cameronAttraction += deltaLove;
                }
                else if (GlobalVars.currentPerson == 3)
                {
                    GlobalVars.foremanAttraction += deltaLove;
                }
                else if (GlobalVars.currentPerson == 4)
                {
                    GlobalVars.chaseAttraction += deltaLove;
                }
            
                
            
            else
            {
                Debug.LogWarning("OnAskResponse: malformed 'bye' response from AI: " + respText);
            }
        }
        else if (messageComponents.Length >= 2)
        {
            spriteName = messageComponents[0];
            messageString = messageComponents[1].Trim('"');
        }

        if (textObject == null)
        {
            Debug.LogError("textObject is not assigned on PatriotAIHandler (assign a UI Text or TextMeshProUGUI GameObject in the Inspector). Returning.");
            return;
        }

        // normalize spriteName
        spriteName = (spriteName ?? "").Trim();
        Debug.Log($"Parsed spriteName='{spriteName}' message='{messageString}'");

        switch (spriteName.ToLower())
        {
            case "angry":
                if (dateScript != null) dateScript.setAngry(); else Debug.LogError("DateScript reference is null — assign it in the Inspector or ensure one exists in the scene.");
                break;
            case "neutral":
                if (dateScript != null) dateScript.setNeutral(); else Debug.LogError("DateScript reference is null — assign it in the Inspector or ensure one exists in the scene.");
                break;
            case "love":
                if (dateScript != null) dateScript.setKawaii(); else Debug.LogError("DateScript reference is null — assign it in the Inspector or ensure one exists in the scene.");
                break;
            default:
                Debug.LogWarning($"Unknown sprite name '{spriteName}' in AI response. Expected 'angry', 'neutral', or 'happy'.");
                break;
        }

        var uiText = textObject.GetComponent<UnityEngine.UI.Text>();
        if (uiText != null)
        {
            uiText.text = messageString;
            return;
        }
        var tmpText = textObject.GetComponent<TMPro.TextMeshProUGUI>();
        if (tmpText != null)
        {
            tmpText.text = messageString;
            return;
        }
        Debug.LogError("textObject does not contain a UnityEngine.UI.Text or TMPro.TextMeshProUGUI component.");

        
    }

    protected override void OnSessionResponse(SessionResponse response)
    {
        Debug.Log("Session URL: " + response.result.url);
    }
}