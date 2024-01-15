using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using System.IO;
using Newtonsoft.Json;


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
        float secs = 0;
        while (correctQuiz != true)
        {
            secs += Time.deltaTime;
            if (secs > 90)
            {
                break;
            }
            randomInputs();
            GetPokemonCorrectList();
            //    yield return StartCoroutine(GetPokemonCorrectList());
        }
        //  yield return populateTypeScriptable();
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
        foreach (var pokemon in pokedex.Pokedex)
        {
            if (pokemon.name.Contains(txt))
            {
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
                    var randomKvp = possibleQuestions.TypeId.ElementAt(tmp);
                    string name = randomKvp.Value;
                    if (!extracted.Contains(tmp))
                    {
                        extracted.Add(tmp);
                      
                           
                                Image src = item.GetComponentInChildren<Image>(true);
                                src.sprite = randomKvp.Key;
                                validTmpFound = true;
                                break; // Exit the loop once a match is found
                            
                        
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
            var img1 = item.input1.GetComponentInChildren<Image>(true);
            if (!item.input1.GetComponent<TMP_Text>().enabled)
            {
                foreach(var type in typeScriptable)
                {
                    if (type.typeName== possibleQuestions.TypeId[img1.sprite])
                    {
                        firstanswers.AddRange(type.pokemons);
                        break;

                    }
                }
            }
            else { }

            if (!item.input2.GetComponent<TMP_Text>().enabled)
            {
                var img = item.input2.GetComponentInChildren<Image>(true);

                foreach (var type in typeScriptable)
                {
                    if (type.typeName == possibleQuestions.TypeId[img.sprite])
                    {
                        secondanswers.AddRange(type.pokemons);
                        break;
                    }
                }
                item.hintTxt = "Pokemon: " + possibleQuestions.TypeId[img1.sprite].ToString() + " / " + possibleQuestions.TypeId[img.sprite].ToString();
            }
            else { }

            item.answers = firstanswers.Intersect(secondanswers).ToList();
            if (item.answers.Count == 0)
            {
                correctQuiz = false;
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