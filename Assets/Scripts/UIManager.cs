
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine.SceneManagement;

public class UIManager : Singleton<UIManager>
{
    public GameObject guessUi;
    public TMP_Text lives;
    public TMP_Text completeCount;
    public int life =9;
    public int points = 0;
    public GameObject gameui;
    public GameObject endUi;
    public GameObject buttons;
    public GameObject listPkm;
    public GameObject listPkmUI;
    public GameObject row;
    public TMP_Text endPoint;
    public TMP_Text endUniquness;
    public DatabaseScriptable pokedex;




    public void turnOffUi()
    {
        guessUi.SetActive(false);
        listPkmUI.SetActive(false);
    
    }
    public void drawList()
    {
        listPkmUI.SetActive(true);
        foreach (Transform child in listPkm.transform)
        {
            Destroy(child.gameObject);
            // If you want immediate destruction, use DestroyImmediate(child.gameObject) instead
        }
        foreach (var pokemon in ButtonGuess.button.answers)
        {
            pkmToSave pkmn = pokedex.Pokedex.FirstOrDefault(pk => pk.name == pokemon);
            GameObject newPokemonObject = Instantiate(row, listPkm.transform);
            TMP_Text textComponent = newPokemonObject.GetComponentInChildren<TMP_Text>();
            Image img = newPokemonObject.GetComponentInChildren<Image>();

            img.sprite = pkmn.img;

            // Capitalize the first letter of the Pokemon name
            string capitalizedPokemonName = QuizDataManager.CapitalizeFirstLetterAndReplace(pokemon);
            // Set the modified text to the TMP_Text component
            textComponent.text = capitalizedPokemonName;
        }

    }
    [Button("lose")]
    public void ShowEndUi()
    {
       
        endPoint.text= points.ToString();
        endUniquness.text = "N.D";
        gameui.SetActive(false);
        endUi.SetActive(true);
        foreach (var item in buttons.GetComponentsInChildren<Button>())
        {
            item.interactable = true;
            item.onClick.AddListener(drawList);
        }
    }
    public void Reset()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void exit()
    {
        Destroy(OptionsSingleton.Instance.gameObject);
        SceneManager.LoadScene("MainMenu");


    }
    public void changeLife()
    {
        life -= 1;
        if (life <= 0 )
        {
           ShowEndUi();
        }
        lives.text= "Vite: "+ life.ToString()+ " /9";
    }
    public void addPoint() {
        points++;
        if (points >= 9)
        {
            ShowEndUi();
        }
        completeCount.text= "Completati: " + points.ToString()+ " /9";
    }
}
