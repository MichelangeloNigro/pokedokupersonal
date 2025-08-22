using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
public class pokeApiRequester : Singleton<pokeApiRequester> 
{
    string urlPokemon = "https://pokeapi.co/api/v2/";
    public string answer="";

    public IEnumerator saveSprite(string url, string name)
    {
        // Start the UnityWebRequest to download the image
        UnityWebRequest www = UnityWebRequestTexture.GetTexture(url);
        yield return www.SendWebRequest();

        // Check for errors
        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.Log("Failed to download image: " + name +" with url: "+ url);
        }
        else
        {
            // Get the downloaded texture
            Texture2D texture = DownloadHandlerTexture.GetContent(www);

            // Convert texture to bytes
            byte[] bytes = texture.EncodeToPNG();

            // Save the bytes to a file in the persistent data path
            string filePath = Application.dataPath+"\\Sprites\\Pokemons\\"+ name+".png";
            File.WriteAllBytes(filePath, bytes); 
            Debug.Log("Saved: " + name);


        }
    }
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
