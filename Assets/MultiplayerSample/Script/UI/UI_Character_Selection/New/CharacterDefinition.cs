// Assets/SO/CharacterDefinition.cs
using UnityEngine;

[CreateAssetMenu(menuName = "Rift/CharacterDefinition", fileName = "NewCharacterDefinition")]
public class CharacterDefinition : ScriptableObject
{
    [Header("Identity")]
    public int    id;           
    public string charName;    

    [Header("Gameplay")]
    public ClassType classType; 

    [Header("UI & Preview")]
    public Sprite     icon;         
    public GameObject previewPrefab;
    public GameObject runtimePrefab;
    public string     description;  
}