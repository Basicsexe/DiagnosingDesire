using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScheduleManager : MonoBehaviour
{
    // Map character ids to names used elsewhere (0..4)
    public static readonly string[] CharacterNames = { "House", "Wilson", "Cameron", "Foreman", "Chase" };

    // Singleton instance
    public static ScheduleManager Instance { get; private set; }

    private static TMP_Text progressText;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Find the progress text field using the same method as ActivateGameObject
        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
        Debug.Log($"ScheduleManager Awake: Searching for progress text field among {allObjects.Length} objects.");
        GameObject textObj = null;
        foreach (GameObject go in allObjects)
        {
            if (go.name == "Progress List")
            {
                textObj = go;
                break;
            }
        }
        if (textObj != null)
        {
            Debug.Log("Found progress text field 'Progress List'.");
            progressText = textObj.GetComponent<TMP_Text>();
            if (progressText == null)
            {
                Debug.LogWarning("'Progress List' found but no TMPro.TextMeshProUGUI component.");
            }
        }
        else
        {
            Debug.LogWarning("Progress text field 'Progress List' not found in scene.");
        }
    }

    private class CharScheduleEntry
    {
        public int characterId; // 0..4
        public float duration; // seconds
        public float endTime; // computed
        public bool started;
        public bool completed;
    }

    private static List<CharScheduleEntry> entries = new List<CharScheduleEntry>();

    private class EventScheduleEntry
    {
        public string eventName;
        public string eventDescription;
        public float duration; // seconds
        public float endTime; // computed
        public bool completed;
    }

    private static List<EventScheduleEntry> eventEntries = new List<EventScheduleEntry>();


    private static int nextEntryId = 1;

    // pause state
    private static bool isPaused = false;
    private static float pauseStartTime = 0f;

    void Update()
    {
        // If paused, we don't advance timers here
        if (isPaused) return;

        for (int i = entries.Count - 1; i >= 0; i--)
        {
            var e = entries[i];
            if (e.completed) 
            {
                entries.RemoveAt(i);
                continue;
            }

            e.duration += Time.deltaTime;

            if (e.started && e.duration >= e.endTime)
            {
                e.completed = true;
                Debug.Log($"Schedule for character {e.characterId} completed");
                entries.RemoveAt(i); // remove immediately
            }
        }

        for (int i = 0; i < eventEntries.Count; ++i)
        {
            var e = eventEntries[i];
            if (e.completed) continue;

            e.duration += Time.deltaTime;

            if (e.duration >= e.endTime)
            {
                e.completed = true;
                switch(e.eventName.ToLower())
                {

                }
                PopupManager.ShowPopup(e.eventName, e.eventDescription);
                EnableDiagnosis(e.eventName);
                // Append to global progress log
                string trimmedEventName = e.eventName.EndsWith("result", System.StringComparison.OrdinalIgnoreCase) 
                    ? e.eventName.Substring(0, e.eventName.Length - "result".Length).Trim() 
                    : e.eventName;
                string line = "Event: " + trimmedEventName + " - Result: " + e.eventDescription + "\n";
                GlobalVars.progressLog += line;
                // Update the progress text field
                if (progressText != null)
                {
                    progressText.text = GlobalVars.progressLog;
                }
                Debug.Log($"Event schedule '{e.eventName}' completed");
            }
        }
        
        // Remove completed events from the list
        eventEntries.RemoveAll(e => e.completed);
    }

    private static void EnableDiagnosis(string eventName) {
        
        // Remove "result" from the end if present
        string trimmedName = eventName.EndsWith("result", System.StringComparison.OrdinalIgnoreCase) 
            ? eventName.Substring(0, eventName.Length - "result".Length).Trim() 
            : eventName;

        Debug.Log($"Enabling diagnosis for event '{trimmedName.ToLower()}'");
        switch (trimmedName.ToLower())
        {
            case "contrast agent scan":
                Debug.Log("Activating Still's Disease diagnosis");
                ActivateGameObject("Still's Disease");
                break;
            case "toxicology":
                DeactivateGameObject("Drug Abuse");
                break;
            case "ct - scan":
                DeactivateGameObject("Lung Cancer");
                break;
            case "lumbar punture":
                DeactivateGameObject("Lupus");
                break;
            case "x - ray":
                Debug.Log("Activating LCH diagnosis");
                ActivateGameObject("LCH");
                break;
            case "biopsy":
                ActivateGameObject("Alpha-1 Anittrypsin Deficency");
                break;
            case "search the home":
                ActivateGameObject("Bile Duct Cancer");
                break;
        }
    }

    // Add a schedule for a character by name. startDelaySeconds is delay from now (use 0 for immediate start).
    // durationMinutes: duration in minutes (e.g., 1 = 1 minute = 60 seconds).
    // Returns the entry id or -1 on error.
    public static int AddCharSchedule(string characterName, float durationMinutes)
    {
        if (string.IsNullOrEmpty(characterName)) return -1;
        
        int characterId = -1;
        for (int i = 0; i < CharacterNames.Length; ++i)
        {
            if (CharacterNames[i].ToLower() == characterName.Trim().ToLower())
            {
                characterId = i;
                break;
            }
        }
        
        if (characterId < 0)
        {
            Debug.LogError($"AddSchedule: unknown character name '{characterName}'");
            return -1;
        }

        float now = Time.time;
        var e = new CharScheduleEntry
        {
            characterId = characterId,
            endTime = durationMinutes * 60f,
            duration = 0,
            started = true,
            completed = false,
        };

        entries.Add(e);
        Debug.Log($"Added schedule for {CharacterNames[characterId]} ending at {e.endTime} for {e.duration}s");
        return 0; // Return 0 to indicate success (since we no longer use IDs)
    }

    // Overload: add by character id (for backwards compatibility). Returns entry id or -1 on error.
    public static int AddCharSchedule(int characterId, float durationMinutes)
    {
        if (characterId < 0 || characterId >= CharacterNames.Length)
        {
            Debug.LogError("AddSchedule: invalid characterId");
            return -1;
        }
        return AddCharSchedule(CharacterNames[characterId], durationMinutes);
    }

    // Returns true if the character currently has any active (started and not completed) schedule.
    public static bool IsCharacterBusy(int characterId)
    {
        if (characterId < 0 || characterId >= CharacterNames.Length) return false;
        foreach (var e in entries)
        {
            if (e.characterId != characterId) continue;
            if (e.completed) continue;
            if (e.started) return true; // started and not completed
        }
        return false;
    }

    public static bool IsCharacterBusy(string characterName)
    {
        if (string.IsNullOrEmpty(characterName)) return false;
        for (int i = 0; i < CharacterNames.Length; ++i)
        {
            if (CharacterNames[i].ToLower() == characterName.Trim().ToLower())
                return IsCharacterBusy(i);
        }
        return false;
    }

    public static int AddEventSchedule(string eventName, string eventDescription, float durationMinutes)
    {
        if (string.IsNullOrEmpty(eventName)) return -1;

        float now = Time.time;
        var e = new EventScheduleEntry
        {
            eventName = eventName,
            eventDescription = eventDescription,
            endTime = 5,//durationMinutes * 60f,
            duration = 0,
            completed = false,
        };

        eventEntries.Add(e);
        Debug.Log($"Added event schedule '{eventName}' ending at {e.endTime} for {e.duration}s");
        return 0; // Return 0 to indicate success
    }

    public static bool IsEventActive(string eventName)
    {
        if (string.IsNullOrEmpty(eventName)) return false;
        foreach (var e in eventEntries)
        {
            if (e.eventName.ToLower() != eventName.Trim().ToLower()) continue;
            if (e.completed) continue;
            return true; // active
        }
        return false;
    }

    // Pause all current timers. While paused, Update() will not progress entries.
    // This also records an offset so future start/end times are shifted by the pause duration.
    public static void PauseAll()
    {
        if (isPaused) return;
        isPaused = true;
        Debug.Log("CharacterScheduelHandler: Paused all schedules");
    }

    // Resume all timers, shifting start/end times by the pause duration.
    public static void ResumeAll()
    {
        if (!isPaused) return;

        isPaused = false;
        Debug.Log($"CharacterScheduelHandler: Resumed all schedules");
    }


    // Expose current schedules for debugging
    public static IReadOnlyList<object> GetSchedules()
    {
        var list = new List<object>();
        foreach (var e in entries)
            list.Add(new {e.characterId, character = CharacterNames[e.characterId], e.duration, e.endTime, e.started, e.completed });
        return list;
    }

    // Activate a GameObject by name (makes it visible)
    public static void ActivateGameObject(string objectName)
    {
        Debug.Log("In the stills disease part");
        if (string.IsNullOrEmpty(objectName))
        {
            Debug.LogWarning("ActivateGameObject: objectName is null or empty.");
            return;
        }

        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
        Debug.Log($"Searching for GameObject '{objectName}' among {allObjects.Length} objects.");
        GameObject obj = null;
        foreach (GameObject go in allObjects)
        {
            if (go.name == objectName)
            {
                obj = go;
                break;
            }
        }

        if (obj != null)
        {
            Debug.Log($"Found GameObject '{objectName}' to activate.");
            obj.SetActive(true);
            Debug.Log($"Activated GameObject '{objectName}'.");
        }
        else
        {
            Debug.LogWarning($"GameObject '{objectName}' not found in the scene.");
        }
    }

    // Deactivate a GameObject by name (makes it invisible)
    public static void DeactivateGameObject(string objectName)
    {
        if (string.IsNullOrEmpty(objectName))
        {
            Debug.LogWarning("DeactivateGameObject: objectName is null or empty.");
            return;
        }

        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
        GameObject obj = null;
        foreach (GameObject go in allObjects)
        {
            if (go.name == objectName)
            {
                obj = go;
                break;
            }
        }

        if (obj != null)
        {
            obj.SetActive(false);
            Debug.Log($"Deactivated GameObject '{objectName}'.");
        }
        else
        {
            Debug.LogWarning($"GameObject '{objectName}' not found in the scene.");
        }
    }
}
