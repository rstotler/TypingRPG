using UnityEngine;
using UnityEngine.UI;

public class FX_MultiEffectController : MonoBehaviour
{
    public Material material;

    bool colorFlashIsActive = false;
    float colorFlashUpSpeed = 14.0f;
    float colorFlashDownSpeed = 17.0f;
    float pauseSpeed = 15.0f;
    float colorFlashTimer = 0.0f;
    float pauseTimer = -1.0f;
    int colorFlashDirection = 1;
    public int colorFlashMaxCount = 1;
    public int colorFlashCount = 0;

    bool alphaFadeIsActive = false;
    float alphaFadeTimer = 0.0f;
    float alphaFadeSpeed = 0.60f;

    void Awake()
    {
        material = GetComponent<Image>().material;
    }

    void Update()
    {
        if(colorFlashIsActive)
            UpdateColorFlash();
        if(alphaFadeIsActive)
            UpdateAlphaFade();
    }

    public void StartColorFlash(Color targetColor, int colorFlashMaxCount, float colorFlashUpSpeed, float colorFlashDownSpeed, float pauseSpeed)
    {
        colorFlashIsActive = true;
        colorFlashTimer = 0.0f;
        colorFlashDirection = 1;
        this.colorFlashMaxCount = colorFlashMaxCount;
        colorFlashCount = 0;

        this.colorFlashUpSpeed = colorFlashUpSpeed;
        this.colorFlashDownSpeed = colorFlashDownSpeed;
        this.pauseSpeed = pauseSpeed;

        material.SetFloat("_ColorFlashEnabled", 1.0f);
        material.SetColor("_ColorFlashColor", targetColor);
    }

    public void StartColorFlash(Color targetColor, int colorFlashMaxCount)
    {
        StartColorFlash(targetColor, colorFlashMaxCount, 14.0f, 17.0f, 15.0f);
    }

    void UpdateColorFlash()
    {
        float colorFlashSpeed = colorFlashUpSpeed;
        if(colorFlashDirection == -1) colorFlashSpeed = colorFlashDownSpeed;

        if(pauseTimer == -1.0)
            colorFlashTimer += colorFlashSpeed * colorFlashDirection * Time.deltaTime;

        if(pauseTimer >= 0.0) {
            pauseTimer += pauseSpeed * Time.deltaTime;
            if(pauseTimer >= 1.0)
                pauseTimer = -1.0f;
        }

        else if(colorFlashDirection == 1 && colorFlashTimer >= 1.0) {
            colorFlashTimer = 1.0f;
            colorFlashDirection = -1;
        }

        else if(colorFlashDirection == -1 && colorFlashTimer <= 0.0) {
            colorFlashCount += 1;

            if(colorFlashCount < colorFlashMaxCount) {
                colorFlashTimer = 0.0f;
                colorFlashDirection = 1;
                pauseTimer = 0.0f;
            }

            else {
                colorFlashIsActive = false;
                material.SetFloat("_ColorFlashEnabled", 0.0f);
            }
        }

        if(pauseTimer == -1.0)
            material.SetFloat("_ColorFlashAlpha", colorFlashTimer);
    }

    public void StartAlphaFade()
    {
        alphaFadeIsActive = true;
        alphaFadeTimer = 0.0f;
    }

    void UpdateAlphaFade()
    {
        alphaFadeTimer += Time.deltaTime * alphaFadeSpeed;
        if(alphaFadeTimer > 1.0) alphaFadeTimer = 1.0f;

        if(alphaFadeTimer == 1.0)
            alphaFadeIsActive = false;

        material.SetFloat("_AlphaFadeAlpha", 1.0f - alphaFadeTimer);
    }
}
