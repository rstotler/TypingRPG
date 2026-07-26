using UnityEngine;
using UnityEngine.UI;

public class FX_ScreenWipe : MonoBehaviour
{
    float defaultDuration = 0.50f;
    float duration;
    float timer;

    bool isClosing;
    bool isOpening;

    Material mat;

    void Awake()
    {
        mat = GetComponent<Image>().material;
    }

    public void CloseScreen()
    {
        timer = 0.0f;
        isClosing = true;
        isOpening = false;
        duration = defaultDuration;

        if(gameObject.GetComponent<Image>().material.shader.name.Equals("FX/ScreenWipeSplit"))
            gameObject.GetComponent<Image>().material.SetFloat("_Direction", Random.Range(0, 2));
    }

    public void CloseScreen(float duration)
    {
        CloseScreen();
        this.duration = duration;
    }

    public void OpenScreen()
    {
        timer = 0.0f;
        isOpening = true;
        isClosing = false;
        duration = defaultDuration;
    }

    public void OpenScreen(float duration)
    {
        OpenScreen();
        this.duration = duration;
    }

    void Update()
    {
        if (isOpening)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / duration);
            mat.SetFloat("_Progress", t);

            if (t >= 1f)
                isOpening = false;
        }

        if (isClosing)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / duration);
            mat.SetFloat("_Progress", 1f - t);

            if (t >= 1f)
                isClosing = false;
        }
    }
}
