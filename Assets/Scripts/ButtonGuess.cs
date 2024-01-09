using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ButtonGuess : MonoBehaviour
{
    public static ButtonData button;
    public TMP_Text PokemonName;
    public void tryGuess()
    {
       var txt=button.GetComponentInChildren<TMP_Text>(true);
        Debug.Log(button.name);
        if (button.answers.Contains(PokemonName.text.ToLower())) {
            Debug.Log("correct");
            button.GetComponentInChildren<TMP_Text>(true).text = PokemonName.text;
            button.GetComponent<Button>().interactable = false;
            UIManager.Instance.addPoint();
        }
        else
        {
            Debug.Log("wrong");
        }
        UIManager.Instance.turnOffUi();
        UIManager.Instance.changeLife();
    } 
}
