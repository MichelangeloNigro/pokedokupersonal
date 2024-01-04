using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using System.IO;

public class QuizDataManager : MonoBehaviour
{
    public List<ButtonData> buttons = new List<ButtonData>();
    public List<GameObject> inputs = new List<GameObject>();
    private List<int> extracted = new List<int>();

    public QuestionDictionary possibleQuestions;
    public bool correctQuiz=false;
    private string pathToNames = Application.dataPath+"\\Data\\namesLower.txt";
    public List<pkm> pkmDatabase = new List<pkm>();
    // Start is called before the first frame update
    IEnumerator Start()
    {
        yield return BuildDB();
        //float secs = 0;
        //while (correctQuiz != true)
        //{
        //    secs += Time.deltaTime;
        //    if (secs > 90)
        //    {
        //        break;
        //    }
        //    randomInputs();
        //   yield return StartCoroutine(GetPokemonCorrectList());
        //}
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
    private IEnumerator BuildDB()
    {
        if (File.Exists(pathToNames))
        {
            // Open the file for reading
            using (StreamReader reader = new StreamReader(pathToNames))
            {
                string line;

                // Read and process each line using a foreach loop
                while ((line = reader.ReadLine()) != null)
                {
                    yield return StartCoroutine(pokeApiRequester.Instance.GetRequest("pokemon-species/" +line));
                    pkm pkmObject= new pkm();
                    Root2 jsonObject = JsonUtility.FromJson<Root2>(pokeApiRequester.Instance.answer);
                    foreach (var item in jsonObject.varieties)
                    {
                        yield return StartCoroutine(pokeApiRequester.Instance.GetRequest("pokemon/" + item.pokemon.name));
                        pkmObject = JsonUtility.FromJson<pkm>(pokeApiRequester.Instance.answer);
                        pkmObject.specie = jsonObject;
                        yield return StartCoroutine(pokeApiRequester.Instance.GetRequestFulluri(jsonObject.evolution_chain.url));
                        chainData chaindat= JsonUtility.FromJson<chainData>(pokeApiRequester.Instance.answer);
                        foreach (var item1 in chaindat.chain.evolves_to)
                        {
                            pkmObject.evos.Add(item1.species.name);
                        }
                        pkmDatabase.Add(pkmObject);

                    }
                    // Process the line here (for example, print it)
                }
            }
        }

    }
    private void randomInputs()
    {
        foreach (var item in inputs)
        {
            if (Random.Range(0, 1) == 0)
            {
                int tmp;
                bool validTmpFound = false;
                item.GetComponent<TMP_Text>().enabled = false;
                do
                {
                    tmp = Random.Range(0, possibleQuestions.TypeId.Count);
                    if (!extracted.Contains(tmp))
                    {
                        extracted.Add(tmp);
                        foreach (var kvp in possibleQuestions.TypeId)
                        {
                            if (kvp.Value == tmp.ToString())
                            {
                                Image src = item.GetComponentInChildren<Image>(true);
                                src.sprite = kvp.Key;
                                validTmpFound = true;
                                break; // Exit the loop once a match is found
                            }
                        }
                    }
                } while (!validTmpFound);
            }
            else
            {
                item.GetComponentInChildren<Image>(true).enabled = false;

            }
        }
    }

    private IEnumerator FindAnswersCoroutine(string query, System.Action<string> callback)
    {
        yield return StartCoroutine( pokeApiRequester.Instance.GetRequest(query));
        callback?.Invoke(pokeApiRequester.Instance.answer);
    }

    private IEnumerator GetPokemonCorrectList()
    {
        foreach (var item in buttons)
        {
            string typeName2="";
            string typeName="";
            List<string> firstanswers = new List<string>();
            List<string> secondanswers = new List<string>();
            if (!item.input1.GetComponent<TMP_Text>().enabled)
            {
                var img = item.input1.GetComponentInChildren<Image>(true);
               yield return StartCoroutine(FindAnswersCoroutine("type/" + possibleQuestions.TypeId[img.sprite], (jsonAnswer) =>
                {
                    Root jsonObject = JsonUtility.FromJson<Root>(jsonAnswer);
                     typeName = jsonObject.name;
                    foreach (pokemonwrapper pokemon in jsonObject.pokemon)
                    {
                        firstanswers.Add(pokemon.pokemon.name);
                    }
                }));
            }
            else { }

            if (!item.input2.GetComponent<TMP_Text>().enabled)
            {
                var img = item.input2.GetComponentInChildren<Image>(true);
                yield return StartCoroutine(FindAnswersCoroutine("type/" + possibleQuestions.TypeId[img.sprite], (jsonAnswer) =>
                {
                    Root jsonObject = JsonUtility.FromJson<Root>(jsonAnswer);
                     typeName2 = jsonObject.name;
                    foreach (pokemonwrapper pokemon in jsonObject.pokemon)
                    {
                        secondanswers.Add(pokemon.pokemon.name);
                    }
                }));
            }
            else { }

            item.answers = firstanswers.Intersect(secondanswers).ToList();
            if (item.answers.Count == 0)
            {
                correctQuiz = false;
                Debug.Log("rerolling, impossible match: "+ typeName+ " "+ typeName2);
                break;
            }
            correctQuiz = true;
        }
    }

}
[System.Serializable]

public class Pokemon
{
    public string name ;
    public string url ;
}
[System.Serializable]

public class pokemonwrapper
{
    public Pokemon pokemon ;
    public int slot ;
}

[System.Serializable]
public class Root
{
 
    public string name;
   
    public List<pokemonwrapper> pokemon ;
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
    public Root2 specie;
    public List<string> evos;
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

public class Root2
{
    public string name;
    public generation generation;
    public bool is_legendary;
    public bool is_mythical;
    public List<varitieswrapper> varieties;
    public chain evolution_chain;

}
[System.Serializable]

public class chain
{
    public string url;
}

[System.Serializable]

public class chainData
{
    public string id;
    public  ChainLink chain;
}
[System.Serializable]

public class ChainLink
{
    public bool is_baby;
    public Root2 species;
    public List<ChainLink> evolves_to;
}
[System.Serializable]

public class varitieswrapper
{
    public bool is_default ;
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