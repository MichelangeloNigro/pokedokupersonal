using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AdaptivePerformance.Provider;

public class UIManager : Singleton<UIManager>
{
    public GameObject guessUi;
    public TMP_Text lives;
    public TMP_Text completeCount;
    public int life =9;
    public int points = 0;

    public void turnOffUi()
    {
        guessUi.transform.position=new Vector3 (guessUi.transform.position.x, -6000,guessUi.transform.position.z);
    }

    public void changeLife()
    {
        life -= 1;
        if (life <= 0 )
        {
            Debug.Log("you lost");
        }
        lives.text= "Vite: "+ life.ToString();
    }
    public void addPoint() {
        points++;
        if (points >= 9)
        {
            Debug.Log("you win");
        }
        completeCount.text= "Completati: " + points.ToString();
    }
}
