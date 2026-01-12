using UnityEngine;
[ExecuteAlways]
public class ArraySlicePreview : MonoBehaviour {
    public Texture2DArray array;
    [Range(0, 31)] public int slice;
    void OnValidate() {
        var tex2D = new Texture2D(array.width, array.height, array.format, array.mipmapCount > 1);
        // копируем только базовый MIP-уровень
        Graphics.CopyTexture(array, slice, 0, tex2D, 0, 0);
        GetComponent<Renderer>().sharedMaterial.mainTexture = tex2D;
    }
}