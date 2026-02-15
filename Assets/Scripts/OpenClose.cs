using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private Animator mAnimator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mAnimator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (mAnimator != null)
        {
            if (Input.GetKeyDown(KeyCode.O))
            {
                Debug.Log("Opening Folder");
                mAnimator.SetTrigger("Open");
            }

            if (Input.GetKeyDown(KeyCode.C))
            {
                Debug.Log("Closing Folder");
                mAnimator.SetTrigger("Close");
            }
            
        }

        

    }
}
