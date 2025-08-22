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
using Sirenix.OdinInspector;
using Unity.VisualScripting;

public class DbManagment : MonoBehaviour
{
    public int lastIndex=1025;
    public List<pkmToSave> pkmDatabase = new List<pkmToSave>();
    public DatabaseScriptable pokedex;
    public List<TypeScriptableObject> typeScriptable = new List<TypeScriptableObject>();

    public QuestionDictionary possibleQuestions;

    private string pathToNames = System.IO.Directory.GetCurrentDirectory() + "\\Assets\\Data\\namesLower.txt";
    private string pathToDB = System.IO.Directory.GetCurrentDirectory() + "\\Assets\\Data\\pkmns.json";
    [Button("update DB (only during play)")]
    public void DbUpdate()
    {
        StartCoroutine(BuildDBIndex());
    }
    [Button("update sprites (only during play)")]
    public void spriteUpdate()
    {
        StartCoroutine(spriteSave());
    }
    IEnumerator spriteSave()
    {

        foreach (var pkm in pokedex.Pokedex)
        {
            if (pkm.sprites == "")
            {
                yield return StartCoroutine(pokeApiRequester.Instance.GetRequest("pokemon/" + pkm.name));
                pkm answerpkm = JsonUtility.FromJson<pkm>(pokeApiRequester.Instance.answer);
                pkm.sprites = answerpkm.sprites.front_default;
                yield return StartCoroutine(pokeApiRequester.Instance.saveSprite(pkm.sprites, pkm.name));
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
                    yield return StartCoroutine(pokeApiRequester.Instance.GetRequest("pokemon-species/" + line));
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
                        pkmObject.sprites = pkm.sprites.front_default;
                        foreach (var type in pkm.types)
                        {
                            pkmObject.types.Add(type.type.name);
                        }
                        yield return StartCoroutine(pokeApiRequester.Instance.GetRequestFulluri(jsonObject.evolution_chain.url));
                        chainData chaindat = JsonConvert.DeserializeObject<chainData>(pokeApiRequester.Instance.answer);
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
    private IEnumerator BuildDBIndex()
    {
        
            // Open the file for reading
            
                
                // Read and process each line using a foreach loop
                while (pokeApiRequester.Instance.answer!= "HTTP/1.1 404 Not Found")
                {
                    lastIndex++;
                    yield return StartCoroutine(pokeApiRequester.Instance.GetRequest("pokemon-species/" + lastIndex));
                    if(pokeApiRequester.Instance.answer == "HTTP/1.1 404 Not Found")
                        {
                            break;
                        }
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
                        pkmObject.sprites = pkm.sprites.front_default;
                        foreach (var type in pkm.types)
                        {
                            pkmObject.types.Add(type.type.name);
                        }
                        yield return StartCoroutine(pokeApiRequester.Instance.GetRequestFulluri(jsonObject.evolution_chain.url));
                        chainData chaindat = JsonConvert.DeserializeObject<chainData>(pokeApiRequester.Instance.answer);
                        pkmObject.evos.Add(chaindat.chain.species.name);
                        SearchEvolution(chaindat.chain, pkmObject);
                        pkmDatabase.Add(pkmObject);
                    }
        }
        SavePkmnsToJson(pkmDatabase);
        LoadPkmnsFromJson();

    }

    private IEnumerator FindAnswersCoroutine(string query, System.Action<string> callback)
    {
        yield return StartCoroutine(pokeApiRequester.Instance.GetRequest(query));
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

}
