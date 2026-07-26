using UnityEngine;
using UnityEngine.UI;

public class EnemyAttackEffectController : MonoBehaviour
{
    string currentEffect = "";

    float maxAlpha = 0.90f;
    float colorFlashUpSpeed = 25.0f;
    float colorFlashDownSpeed = 20.0f;
    float pauseSpeed = 15.0f;

    float colorFlashTimer = 0.0f;
    float pauseTimer = -1.0f;
    int colorFlashDirection = 1;
    public int colorFlashMaxCount = 1;
    public int colorFlashCount = 0;
    public bool flashCountJustIncremented = false;

    Color targetColor = new Color(1.0f, 0.0f, 0.0f, 0.0f);

    void Update()
    {
        if(currentEffect.Equals("Color Flash"))
            UpdateColorFlash();
    }

    public void StartColorFlash(float maxAlpha, int colorFlashMaxCount, float colorFlashUpSpeed, float colorFlashDownSpeed, float pauseSpeed, Color targetColor)
    {
        currentEffect = "Color Flash";
        this.colorFlashUpSpeed = colorFlashUpSpeed;
        this.colorFlashDownSpeed = colorFlashDownSpeed;
        this.pauseSpeed = pauseSpeed;
        this.maxAlpha = maxAlpha;
        colorFlashTimer = 0.0f;
        pauseTimer = -1.0f;
        colorFlashDirection = 1;
        colorFlashCount = 0;
        this.colorFlashMaxCount = colorFlashMaxCount;
        this.targetColor = targetColor;
    }

    public void UpdateColorFlash()
    {
        if(flashCountJustIncremented)
            flashCountJustIncremented = false;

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
            colorFlashTimer = 0.0f;
            flashCountJustIncremented = true;

            if(colorFlashCount < colorFlashMaxCount) {
                colorFlashDirection = 1;
                pauseTimer = 0.0f;
            }
            else
                currentEffect = "";

            gameObject.GetComponent<Image>().color = targetColor;
        }

        if(pauseTimer == -1.0) {
            float colorFlashAlpha = colorFlashTimer * maxAlpha;
            if(colorFlashDirection == -1) colorFlashAlpha = colorFlashTimer * maxAlpha;

            Color currentColor = targetColor;
            targetColor.a = colorFlashAlpha;

            gameObject.GetComponent<Image>().color = targetColor;
        }
    }
}
