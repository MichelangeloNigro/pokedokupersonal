using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.Search;
using UnityEngine;
using UnityEngine.UI;
using System.Threading.Tasks;
using System.Linq;

public class QuizDataManager : MonoBehaviour
{
    public List<ButtonData> buttons = new List<ButtonData>();
    public List<GameObject> inputs = new List<GameObject>();
    private List<int> extracted = new List<int>();

    public QuestionDictionary possibleQuestions;
    // Start is called before the first frame update
    void Start()
    {
        randomInputs();
        GetPokemonCorrectList();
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
        yield return pokeApiRequester.Instance.GetRequest(query);
        callback?.Invoke(pokeApiRequester.Instance.answer);
    }

    private void GetPokemonCorrectList()
    {
        foreach (var item in buttons)
        {
            List<string> firstanswers = new List<string>();
            List<string> secondanswers = new List<string>();
            if (!item.input1.GetComponent<TMP_Text>().enabled)
            {
                var img = item.input1.GetComponentInChildren<Image>(true);
                StartCoroutine(FindAnswersCoroutine("type/" + possibleQuestions.TypeId[img.sprite], (jsonAnswer) =>
                {
                    var jsonObject = JsonUtility.FromJson<typeJson>(jsonAnswer);
                    string typeName = jsonObject.name;
                    Debug.Log("type Name: " + typeName + "input name: " + item.name);
                    foreach (var pkm in jsonObject.pokemon)
                    {
                        firstanswers.Add(pkm.name);

                    }
                }));
            }
            else { }

            if (!item.input2.GetComponent<TMP_Text>().enabled)
            {
                var img = item.input2.GetComponentInChildren<Image>(true);
                StartCoroutine(FindAnswersCoroutine("type/" + possibleQuestions.TypeId[img.sprite], (jsonAnswer) =>
                {
                    var jsonObject = JsonUtility.FromJson<typeJson>(jsonAnswer);
                    string typeName = jsonObject.name;
                    Debug.Log("type Name: " + typeName + "input name: " + item.name);
                    foreach (var pkm in jsonObject.pokemon)
                    {
                        secondanswers.Add(pkm.name);
                    }
                }));
            }
            else { }

            item.answers = firstanswers.Intersect(secondanswers).ToList();


        }
    }

}
[System.Serializable]
public class typeJson
{
    public string name;
    public List<PokemonDetails> pokemon;
}
[System.Serializable]
public class PokemonDetails
{
    public string name;
    public string url;
}