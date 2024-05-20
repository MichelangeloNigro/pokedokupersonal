using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.AdaptivePerformance.Editor;
using UnityEngine;
using UnityEngine.UI;

public class OptionsSingleton : SingletonDDOl<OptionsSingleton>
{

    public bool normalized = false;
    public bool types = true;
    public bool region = true;
    public bool evoCon = true;
    public bool Chain = true;
    public bool Leggendary = true;

    public difficulty dif = difficulty.random;
    public bool kan = true;
    public bool Jo = true;
    public bool Ho = true;
    public bool Si = true;
    public bool Un = true;
    public bool Kal = true;
    public bool Al = true;
    public bool Ga = true;
    public bool Pa = true;
    public Button rand;    
    public Button easy;
    public Button medium;
    public Button hard;

    public void SetDiff(string diff)
    {
        rand.interactable = true;
        easy.interactable= true;
        medium.interactable= true;
        hard.interactable= true;    
        if (diff == "Random")
        {
            dif = difficulty.random;
            rand.interactable = false;

        }
        else if (diff == "Easy")
        {
            dif = difficulty.easy;
            easy.interactable=false;

        }
        else if (diff == "Medium")
        {
            dif = difficulty.medium;
            medium.interactable=false;

        }
        else if (diff == "Hard")
        {
            dif = difficulty.hard;
            hard.interactable=false;
        }
    }
    public void setBoolkan(bool b)
    {
        kan = b;


    }
    public void setBooljo(bool b)
    {
        Jo = b;


    }
    public void setBoolho(bool b)
    {
        Ho = b;


    }
    public void setBoolsi(bool b)
    {
        Si = b;


    }
    public void setBoolun(bool b)
    {
        Un = b;


    }
    public void setBoolkal(bool b)
    {
        Kal = b;


    }
    public void setBoolal(bool b)
    {
        Al = b;


    }
    public void setBoolga(bool b)
    {
        Ga = b;


    }
    public void setBoolpa(bool b)
    {
        Pa = b;


    }

}
public enum difficulty
{
    random,
    easy,
    medium,
    hard
}
