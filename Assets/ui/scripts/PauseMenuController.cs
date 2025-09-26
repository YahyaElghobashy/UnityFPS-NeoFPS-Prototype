using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{
    // Start is called before the first frame update
    public Animator animator;
    public bool isPaused = false;

    void Update()
    {
        if (Input.GetKeyUp(KeyCode.Escape))
        {
            Pause();
        }
    }


    public void Pause()
    {
        Debug.Log("Okay");
        isPaused = animator.GetBool("isPaused");
        Debug.Log(isPaused);
        if (isPaused == true)
        {
            animator.SetBool("isPaused", false);
            Time.timeScale = 1;
        }
        else
        {
            animator.SetBool("isPaused", true);

            Time.timeScale = 0;
        }
    }
    public void onResumeClicked()
    {

        Time.timeScale = 1;
    }



    public void onReturnToMainMenu()
    {

        SceneManager.LoadScene("mainmenu");
        Time.timeScale = 1;


    }


    //Todo -- Add SceneName to reload it.

    public void onRestart(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }



}