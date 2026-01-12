using UnityEngine;

// что реально видит игрок (можно добавить Level, Progress и т.д.)
public class PlayerCharacter
{
    public CharacterDefinition definition;   // ссылка на Warrior_Female или Mage_Male
    public string serverGuid;                // уникальный id с сервера
    public int    level;
}
