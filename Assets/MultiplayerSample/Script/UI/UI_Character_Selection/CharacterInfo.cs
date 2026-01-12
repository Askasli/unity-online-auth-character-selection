using System;
using UnityEngine;

public enum ClassType { Warrior, Mage, Assassin, Support, All }

public class CharacterInfo
{
    public int     Id;
    public string     Name;
    public ClassType  Class;
    public Sprite     Icon;
    public GameObject PreviewPrefab;
    public string     Description;
}

