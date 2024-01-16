using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class ButtonGuess : MonoBehaviour
{
    public static ButtonData button;
    public TMP_Text PokemonName;
    public void tryGuess()
    {
        Debug.Log(button.name);
        if (button.answers.Contains(PokemonName.text.ToLower().Replace(" ", "-"))) {
            Debug.Log("correct");
            button.GetComponentInChildren<TMP_Text>(true).text = PokemonName.text;
            pkmToSave pkmn = UIManager.Instance.pokedex.Pokedex.FirstOrDefault(pk => pk.name == PokemonName.text.ToLower().Replace(" ", "-"));
            button.GetComponentsInChildren<Image>(true)[1].sprite = pkmn.img;
            button.GetComponentsInChildren<Image>(true)[1].color = Color.white;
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
