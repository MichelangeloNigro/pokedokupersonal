using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Networking;


public class MainMenuButtons : MonoBehaviour
{

    public void LoadSudoku()
    {
        //StartCoroutine(GetRequest("https://pokeapi.co/api/v2/pokemon-species/494/"));

        SceneManager.LoadScene("sudoku");
    }
    public void exit()
    {
        Application.Quit();
    }

}
