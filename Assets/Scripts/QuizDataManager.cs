using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using System.IO;
using Newtonsoft.Json;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class QuizDataManager : MonoBehaviour
{
    public List<ButtonData> buttons = new List<ButtonData>();
    public List<GameObject> inputs = new List<GameObject>();
    private List<int> extracted = new List<int>();
    public GameObject pokemonRow;
    public GameObject contentList;
    public List<TypeScriptableObject> typeScriptable = new List<TypeScriptableObject>();

    public QuestionDictionary possibleQuestions;
    public bool correctQuiz = false;

    public List<pkmToSave> pkmDatabase = new List<pkmToSave>();
    public DatabaseScriptable pokedex;
    public List<int> regionsextracted = new List<int>();
    public List<int> caseExtracted = new List<int>();
    public List<int> possibleQuestion = new List<int>();
    int maxAnswers = 1;
    public List<string> regionsId = new List<string> { "generation-i", "generation-ii", "generation-iii", "generation-iv", "generation-v", "generation-vi", "generation-vii", "generation-viii", "generation-ix" };
    public List<string> regionsName = new List<string> { "Kanto", "Johto", "Hoenn", "Sinnoh", "Unima", "Kalos", "Alola", "Galar", "Paldea" };
    // Start is called before the first frame update
    void Start()
    {
        //LoadPkmnsFromJson();
        //linkImg();
        maxAnswers = (int)OptionsSingleton.Instance.dif;
      
        if (OptionsSingleton.Instance.kan)
        {
            pkmDatabase.AddRange(pokedex.Pokedex
                           .Where(pk => pk.region == "generation-i")
                           .ToList());
        }
        if (OptionsSingleton.Instance.Jo)
        {
            pkmDatabase.AddRange(pokedex.Pokedex
                           .Where(pk => pk.region == "generation-ii")
                           .ToList());
        }
        if (OptionsSingleton.Instance.Ho)
        {
            pkmDatabase.AddRange(pokedex.Pokedex
                           .Where(pk => pk.region == "generation-iii")
                           .ToList());
        }
        if (OptionsSingleton.Instance.Si)
        {
            pkmDatabase.AddRange(pokedex.Pokedex
                           .Where(pk => pk.region == "generation-iv")
                           .ToList());
        }
        if (OptionsSingleton.Instance.Un)
        {
            pkmDatabase.AddRange(pokedex.Pokedex
                           .Where(pk => pk.region == "generation-v")
                           .ToList());
        }
        if (OptionsSingleton.Instance.Kal)
        {
            pkmDatabase.AddRange(pokedex.Pokedex
                           .Where(pk => pk.region == "generation-vi")
                           .ToList());
        }
        if (OptionsSingleton.Instance.Al)
        {
            pkmDatabase.AddRange(pokedex.Pokedex
                           .Where(pk => pk.region == "generation-vii")
                           .ToList());
        }
        if (OptionsSingleton.Instance.Ga)
        {
            pkmDatabase.AddRange(pokedex.Pokedex
                           .Where(pk => pk.region == "generation-viii")
                           .ToList());
        }
        if (OptionsSingleton.Instance.Pa)
        {
            pkmDatabase.AddRange(pokedex.Pokedex
                           .Where(pk => pk.region == "generation-ix")
                           .ToList());
        }
        if (OptionsSingleton.Instance.types)
        {
            possibleQuestion.Add(0);

        }
        if (OptionsSingleton.Instance.region)
        {
            possibleQuestion.Add(1);

        }
        if (OptionsSingleton.Instance.evoCon)
        {
            possibleQuestion.Add(9);
            possibleQuestion.Add(10);
        }
        if (OptionsSingleton.Instance.Chain)
        {
            possibleQuestion.Add(5);
            possibleQuestion.Add(6);
            possibleQuestion.Add(7);
            possibleQuestion.Add(8);
        }
        if (OptionsSingleton.Instance.Leggendary)
        {
            possibleQuestion.Add(3);
            possibleQuestion.Add(4);
        }
          if (OptionsSingleton.Instance.Leggendary)
        {
            possibleQuestion.Add(2);
        }

        //  //yield return BuildDB();
        while (correctQuiz != true)
        {
            extracted.Clear();
            regionsextracted.Clear();
            caseExtracted.Clear();


            randomInputs();
            GetPokemonCorrectList();
            //    yield return StartCoroutine(GetPokemonCorrectList());
        }
        //  yield return populateTypeScriptable();
    }
    public IEnumerator abort()
    {
        yield return new WaitForSecondsRealtime(5);

        SceneManager.LoadScene(0);
        Debug.Log("error");
    }
    // Update is called once per frame
    void Update()
    {
        // if (Input.GetKeyDown(KeyCode.Space))
        // {
        //     int tmp = Random.Range(0, possibleQuestions.TypeId.Count);

        //     findAnswers("type/" + tmp);
        //     Debug.Log(pokeApiRequester.Instance.answer);
        // }
    }

    public static string CapitalizeFirstLetterAndReplace(string text)
    {
        if (string.IsNullOrEmpty(text))
            return text;
        text = text.Replace("-", " ");

        // Convert the first character to uppercase and append the rest of the string
        return char.ToUpper(text[0]) + text.Substring(1);
    }
    public void drawList(string txt)
    {
        foreach (Transform child in contentList.transform)
        {
            Destroy(child.gameObject);
            // If you want immediate destruction, use DestroyImmediate(child.gameObject) instead
        }
        int maxdraw = 0;
        foreach (var pokemon in pkmDatabase)
        {
            if (maxdraw == 50)
            {
                return;
            }
            if (pokemon.name.Contains(txt))
            {
                Debug.Log(maxdraw);
                maxdraw++;
                GameObject newPokemonObject = Instantiate(pokemonRow, contentList.transform);
                TMP_Text textComponent = newPokemonObject.GetComponentInChildren<TMP_Text>();
                Image img = newPokemonObject.GetComponentInChildren<Image>();


                img.sprite = pokemon.img;

                // Capitalize the first letter of the Pokemon name
                string capitalizedPokemonName = CapitalizeFirstLetterAndReplace(pokemon.name);

                // Set the modified text to the TMP_Text component
                textComponent.text = capitalizedPokemonName;
            }
        }

    }

    private void randomInputs()
    {
        caseExtracted.Clear();
        regionsextracted.Clear();
        foreach (var item in inputs)
        {
            item.GetComponentInChildren<Image>(true).enabled = false;
            item.GetComponent<TMP_Text>().enabled = false;
            int caseInput = Random.Range(0, possibleQuestion.Count);
            do
            {
            caseInput = Random.Range(0, possibleQuestion.Count);
            } while (caseExtracted.Contains(possibleQuestion[caseInput]) /*&& regionsextracted.Count < 3*/);
            if (possibleQuestion[caseInput] == 0)
            {
                int tmp;
                bool validTmpFound = false;
                do
                {
                    tmp = Random.Range(0, possibleQuestions.TypeId.Count);
                    var randomKvp = possibleQuestions.TypeId.ElementAt(tmp);
                    string name = randomKvp.Value;
                    item.GetComponent<TMP_Text>().text = "";

                    if (!extracted.Contains(tmp))
                    {
                        extracted.Add(tmp);


                        Image src = item.GetComponentInChildren<Image>(true);
                        src.sprite = randomKvp.Key;
                        validTmpFound = true;
                        item.GetComponent<TMP_Text>().enabled = false;
                        src.enabled = true;
                        Debug.Log(item.name + " is" + name);

                        break; // Exit the loop once a match is found


                    }
                } while (!validTmpFound);
            }

            if (possibleQuestion[caseInput]  == 1)
            {
                item.GetComponentInChildren<Image>(true).enabled = false;
                item.GetComponent<TMP_Text>().enabled = true;
                int tmpRegion;
                do
                {
                    tmpRegion = Random.Range(0, 9);
                } while (regionsextracted.Contains(tmpRegion));

                regionsextracted.Add(tmpRegion);
                item.GetComponent<TMP_Text>().text = regionsName[tmpRegion];
                Debug.Log(item.name + " is" + regionsName[tmpRegion]);


            }
            if (possibleQuestion[caseInput]  == 2)
            {
                item.GetComponentInChildren<Image>(true).enabled = false;
                item.GetComponent<TMP_Text>().enabled = true;
                caseExtracted.Add(possibleQuestion[caseInput]);
                item.GetComponent<TMP_Text>().text = "Baby";
                Debug.Log(item.name + " is baby");

            }
            if (possibleQuestion[caseInput]  == 3)
            {
                item.GetComponentInChildren<Image>(true).enabled = false;
                item.GetComponent<TMP_Text>().enabled = true;
                caseExtracted.Add(possibleQuestion[caseInput]);
                item.GetComponent<TMP_Text>().text = "Legendary";
                Debug.Log(item.name + " is Legendary");

            }
            if (possibleQuestion[caseInput]  == 4)
            {
                item.GetComponentInChildren<Image>(true).enabled = false;
                item.GetComponent<TMP_Text>().enabled = true;
                caseExtracted.Add(possibleQuestion[caseInput]);
                item.GetComponent<TMP_Text>().text = "Mythical";
                Debug.Log(item.name + " is Mythical");

            }
            if (possibleQuestion[caseInput]  == 5)
            {
                item.GetComponentInChildren<Image>(true).enabled = false;
                item.GetComponent<TMP_Text>().enabled = true;
                caseExtracted.Add(possibleQuestion[caseInput]);
                item.GetComponent<TMP_Text>().text = "First in evolution line";
                Debug.Log(item.name + " is first evo ");

            }
            if (possibleQuestion[caseInput]  == 6)
            {
                item.GetComponentInChildren<Image>(true).enabled = false;
                item.GetComponent<TMP_Text>().enabled = true;
                caseExtracted.Add(possibleQuestion[caseInput]);
                item.GetComponent<TMP_Text>().text = "Second in evolution line";
                Debug.Log(item.name + " is sec evo ");

            }
            if (possibleQuestion[caseInput]  == 7)
            {
                item.GetComponentInChildren<Image>(true).enabled = false;
                item.GetComponent<TMP_Text>().enabled = true;
                caseExtracted.Add(possibleQuestion[caseInput]);
                //caseExtracted.Add(8);
                item.GetComponent<TMP_Text>().text = "Third in evolution line";
                Debug.Log(item.name + " is thir evo ");

            }
            if (possibleQuestion[caseInput]  == 8)
            {
                item.GetComponentInChildren<Image>(true).enabled = false;
                item.GetComponent<TMP_Text>().enabled = true;
                caseExtracted.Add(possibleQuestion[caseInput]);
                //caseExtracted.Add(7);
                item.GetComponent<TMP_Text>().text = "Last in evolution line";
                Debug.Log(item.name + " is last evo ");

            }
            if (possibleQuestion[caseInput]  == 9)
            {
                item.GetComponentInChildren<Image>(true).enabled = false;
                item.GetComponent<TMP_Text>().enabled = true;
                caseExtracted.Add(possibleQuestion[caseInput]);
                item.GetComponent<TMP_Text>().text = "Evolves with item";
                Debug.Log(item.name + " Evolves with item ");

            }
            if (possibleQuestion[caseInput]  == 10)
            {
                item.GetComponentInChildren<Image>(true).enabled = false;
                item.GetComponent<TMP_Text>().enabled = true;
                caseExtracted.Add(possibleQuestion[caseInput]);
                item.GetComponent<TMP_Text>().text = "Evolves with trade";
                Debug.Log(item.name + " Evolves with trade ");

            }
        }
    }



    private void GetPokemonCorrectList()
    {
        foreach (var item in buttons)
        {

            List<string> firstanswers = new List<string>();
            List<string> secondanswers = new List<string>();
            string hint1 = "";
            string hint2 = "";
            var img1 = item.input1.GetComponentInChildren<Image>(true);
            var txtInput1 = item.input1.GetComponent<TMP_Text>();
            var txtInput2 = item.input2.GetComponent<TMP_Text>();
            if (!item.input1.GetComponent<TMP_Text>().enabled)
            {
                foreach (var type in typeScriptable)
                {
                    if (type.typeName == possibleQuestions.TypeId[img1.sprite])
                    {
                        firstanswers.AddRange(type.pokemons);
                        hint1 = type.name.Replace("Type_", "");
                        break;

                    }
                }
            }
            else
            {

                if (txtInput1.text == "Baby")
                {
                    hint1 = "Is Baby";
                    firstanswers.AddRange(pkmDatabase
                           .Where(pk => pk.isBaby == true)
                           .Select(pk => pk.name)
                           .ToList());

                }
                else if (txtInput1.text == "Legendary")
                {
                    hint1 = "Is Legendary";
                    firstanswers.AddRange(pkmDatabase
                           .Where(pk => pk.leggendary == true)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput1.text == "Mythical")
                {
                    hint1 = "Is Mythical";
                    firstanswers.AddRange(pkmDatabase
                           .Where(pk => pk.mythical == true)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput1.text == "First in evolution line")
                {
                    hint1 = "Is First in evolution line";
                    firstanswers.AddRange(pkmDatabase
                           .Where(pk => pk.evos[0] == pk.name)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput1.text == "Second in evolution line")
                {
                    hint1 = "Is Second in evolution line";
                    firstanswers.AddRange(pkmDatabase
                           .Where(pk => pk.evos.Count >= 2 && pk.evos[1] == pk.name && pk.evos.Count >= 3)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput1.text == "Third in evolution line")
                {
                    hint1 = "Is Third in evolution line";
                    firstanswers.AddRange(pkmDatabase
                           .Where(pk => pk.evos.Count >= 3 && pk.evos[2] == pk.name)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput1.text == "Last in evolution line")
                {
                    hint1 = "Is Last in evolution line";
                    firstanswers.AddRange(pkmDatabase
                           .Where(pk => pk.trigger.Count > 0 && pk.evos[pk.evos.Count - 1] == pk.name)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput1.text == "Evolves with item")
                {
                    hint1 = "Evolves with item";
                    firstanswers.AddRange(pkmDatabase
                           .Where(pk => pk.trigger.Count > 0 && pk.trigger.Contains("use-item") && pk.evos[pk.evos.Count - 1] == pk.name)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput1.text == "Evolves with trade")
                {
                    hint1 = "Evolves with trade";
                    firstanswers.AddRange(pkmDatabase
                           .Where(pk => pk.trigger.Count > 0 && pk.trigger.Contains("trade") && pk.evos[pk.evos.Count - 1] == pk.name)
                           .Select(pk => pk.name)
                           .ToList());
                }

                else
                {
                    string regionId = regionsId[regionsName.IndexOf(txtInput1.text)];
                    hint1 = txtInput1.text;
                    firstanswers.AddRange(pkmDatabase
                        .Where(pk => pk.region == regionId)
                        .Select(pk => pk.name)
                        .ToList());
                }





            }

            if (!item.input2.GetComponent<TMP_Text>().enabled)
            {
                var img = item.input2.GetComponentInChildren<Image>(true);

                foreach (var type in typeScriptable)
                {
                    if (type.typeName == possibleQuestions.TypeId[img.sprite])
                    {
                        secondanswers.AddRange(type.pokemons);
                        hint2 = type.name.Replace("Type_", "");
                        break;
                    }
                }
            }
            else
            {
                if (txtInput2.text == "Baby")
                {
                    hint2 = "Is Baby";
                    secondanswers.AddRange(pkmDatabase
                           .Where(pk => pk.isBaby == true)
                           .Select(pk => pk.name)
                           .ToList());

                }
                else if (txtInput2.text == "Legendary")
                {
                    hint2 = "Is Legendary";
                    secondanswers.AddRange(pkmDatabase
                           .Where(pk => pk.leggendary == true)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput2.text == "Mythical")
                {
                    hint2 = "Is Mythical";
                    secondanswers.AddRange(pkmDatabase
                           .Where(pk => pk.mythical == true)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput2.text == "First in evolution line")
                {
                    hint2 = "Is First in evolution line";
                    secondanswers.AddRange(pkmDatabase
                           .Where(pk => pk.evos[0] == pk.name && pk.evos.Count >= 2)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput2.text == "First in evolution line")
                {
                    hint2 = "Is First in evolution line";
                    secondanswers.AddRange(pkmDatabase
                           .Where(pk => pk.evos[0] == pk.name && pk.evos.Count >= 2)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput2.text == "Second in evolution line")
                {
                    hint2 = "Is Second in evolution line";
                    secondanswers.AddRange(pkmDatabase
                           .Where(pk => pk.evos.Count >= 2 && pk.evos[1] == pk.name && pk.evos.Count >= 3)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput2.text == "Third in evolution line")
                {
                    hint2 = "Is Third in evolution line";
                    secondanswers.AddRange(pkmDatabase
                           .Where(pk => pk.evos.Count >= 3 && pk.evos[2] == pk.name)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput2.text == "Last in evolution line")
                {
                    hint2 = "Is Last in evolution line";
                    secondanswers.AddRange(pkmDatabase
                           .Where(pk => pk.trigger.Count > 0 && pk.evos[pk.evos.Count - 1] == pk.name)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput2.text == "Evolves with item")
                {
                    hint2 = "Evolves with item";
                    secondanswers.AddRange(pkmDatabase
                           .Where(pk => pk.trigger.Count > 0 && pk.trigger.Contains("use-item") && pk.evos[pk.evos.Count - 1] == pk.name)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput2.text == "Evolves with trade")
                {
                    hint2 = "Evolves with trade";
                    secondanswers.AddRange(pkmDatabase
                           .Where(pk => pk.trigger.Count > 0 && pk.trigger.Contains("trade") && pk.evos[pk.evos.Count - 1] == pk.name)
                           .Select(pk => pk.name)
                           .ToList());
                }

                else
                {
                    string regionId = regionsId[regionsName.IndexOf(txtInput2.text)];
                    hint2 = txtInput2.text;
                    secondanswers.AddRange(pkmDatabase
                        .Where(pk => pk.region == regionId)
                        .Select(pk => pk.name)
                        .ToList());

                }





            }


            item.answers = firstanswers.Intersect(secondanswers).ToList();
            if (maxAnswers != 0)
            {
                if (item.answers.Count <= maxAnswers || item.answers.Count >= maxAnswers * 15)
                {
                    correctQuiz = false;
                    regionsextracted.Clear();

                    break;
                }
            }
            else
            {
                if (item.answers.Count <= 1)
                {
                    correctQuiz = false;
                    regionsextracted.Clear();

                    break;
                }
            }
            item.hintTxt = "Pokemon: " + hint1 + " and " + hint2;
            correctQuiz = true;
        }
    }

}
[System.Serializable]

public class Pokemon
{
    public string name;
    public string url;
}
[System.Serializable]

public class pokemonwrapper
{
    public Pokemon pokemon;
    public int slot;
}

[System.Serializable]
public class Root
{

    public string name;

    public List<pokemonwrapper> pokemon;
}

[System.Serializable]


public class Icons
{
    public string front_default;
    public object front_female;
}

[System.Serializable]

public class pkm
{


    public int id;
    public string name;
    public Spritez sprites;
    public List<Typewrap> types;
    public PokemonSpecies specie;
    public List<string> evos;

}
[System.Serializable]

public class pkmToSave
{


    public int id;
    public string name;
    public string sprites;
    public List<string> types = new List<string>();

    public string region;
    public bool mythical;
    public bool leggendary;

    public List<string> evos = new List<string>();
    public bool isBaby;
    public List<string> trigger = new List<string>();

    public Sprite img;

}


[System.Serializable]

public class Spritez
{

    public string front_default;

}
[System.Serializable]

public class Type
{
    public string name;
    public string url;
}
[System.Serializable]

public class Typewrap
{
    public string slot;
    public Type type;
}
[System.Serializable]

public class PokemonSpecies
{
    public string name;
    public generation generation;
    public bool is_legendary;
    public bool is_mythical;
    public bool is_baby;
    public List<varitieswrapper> varieties;
    public chain evolution_chain;

}
[System.Serializable]
public class SpeciesReference
{
    public string name; // Add necessary properties from Species if required
    public string url; // URL to fetch Species details
}
[System.Serializable]

public class chain
{
    public string url;
}

[System.Serializable]

public class chainData
{
    public int id;
    public ChainLink chain;
}
[System.Serializable]
public class EvolutionData
{
    public int gender;
    public int min_level;
    public int min_happiness;
    public int min_beauty;
    public int min_affection;
    public bool needs_overworld_rain;
    public int relative_physical_stats;
    public string time_of_day;
    public bool turn_upside_down;



}
[System.Serializable]

public class ChainLink
{
    public bool is_baby;
    public SpeciesReference species;
    public List<ChainLink> evolves_to;
    public List<EvolutionDetail> evolution_details;
}

[System.Serializable]

public class varitieswrapper
{
    public bool is_default;
    public pokemon pokemon;
}
[System.Serializable]

public class pokemon
{
    public string name;
    public string url;
}
[System.Serializable]

public class generation
{
    public string name;
    public string url;
}

[System.Serializable]

public class EvolutionTrigger
{
    public string name;
    public string url;
}
[System.Serializable]

public class EvolutionDetail
{
    public EvolutionTrigger trigger;
}
[System.Serializable]
public class SerializablePkmDatabase
{
    public List<pkmToSave> PkmDatabase;
}