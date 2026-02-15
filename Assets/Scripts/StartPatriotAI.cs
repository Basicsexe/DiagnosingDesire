using UnityEngine;
using System.Collections;
using UnityEngine.Networking;
using System;


public class StartPatriotAI : PatriotAIClient
{

    void Start() 
    {
        if (!GlobalVars.hasBeenLoaded)
        {
            GlobalVars.hasBeenLoaded = true;
            CreateSession();
        }
        
       
    } 

    protected override void OnSessionResponse(SessionResponse response)
    {
        Debug.Log("Session URL: " + response.result.url);
    }
}