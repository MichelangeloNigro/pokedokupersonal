using UnityEngine;
using UnityEditor;
using System.IO;

[CustomEditor(typeof(DatabaseScriptable))]
public class PokedexEditor : Editor
{
    private string spritesPath = "Assets/Sprites/Pokemons/"; // Path to your sprites folder

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        DatabaseScriptable pokedex = (DatabaseScriptable)target;

        GUILayout.Space(10);

        if (GUILayout.Button("Assign Sprites"))
        {
            AssignSpritesToPokedex(pokedex);
        }

        //if (GUILayout.Button("Update Sprite"))
        //{
        //    UpdateSprites(pokedex);
        //}
    }

    //void UpdateSprites(DatabaseScriptable pokedex)
    //{

    //    EditorUtility.SetDirty(pokedex);
    //    AssetDatabase.SaveAssets();
    //    AssetDatabase.Refresh();
    //}
    void AssignSpritesToPokedex(DatabaseScriptable pokedex)
    {
        string[] spriteFiles = Directory.GetFiles(spritesPath, "*.png");

        foreach (string file in spriteFiles)
        {
            string fileName = Path.GetFileNameWithoutExtension(file);

            pkmToSave pokemonData = pokedex.Pokedex.Find(x => x.name == fileName);

            if (pokemonData != null)
            {
                Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(file);
                if (sprite != null)
                {
                    pokemonData.img = sprite;
                }
            }
        }

        EditorUtility.SetDirty(pokedex);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }
}
