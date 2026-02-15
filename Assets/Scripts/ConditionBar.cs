using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
public class ConditionBar : MonoBehaviour
{

    public GameObject conditionBar; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] TextMeshProUGUI conditionNum;

    Image image;
    void Start()
    {
        
        

        image = conditionBar.GetComponent<Image>();
        image.rectTransform.anchorMin = new Vector2(0.5f, 0);
        image.rectTransform.sizeDelta = new Vector2(125, (GlobalVars.patientHealth * 7));
        

    }

    // Update is called once per frame
    public void SetBar()
    {
        conditionBar.transform.localScale = new Vector2(100, (GlobalVars.patientHealth * 3) + 4);
    }
}
