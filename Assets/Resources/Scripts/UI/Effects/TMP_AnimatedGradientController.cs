using UnityEngine;
using TMPro;

[RequireComponent(typeof(TMP_Text))]
public class TMP_AnimatedGradientController : MonoBehaviour
{
    [Header("Material")]
    public Material baseMaterial;

    [Header("Gradient")]
    public Gradient gradient;
    public float gradientSpeed = 1f;
    public float gradientScale = 0.1f;
    public float gradientOffset = 0f;

    TMP_Text tmp;
    public Material runtimeMaterial;
    Texture2D gradientTexture;

    void Awake()
    {
        tmp = GetComponent<TMP_Text>();

        runtimeMaterial = new Material(baseMaterial);
        tmp.fontMaterial = runtimeMaterial;

        CreateGradientTexture();
        ApplyMaterialSettings();
    }

    void Update()
    {
        runtimeMaterial.SetFloat("_GradientSpeed", gradientSpeed);
        runtimeMaterial.SetFloat("_GradientScale", gradientScale);
        runtimeMaterial.SetFloat("_GradientOffset", gradientOffset);
    }

    void CreateGradientTexture()
    {
        gradientTexture = new Texture2D(256, 1, TextureFormat.RGBA32, false);
        gradientTexture.wrapMode = TextureWrapMode.Clamp;
        gradientTexture.filterMode = FilterMode.Bilinear;

        for(int i = 0; i < 256; i++) {
            float t = i / 255f;
            gradientTexture.SetPixel(i, 0, gradient.Evaluate(t));
        }

        gradientTexture.Apply();
        runtimeMaterial.SetTexture("_GradientTex", gradientTexture);
    }

    void ApplyMaterialSettings()
    {
        runtimeMaterial.SetFloat("_GradientSpeed", gradientSpeed);
        runtimeMaterial.SetFloat("_GradientScale", gradientScale);
        runtimeMaterial.SetFloat("_GradientOffset", gradientOffset);
    }

    public void ApplyToSubstring(int startIndex, int length)
    {
        tmp.ForceMeshUpdate();
        TMP_TextInfo textInfo = tmp.textInfo;

        for(int i = 0; i < textInfo.characterCount; i++) {
            TMP_CharacterInfo charInfo = textInfo.characterInfo[i];
            if(!charInfo.isVisible)
                continue;

            int matIndex = charInfo.materialReferenceIndex;
            int vertIndex = charInfo.vertexIndex;

            Color32[] colors = textInfo.meshInfo[matIndex].colors32;
            bool inside = i >= startIndex && i < startIndex + length;
            Color32 c = inside ? Color.white : Color.black;

            colors[vertIndex + 0] = c;
            colors[vertIndex + 1] = c;
            colors[vertIndex + 2] = c;
            colors[vertIndex + 3] = c;
        }

        for(int i = 0; i < textInfo.meshInfo.Length; i++)
            textInfo.meshInfo[i].mesh.colors32 = textInfo.meshInfo[i].colors32;

        tmp.UpdateGeometry(tmp.mesh, 0);
    }
}
