using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{

  public string chooseCharacterScene;
    // Start is called before the first frame update
    public void StartGame()
    {

    SceneManager.LoadScene("ChooseCharacters");
  }

    // Update is called once per frame
    void Update()
    {
        
    }

  public void QuitGame()
  {
    Application.Quit();
  }
}
