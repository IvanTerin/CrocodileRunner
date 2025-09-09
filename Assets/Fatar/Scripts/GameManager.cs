using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] GameObject _mainMenu;
    [SerializeField] GameObject _inGameMenu;
    [SerializeField] TextMeshProUGUI _levelText;
    private int _level = 0;

    private void Start()
    {
        MainMenuActive();
    }

    public void Play()
    {
        _mainMenu.SetActive(false);
        _inGameMenu.SetActive(true);
        FindObjectOfType<PlayerBehviour>().Play();
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Confined;
    }

    public void MainMenuActive()
    {
        Debug.Log(_mainMenu is null);
        _mainMenu.SetActive(true);
        _inGameMenu.SetActive(false);
        FindObjectOfType<PlayerBehviour>().Stop();
        Cursor.visible = true;
    }

    public void NextLevel()
    {
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next < SceneManager.sceneCountInBuildSettings) {
            SceneManager.LoadScene(next); 
        }
    }

    public void StartLevel_1()
    {
        SceneManager.LoadScene(0);
    }
    public void StartLevel_2()
    {
        SceneManager.LoadScene(1);
    }
    public void StartLevel_3()
    {
        SceneManager.LoadScene(2);
    }
    public void StartLevel_4()
    {
        SceneManager.LoadScene(3);
    }
    public void StartLevel_5()
    {
        SceneManager.LoadScene(4);
    }
    public void StartLevel_6()
    {
        SceneManager.LoadScene(5);
    }
    public void StartLevel_7()
    {
        SceneManager.LoadScene(6);
    }
    public void StartLevel_8()
    {
        SceneManager.LoadScene(7);
    }
    public void StartLevel_9()
    {
        SceneManager.LoadScene(8);
    }
    public void StartLevel_10()
    {
        SceneManager.LoadScene(9);
    }
}
