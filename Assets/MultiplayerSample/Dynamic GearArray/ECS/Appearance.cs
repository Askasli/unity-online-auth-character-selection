// Assets/Scripts/ECS/Appearance.cs
using Unity.Mathematics;

public struct Appearance
{
    public byte headSlice, bodySlice, shoesSlice, cloakSlice;
    public byte meshIndex;          // вариант силуета
    public float4 tint;             // доп-цвет (RGBA 0-1)
}