using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class PatriotAIClient : MonoBehaviour
{
    [SerializeField] private string serverUrl = "http://localhost:3000";




    public void CallAsk(string question)
    {
        StartCoroutine(AskQuestion(question));
    }

    public void CreateSession()
    {
        StartCoroutine(SessionRequest());
    }

    private IEnumerator AskQuestion(string question)
    {
        var requestBody = new AskRequest { question = question };
        string jsonBody = JsonUtility.ToJson(requestBody);

        using (UnityWebRequest request = new UnityWebRequest($"{serverUrl}/ask", "POST"))
        {
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonBody);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.ConnectionError || 
                request.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError($"Ask Error: {request.error}");
            }
            else
            {
                var response = JsonUtility.FromJson<AskResponse>(request.downloadHandler.text);
                Debug.Log($"AI Response: {response.result.response}");
                OnAskResponse(response);
            }
        }
    }

    private IEnumerator SessionRequest()
    {
        using (UnityWebRequest request = new UnityWebRequest($"{serverUrl}/session", "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes("{}"));
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.ConnectionError || 
                request.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError($"Session Error: {request.error}");
            }
            else
            {
                var response = JsonUtility.FromJson<SessionResponse>(request.downloadHandler.text);
                Debug.Log($"Session Created: {response.result.url}");
                OnSessionResponse(response);
            }
        }
    }

    // Callback methods — override these in your game logic
    protected virtual void OnAskResponse(AskResponse response)
    {
        // Handle the AI response
    }

    protected virtual void OnSessionResponse(SessionResponse response)
    {
        // Handle the session creation
    }

    // Data classes for JSON serialization
    [System.Serializable]
    public class AskRequest
    {
        public string question;
    }

    [System.Serializable]
    public class AskResult
    {
        public bool success;
        public string url;
        public string response;
    }

    [System.Serializable]
    public class AskResponse
    {
        public bool ok;
        public AskResult result;
    }

    [System.Serializable]
    public class SessionResult
    {
        public bool success;
        public string url;
    }

    [System.Serializable]
    public class SessionResponse
    {
        public bool ok;
        public SessionResult result;
    }
}