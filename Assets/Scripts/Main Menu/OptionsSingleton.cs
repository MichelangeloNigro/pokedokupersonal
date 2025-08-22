
using TMPro;
using UnityEngine.UI;

public class OptionsSingleton : SingletonDDOl<OptionsSingleton>
{

    public bool normalized = false;
    public bool types = true;
    public bool region = true;
    public bool evoCon = true;
    public bool Chain = true;
    public bool Leggendary = true;
    public bool baby = true;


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
    public TMP_Text difdescription;
    public TMP_Text questiondescription;

    public void reset()
    {
        normalized = false;
        types = true;
        region = true;
        evoCon = true;
        Chain = true;
        Leggendary = true;
        baby = true;


        dif = difficulty.random;
        kan = true;
        Jo = true;
        Ho = true;
        Si = true;
        Un = true;
        Kal = true;
        Al = true;
        Ga = true;
        Pa = true;
    }
    public void settypes(bool b)
    {
        types = b;
    }
    public void setregion(bool b)
    {
        region = b;
    }
    public void setevocon(bool b)
    {
        evoCon = b;
    }
    public void setchain(bool b)
    {
        Chain = b;
    }
    public void setleggendary(bool b)
    {
        Leggendary = b;
    }
    public void setbaby(bool b)
    {
        baby = b;
    }



    public void SetDiff(string diff)
    {
        rand.interactable = true;
        easy.interactable = true;
        medium.interactable = true;
        hard.interactable = true;
        if (diff == "Random")
        {
            dif = difficulty.random;
            rand.interactable = false;
            difdescription.text = "La difficolta' sara' scelta randomicamente";

        }
        else if (diff == "Easy")
        {
            dif = difficulty.easy;
            easy.interactable = false;
            difdescription.text = "Le domande avranno almeno 3 risposte ";

        }
        else if (diff == "Medium")
        {
            dif = difficulty.medium;
            medium.interactable = false;
            difdescription.text = "Le domande avranno almeno 2 risposte";

        }
        else if (diff == "Hard")
        {
            dif = difficulty.hard;
            hard.interactable = false;
            difdescription.text = "Le domande avranno almeno 1 risposta";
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
    hard,
    medium,
    easy
}
