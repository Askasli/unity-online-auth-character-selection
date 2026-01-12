using System.Linq;
using UnityEngine;

[CreateAssetMenu(menuName="Rift/CharacterDatabase")]
public class CharacterDatabase : ScriptableObject
{
    [Tooltip("All available character definitions")]
    public CharacterDefinition[] allDefinitions;
    public CharacterDefinition GetDefinition(int id) => allDefinitions.FirstOrDefault(d => d.id == id);
}