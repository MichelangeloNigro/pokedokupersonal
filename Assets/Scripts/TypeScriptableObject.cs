using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "Type_", menuName = "ScriptableObjects/TypesList", order = 1)]

public class TypeScriptableObject : ScriptableObject
{
    public string typeName;
    public List<string> pokemons;
}
