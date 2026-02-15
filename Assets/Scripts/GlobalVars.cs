using UnityEngine;

public class GlobalVars : MonoBehaviour
{
    public static bool hasBeenLoaded = false;
    public static int currentPerson = 0;
    public static bool isHouseAvailable = true;
    public static int houseAttraction = 50;
    
    public static string whereUAre;

    public static bool isWilsonAvailable = true;
    public static int wilsonAttraction = 50;

    public static bool isCameronAvailable = true;
    public static int cameronAttraction = 50;

    public static bool isForemanAvailable = true;
    public static int foremanAttraction = 50;

    public static bool isChaseAvailable = true;
    public static int chaseAttraction = 50;

    public static int patientHealth = 50;
    
    public static string[] testedTreatments = new string[12];

    public static string progressLog = "";
    
}
