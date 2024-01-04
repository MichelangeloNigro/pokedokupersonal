using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
public class pokeApiRequester : Singleton<pokeApiRequester> 
{
    string urlPokemon = "https://pokeapi.co/api/v2/";
    public string answer="";
    public IEnumerator GetRequest(string uri)
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Get(urlPokemon + uri))
        {
            // Request and wait for the desired page.
            yield return webRequest.SendWebRequest();

            string[] pages = uri.Split('/');
            int page = pages.Length - 1;
            switch (webRequest.result)
            {
                case UnityWebRequest.Result.ConnectionError:
                case UnityWebRequest.Result.DataProcessingError:
                    answer=webRequest.error;
                    break;
                case UnityWebRequest.Result.ProtocolError:
                    answer=webRequest.error;
                    break;
                case UnityWebRequest.Result.Success:
                    answer=webRequest.downloadHandler.text;
                    break;
            }
        }
    }
    public IEnumerator GetRequestFulluri(string uri)
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Get(uri))
        {
            // Request and wait for the desired page.
            yield return webRequest.SendWebRequest();

            string[] pages = uri.Split('/');
            int page = pages.Length - 1;
            switch (webRequest.result)
            {
                case UnityWebRequest.Result.ConnectionError:
                case UnityWebRequest.Result.DataProcessingError:
                    answer = webRequest.error;
                    break;
                case UnityWebRequest.Result.ProtocolError:
                    answer = webRequest.error;
                    break;
                case UnityWebRequest.Result.Success:
                    answer = webRequest.downloadHandler.text;
                    break;
            }
        }
    }
}
