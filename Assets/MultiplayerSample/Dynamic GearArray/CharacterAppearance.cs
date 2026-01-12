// Assets/Scripts/Equipment/CharacterAppearance.cs
using UnityEngine;


public class CharacterAppearance : MonoBehaviour
{
    public DualResProvider headProv, bodyProv, shoesProv, cloakProv;

    public string headID, bodyID, shoesID, cloakID;   // item IDs
    public Color  tint = Color.white;

    SkinnedMeshRenderer _rend; MaterialPropertyBlock _mpb;

    void Awake()
    {
        _rend = GetComponent<SkinnedMeshRenderer>();
        _mpb  = new MaterialPropertyBlock();
    }

    public void Apply(Texture2D head2K, Texture2D head4K,
        Texture2D body2K, Texture2D body4K,
        Texture2D shoes2K,Texture2D shoes4K,
        Texture2D cloak2K,Texture2D cloak4K)
    {
        var head  = headProv .GetSlice(headID,  head2K,  head4K);
        var body  = bodyProv .GetSlice(bodyID,  body2K,  body4K);
        var shoes = shoesProv.GetSlice(shoesID, shoes2K, shoes4K);
        var cloak = cloakProv.GetSlice(cloakID, cloak2K, cloak4K);

        _rend.GetPropertyBlock(_mpb);
        _mpb.SetTexture("_HeadArray", head.array);   _mpb.SetInt("_HeadSlice", head.slice);
        _mpb.SetTexture("_BodyArray", body.array);   _mpb.SetInt("_BodySlice", body.slice);
        _mpb.SetTexture("_ShoesArray", shoes.array); _mpb.SetInt("_ShoesSlice", shoes.slice);
        _mpb.SetTexture("_CloakArray", cloak.array); _mpb.SetInt("_CloakSlice", cloak.slice);
        _mpb.SetColor ("_Tint", tint);
        _rend.SetPropertyBlock(_mpb);
    }
}