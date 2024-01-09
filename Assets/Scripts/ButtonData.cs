using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ButtonData : MonoBehaviour
{
    public GameObject InputPanel;
    public GameObject hint;
    const int buttonPopupOff = -6000;
    const int buttonPopupOn = 1660;
    public int column;
    public int row;
    public GameObject input1;
    public GameObject input2;
    public List <string> answers= new List<string>();
    public string hintTxt;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ButtonClick()
    {
        InputPanel.transform.position = new Vector3(InputPanel.transform.position.x,buttonPopupOn ,InputPanel.transform.position.z);
        hint.GetComponent<TMP_Text>().text = hintTxt;
        ButtonGuess.button = this;

    }
}
