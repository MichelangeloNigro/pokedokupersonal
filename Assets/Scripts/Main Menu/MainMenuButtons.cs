using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Networking;


public class MainMenuButtons : MonoBehaviour
{
    public GameObject options;
    public GameObject main;
    public GameObject info;
    public void LoadSudoku()
    {
        //StartCoroutine(GetRequest("https://pokeapi.co/api/v2/pokemon-species/494/"));

        SceneManager.LoadScene("sudoku");
    }
    public void loadMain(){
        main.SetActive(true);
        options.SetActive(false);
        info.SetActive(false);

    }
    public void loadOptions()
    {
        main.SetActive(false);
        options.SetActive(true);
    }
    public void exit()
    {
        Application.Quit();
    }
    public void LoadInfo()
    {
        main.SetActive(false);
        info.SetActive(true);
    }
}
