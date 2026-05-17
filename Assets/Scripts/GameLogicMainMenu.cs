using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameLogicMainMenu : MonoBehaviour
{
    public string goToGame;

    public void GameScene()
    {
        SceneManager.LoadScene("" + goToGame + "");
    }
}
