using UnityEngine;
using UnityEngine.SceneManagement;

public class DateScript : MonoBehaviour
{
    public GameObject house_n;
    public GameObject house_k;
    public GameObject house_a;
    public GameObject cameron_n;
    public GameObject cameron_k;
    public GameObject cameron_a;
    public GameObject wilson_n;
    public GameObject wilson_k;
    public GameObject wilson_a;
    public GameObject foreman_n;
    public GameObject foreman_k;
    public GameObject foreman_a;
    public GameObject chase_n;
    public GameObject chase_k;
    public GameObject chase_a;

    public GameObject dateUI;
    public GameObject dateEndUI;
    
    private void SafeSetActive(GameObject go, bool active, string name = null)
    {
        if (go != null)
        {
            go.SetActive(active);
        }
        else if (!string.IsNullOrEmpty(name))
        {
            Debug.LogWarning($"DateScript: '{name}' GameObject is not assigned.");
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (GlobalVars.currentPerson == 0)
        {
            SafeSetActive(house_n, true, nameof(house_n));
        }

        else if (GlobalVars.currentPerson == 1)
        {
            SafeSetActive(wilson_n, true, nameof(wilson_n));
        }

        else if (GlobalVars.currentPerson == 2)
        {
            SafeSetActive(cameron_n, true, nameof(cameron_n));
        }

        else if (GlobalVars.currentPerson == 3)
        {
            SafeSetActive(foreman_n, true, nameof(foreman_n));
        }

        else if (GlobalVars.currentPerson == 4)
        {
                SafeSetActive(chase_n, true, nameof(chase_n));
        }
    }

    public void setAllFalse()
    {
        SafeSetActive(house_n, false, nameof(house_n));
        SafeSetActive(house_k, false, nameof(house_k));
        SafeSetActive(house_a, false, nameof(house_a));
        SafeSetActive(cameron_n, false, nameof(cameron_n));
        SafeSetActive(cameron_k, false, nameof(cameron_k));
        SafeSetActive(cameron_a, false, nameof(cameron_a));
        SafeSetActive(wilson_n, false, nameof(wilson_n));
        SafeSetActive(wilson_k, false, nameof(wilson_k));
        SafeSetActive(wilson_a, false, nameof(wilson_a));
        SafeSetActive(foreman_n, false, nameof(foreman_n));
        SafeSetActive(foreman_k, false, nameof(foreman_k));
        SafeSetActive(foreman_a, false, nameof(foreman_a)); 
    }

    public void setKawaii()
    {
        setAllFalse();

        if (GlobalVars.currentPerson == 0)
        {
            SafeSetActive(house_k, true, nameof(house_k));
        }

        else if (GlobalVars.currentPerson == 1)
        {
            SafeSetActive(wilson_k, true, nameof(wilson_k));
        }

        else if (GlobalVars.currentPerson == 2)
        {
            SafeSetActive(cameron_k, true, nameof(cameron_k));
        }

        else if (GlobalVars.currentPerson == 3)
        {
            SafeSetActive(foreman_k, true, nameof(foreman_k));
        }

        else if (GlobalVars.currentPerson == 4)
        {
            SafeSetActive(chase_k, true, nameof(chase_k));
        }
    }

    public void setAngry()
    {

        setAllFalse();
        if (GlobalVars.currentPerson == 0)
        {
            SafeSetActive(house_a, true, nameof(house_a));
        }

        else if (GlobalVars.currentPerson == 1)
        {
            SafeSetActive(wilson_a, true, nameof(wilson_a));
        }

        else if (GlobalVars.currentPerson == 2)
        {
            SafeSetActive(cameron_a, true, nameof(cameron_a));
        }

        else if (GlobalVars.currentPerson == 3)
        {
            SafeSetActive(foreman_a, true, nameof(foreman_a));
        }

        else if (GlobalVars.currentPerson == 4)
        {
            SafeSetActive(chase_a, true, nameof(chase_a));
        }
    }

    public void setNeutral()
    {

        setAllFalse();  
        if (GlobalVars.currentPerson == 0)
        {
            SafeSetActive(house_n, true, nameof(house_n));
        }

        else if (GlobalVars.currentPerson == 1)
        {
            SafeSetActive(wilson_n, true, nameof(wilson_n));
        }

        else if (GlobalVars.currentPerson == 2)
        {
            SafeSetActive(cameron_n, true, nameof(cameron_n));
        }

        else if (GlobalVars.currentPerson == 3)
        {
            SafeSetActive(foreman_n, true, nameof(foreman_n));
        }

        else if (GlobalVars.currentPerson == 4)
        {
            SafeSetActive(chase_n, true, nameof(chase_n));
        }
    }   



    public void leaveDate()
    {
        Debug.Log("working");
        dateUI.SetActive(false);
        dateEndUI.SetActive(true);
    }

    public void returnToMenu()
    {
        SceneManager.LoadScene(2);
    }
}
