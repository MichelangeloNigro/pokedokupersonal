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
    public List<TypeScriptableObject> typeScriptable=new List<TypeScriptableObject>();

    public QuestionDictionary possibleQuestions;
    public bool correctQuiz=false;
    private string pathToNames = System.IO.Directory.GetCurrentDirectory() +"\\Assets\\Data\\namesLower.txt";
    private string pathToDB = System.IO.Directory.GetCurrentDirectory() +"\\Assets\\Data\\pkmns.json";
    public List<pkmToSave> pkmDatabase = new List<pkmToSave>();
    public  DatabaseScriptable pokedex;
    public List <int> regionsextracted=new List<int>();
    public List <int> caseExtracted=new List<int>();
    public List<string> regionsId = new List<string> { "generation-i", "generation-ii", "generation-iii", "generation-iv", "generation-v", "generation-vi", "generation-vii", "generation-viii", "generation-ix" };
    public List<string> regionsName = new List<string> { "Kanto", "Johto", "Hoenn", "Sinnoh", "Unima", "Kalos", "Alola", "Galar", "Paldea" };
    // Start is called before the first frame update
    void Start()
    {
        //LoadPkmnsFromJson();
        //linkImg();
        //foreach(var pkm in pkmDatabase)
        //{
        //    yield return StartCoroutine(pokeApiRequester.Instance.saveSprite(pkm.sprites,pkm.name));
        //}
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
    public void linkImg()
    {
        foreach (var item in pokedex.Pokedex)
        {
            if (File.Exists(System.IO.Directory.GetCurrentDirectory() + "\\Assets\\Sprites\\Pokemons\\" + item.name + ".png"))
            {
                Sprite sprite;
                Texture2D texture = new Texture2D(1, 1);
                byte[] fileData = File.ReadAllBytes(System.IO.Directory.GetCurrentDirectory() + "\\Assets\\Sprites\\Pokemons\\" + item.name + ".png");
                texture.LoadImage(fileData);
                sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.one * 0.5f);
                // Assign the sprite to the Image component
                item.img = sprite;
            }
        }
    }
    void SearchEvolution(ChainLink chain, pkmToSave pokemon)
    {
        if (chain != null)
        {
            if (chain.evolution_details.Count > 0)
            {
                pokemon.trigger.Add(chain.evolution_details[0].trigger.name);
            }
            if (chain.evolves_to != null && chain.evolves_to.Count > 0)
            {

                pokemon.evos.Add(chain.evolves_to[0].species.name);// Access details of the evolution
              
                // Recursively search deeper
                SearchEvolution(chain.evolves_to[0], pokemon);
                
            }
        }
    }
    public static string CapitalizeFirstLetterAndReplace(string text)
    {
        if (string.IsNullOrEmpty(text))
            return text;
        text = text.Replace("-", " ");

        // Convert the first character to uppercase and append the rest of the string
        return char.ToUpper(text[0]) + text.Substring(1);
    }
    public void drawList(string txt) {
        foreach (Transform child in contentList.transform)
        {
            Destroy(child.gameObject);
            // If you want immediate destruction, use DestroyImmediate(child.gameObject) instead
        }
        int maxdraw = 0;
        foreach (var pokemon in pokedex.Pokedex)
        {
            if (maxdraw == 50)
            {
                return;
            }
            if (pokemon.name.Contains(txt))
            {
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

    private void LoadPkmnsFromJson()
    {
        if (File.Exists(pathToDB))
        {
            string jsonData = File.ReadAllText(pathToDB);

            // Deserialize the JSON data into the SerializablePkmDatabase object
            SerializablePkmDatabase serializableDatabase = JsonUtility.FromJson<SerializablePkmDatabase>(jsonData);

            // Access the pkmDatabase list from the SerializablePkmDatabase object
            pkmDatabase = serializableDatabase.PkmDatabase;

            // Process the loadedPkmDatabase as needed
            // (e.g., assign it to a variable, use it in your application)
            // Example: pkmDatabase = loadedPkmDatabase;

            Debug.Log("Pokemons data loaded from: " + pathToDB);
            pokedex.Pokedex.AddRange(pkmDatabase);
        }
        else
        {
            Debug.LogWarning("Pokemons data file does not exist at: " + pathToDB);
        }
    }
    private void SavePkmnsToJson(List<pkmToSave> pkmDatabase)
    {
        pathToDB = Application.dataPath + "\\Data\\pkmns.json";

        // Serialize the pkmDatabase list to JSON format
        string jsonData = JsonUtility.ToJson(new SerializablePkmDatabase { PkmDatabase = pkmDatabase });

        // Write the JSON data to the specified file
        File.WriteAllText(pathToDB, jsonData);

        Debug.Log("Pokemons data saved to: " + pathToDB);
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
                    PokemonSpecies jsonObject = JsonUtility.FromJson<PokemonSpecies>(pokeApiRequester.Instance.answer);
                    foreach (var item in jsonObject.varieties)
                    {
                        pkmToSave pkmObject = new pkmToSave();
                        yield return StartCoroutine(pokeApiRequester.Instance.GetRequest("pokemon/" + item.pokemon.name));
                        pkm pkm = JsonUtility.FromJson<pkm>(pokeApiRequester.Instance.answer);
                        pkmObject.region = jsonObject.generation.name;
                        pkmObject.isBaby = jsonObject.is_baby;
                        pkmObject.leggendary = jsonObject.is_legendary;
                        pkmObject.mythical = jsonObject.is_mythical;
                        pkmObject.name = pkm.name;
                        pkmObject.id = pkm.id;
                        pkmObject.sprites=pkm.sprites.front_default;
                        foreach (var type in pkm.types)
                        {
                            pkmObject.types.Add(type.type.name);
                        }
                        yield return StartCoroutine(pokeApiRequester.Instance.GetRequestFulluri(jsonObject.evolution_chain.url));
                        chainData chaindat= JsonConvert.DeserializeObject<chainData>(pokeApiRequester.Instance.answer);
                        pkmObject.evos.Add(chaindat.chain.species.name);
                        SearchEvolution(chaindat.chain, pkmObject);
                        pkmDatabase.Add(pkmObject);

                    }
                    // Process the line here (for example, print it)
                }

            }
            SavePkmnsToJson(pkmDatabase);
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
            int caseInput = Random.Range(0, 11);
            do
            {
                caseInput = Random.Range(0, 11);
            } while (caseExtracted.Contains(caseInput)&&regionsextracted.Count<3);
            if (caseInput == 0)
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
                        src.enabled =true;
                        Debug.Log(item.name +" is"+ name);

                        break; // Exit the loop once a match is found
                            
                        
                    }
                } while (!validTmpFound);
            }
          
            if (caseInput == 1)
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
            if (caseInput == 2)
            {
                item.GetComponentInChildren<Image>(true).enabled = false;
                item.GetComponent<TMP_Text>().enabled = true;
                caseExtracted.Add(2);
                item.GetComponent<TMP_Text>().text = "Baby";
                Debug.Log(item.name + " is baby" );

            }
            if (caseInput == 3)
            {
                item.GetComponentInChildren<Image>(true).enabled = false;
                item.GetComponent<TMP_Text>().enabled = true;
                caseExtracted.Add(3);
                item.GetComponent<TMP_Text>().text = "Legendary";
                Debug.Log(item.name + " is Legendary");

            }
            if (caseInput == 4)
            {
                item.GetComponentInChildren<Image>(true).enabled = false;
                item.GetComponent<TMP_Text>().enabled = true;
                caseExtracted.Add(4);
                item.GetComponent<TMP_Text>().text = "Mythical";
                Debug.Log(item.name + " is Mythical");

            }
            if (caseInput == 5)
            {
                item.GetComponentInChildren<Image>(true).enabled = false;
                item.GetComponent<TMP_Text>().enabled = true;
                caseExtracted.Add(5);
                item.GetComponent<TMP_Text>().text = "First in evolution line";
                Debug.Log(item.name + " is first evo ");

            }
            if (caseInput == 6)
            {
                item.GetComponentInChildren<Image>(true).enabled = false;
                item.GetComponent<TMP_Text>().enabled = true;
                caseExtracted.Add(6);
                item.GetComponent<TMP_Text>().text = "Second in evolution line";
                Debug.Log(item.name + " is sec evo ");

            }
            if (caseInput == 7)
            {
                item.GetComponentInChildren<Image>(true).enabled = false;
                item.GetComponent<TMP_Text>().enabled = true;
                caseExtracted.Add(7);
                caseExtracted.Add(8);
                item.GetComponent<TMP_Text>().text = "Third in evolution line";
                Debug.Log(item.name + " is thir evo ");

            }
            if (caseInput == 8)
            {
                item.GetComponentInChildren<Image>(true).enabled = false;
                item.GetComponent<TMP_Text>().enabled = true;
                caseExtracted.Add(8);
                caseExtracted.Add(7);
                item.GetComponent<TMP_Text>().text = "Last in evolution line";
                Debug.Log(item.name + " is last evo ");

            }
            if (caseInput == 9)
            {
                item.GetComponentInChildren<Image>(true).enabled = false;
                item.GetComponent<TMP_Text>().enabled = true;
                caseExtracted.Add(9);
                item.GetComponent<TMP_Text>().text = "Evolves with item";
                Debug.Log(item.name + " Evolves with item ");

            }
            if (caseInput == 10)
            {
                item.GetComponentInChildren<Image>(true).enabled = false;
                item.GetComponent<TMP_Text>().enabled = true;
                caseExtracted.Add(10);
                item.GetComponent<TMP_Text>().text = "Evolves with trade";
                Debug.Log(item.name + " Evolves with trade ");

            }
        }
    }
    

    private IEnumerator FindAnswersCoroutine(string query, System.Action<string> callback)
    {
        yield return StartCoroutine( pokeApiRequester.Instance.GetRequest(query));
        callback?.Invoke(pokeApiRequester.Instance.answer);
    }
    private IEnumerator populateTypeScriptable()
    {
        foreach (var kvp in possibleQuestions.TypeId)
        {
            
            yield return StartCoroutine(FindAnswersCoroutine("type/" + kvp.Value, (jsonAnswer) =>
            {
                foreach (var obj in typeScriptable)
                {
                    if (obj.typeName == kvp.Value)
                    {
                        obj.pokemons.Clear();
                        Root jsonObject = JsonUtility.FromJson<Root>(jsonAnswer);
                        foreach (pokemonwrapper pokemon in jsonObject.pokemon)
                        {
                            obj.pokemons.Add(pokemon.pokemon.name);
                        }
                        break;
                    }
                }
               
            }));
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
                foreach(var type in typeScriptable)
                {
                    if (type.typeName== possibleQuestions.TypeId[img1.sprite])
                    {
                        firstanswers.AddRange(type.pokemons);
                        hint1 = type.name.Replace("Type_","");
                        break;

                    }
                }
            }
            else {

                if (txtInput1.text == "Baby")
                {
                    hint1 = "Is Baby";
                    firstanswers.AddRange(pokedex.Pokedex
                           .Where(pk => pk.isBaby == true)
                           .Select(pk => pk.name)
                           .ToList());

                }
                else if (txtInput1.text == "Legendary")
                {
                    hint1 = "Is Legendary";
                    firstanswers.AddRange(pokedex.Pokedex
                           .Where(pk => pk.leggendary == true)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput1.text == "Mythical")
                {
                    hint1 = "Is Mythical";
                    firstanswers.AddRange(pokedex.Pokedex
                           .Where(pk => pk.mythical == true)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput1.text == "First in evolution line")
                {
                    hint1 = "Is First in evolution line";
                    firstanswers.AddRange(pokedex.Pokedex
                           .Where(pk => pk.evos[0] == pk.name)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput1.text == "Second in evolution line")
                {
                    hint1 = "Is Second in evolution line";
                    firstanswers.AddRange(pokedex.Pokedex
                           .Where(pk => pk.evos.Count >= 2 && pk.evos[1] == pk.name && pk.evos.Count >= 3)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput1.text == "Third in evolution line")
                {
                    hint1 = "Is Third in evolution line";
                    firstanswers.AddRange(pokedex.Pokedex
                           .Where(pk => pk.evos.Count >= 3 && pk.evos[2] == pk.name)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput1.text == "Last in evolution line")
                {
                    hint1 = "Is Last in evolution line";
                    firstanswers.AddRange(pokedex.Pokedex
                           .Where(pk => pk.trigger.Count >0 && pk.evos[pk.evos.Count-1] == pk.name)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput1.text == "Evolves with item")
                {
                    hint1 = "Evolves with item";
                    firstanswers.AddRange(pokedex.Pokedex
                           .Where(pk => pk.trigger.Count > 0 && pk.trigger.Contains("use-item") && pk.evos[pk.evos.Count - 1] == pk.name)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput1.text == "Evolves with trade")
                {
                    hint1 = "Evolves with trade";
                    firstanswers.AddRange(pokedex.Pokedex
                           .Where(pk => pk.trigger.Count > 0 && pk.trigger.Contains("trade") && pk.evos[pk.evos.Count - 1] == pk.name)
                           .Select(pk => pk.name)
                           .ToList());
                }
               
                else
                {
                    string regionId = regionsId[regionsName.IndexOf(txtInput1.text)];
                    hint1 = txtInput1.text;
                    firstanswers.AddRange(pokedex.Pokedex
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
            else {
                if (txtInput2.text == "Baby")
                {
                    hint2 = "Is Baby";
                    secondanswers.AddRange(pokedex.Pokedex
                           .Where(pk => pk.isBaby == true)
                           .Select(pk => pk.name)
                           .ToList());

                }
                else if (txtInput2.text == "Legendary")
                {
                    hint2 = "Is Legendary";
                    secondanswers.AddRange(pokedex.Pokedex
                           .Where(pk => pk.leggendary == true)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput2.text == "Mythical")
                {
                    hint2 = "Is Mythical";
                    secondanswers.AddRange(pokedex.Pokedex
                           .Where(pk => pk.mythical == true)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput2.text == "First in evolution line")
                {
                    hint2 = "Is First in evolution line";
                    secondanswers.AddRange(pokedex.Pokedex
                           .Where(pk => pk.evos[0] == pk.name&&pk.evos.Count>=2)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput2.text == "First in evolution line")
                {
                    hint2 = "Is First in evolution line";
                    secondanswers.AddRange(pokedex.Pokedex
                           .Where(pk => pk.evos[0] == pk.name && pk.evos.Count >= 2)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput2.text == "Second in evolution line")
                {
                    hint2 = "Is Second in evolution line";
                    secondanswers.AddRange(pokedex.Pokedex
                           .Where(pk => pk.evos.Count >= 2 && pk.evos[1] == pk.name && pk.evos.Count >= 3)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput2.text == "Third in evolution line")
                {
                    hint2 = "Is Third in evolution line";
                    secondanswers.AddRange(pokedex.Pokedex
                           .Where(pk => pk.evos.Count >= 3 && pk.evos[2] == pk.name)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput2.text == "Last in evolution line")
                {
                    hint2 = "Is Last in evolution line";
                    secondanswers.AddRange(pokedex.Pokedex
                           .Where(pk => pk.trigger.Count > 0 && pk.evos[pk.evos.Count - 1] == pk.name)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput2.text == "Evolves with item")
                {
                    hint2 = "Evolves with item";
                    secondanswers.AddRange(pokedex.Pokedex
                           .Where(pk => pk.trigger.Count > 0 && pk.trigger.Contains("use-item") && pk.evos[pk.evos.Count - 1] == pk.name)
                           .Select(pk => pk.name)
                           .ToList());
                }
                else if (txtInput2.text == "Evolves with trade")
                {
                    hint2 = "Evolves with trade";
                    secondanswers.AddRange(pokedex.Pokedex
                           .Where(pk => pk.trigger.Count > 0 && pk.trigger.Contains("trade") && pk.evos[pk.evos.Count - 1] == pk.name)
                           .Select(pk => pk.name)
                           .ToList());
                }

                else
                {
                    string regionId = regionsId[regionsName.IndexOf(txtInput2.text)];
                    hint2 = txtInput2.text;
                    secondanswers.AddRange(pokedex.Pokedex
                        .Where(pk => pk.region == regionId)
                        .Select(pk => pk.name)
                        .ToList());

                }





            }
            

            item.answers = firstanswers.Intersect(secondanswers).ToList();
            if (item.answers.Count == 0)
            {
                correctQuiz = false;
                regionsextracted.Clear();

                break;
            }
            item.hintTxt = "Pokemon: " + hint1 + " and " + hint2;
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
    public PokemonSpecies specie;
    public List<string> evos;

}
[System.Serializable]

public class pkmToSave
{


    public int id;
    public string name;
    public string sprites;
    public List<string> types=new List<string>();

    public string region;
    public bool mythical;
    public bool leggendary;

    public List<string> evos= new List<string>();
    public bool isBaby;
    public List<string> trigger=new List<string>();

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
    public  ChainLink chain;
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