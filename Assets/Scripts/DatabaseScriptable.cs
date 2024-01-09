using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "Pkmns", menuName = "ScriptableObjects/Pokedex", order = 1)]

public class DatabaseScriptable : ScriptableObject
{
    public List<pkmToSave> Pokedex;
}
