using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "Data Dictionary", menuName = "ScriptableObjects/ValueRappresentation", order = 1)]

// Your dictionary using the custom KeyWrapper
public class QuestionDictionary : SerializedScriptableObject
{
    public Dictionary<Sprite, string> TypeId = new Dictionary<Sprite, string>();
    public Dictionary<string, string> CharateristicId = new Dictionary<string, string>();

}
