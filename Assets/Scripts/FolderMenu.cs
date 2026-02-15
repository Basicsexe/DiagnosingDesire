using UnityEngine;
using UnityEngine.SceneManagement;
public class FolderMenu : MonoBehaviour
{
    //public Animator mAnimator;
    public GameObject folder;
    public GameObject folder1;
    public GameObject folder2;
    public GameObject folder3;

    public void OpenFolder1()
    {
        folder.SetActive(true);
        folder1.SetActive(true);
        folder2.SetActive(false);
        folder3.SetActive(false);
        
    }

    public void OpenFolder2()
    {
        folder.SetActive(true);
        folder1.SetActive(false);
        folder2.SetActive(true);
        folder3.SetActive(false);
        
    }

    public void OpenFolder3()
    {
        folder.SetActive(true);
        folder1.SetActive(false);
        folder2.SetActive(false);
        folder3.SetActive(true);
        
    }   

    public void Enter()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    
    
}
