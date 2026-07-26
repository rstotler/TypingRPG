using UnityEngine;

public class EnemySelectReticle : MonoBehaviour
{
    public static EnemySelectReticle Instance;

    GameObject topLeft;
    GameObject topRight;
    GameObject bottomLeft;
    GameObject bottomRight;

    float growSize = 0.05f;
    float animationSpeed = 3.50f;

    void Awake()
    {
        Instance = this;

        topLeft = transform.Find("Top Left").gameObject;
        topRight = transform.Find("Top Right").gameObject;
        bottomLeft = transform.Find("Bottom Left").gameObject;
        bottomRight = transform.Find("Bottom Right").gameObject;
    }

    void Update()
    {
        float offset = Mathf.Sin(Time.time * animationSpeed) * 100.0f;

        topLeft.GetComponent<RectTransform>().anchoredPosition = new Vector3(offset * growSize, -offset * growSize, 0.0f);
        topRight.GetComponent<RectTransform>().anchoredPosition = new Vector3(-offset * growSize, -offset * growSize, 0.0f);
        bottomLeft.GetComponent<RectTransform>().anchoredPosition = new Vector3(offset * growSize, offset * growSize, 0.0f);
        bottomRight.GetComponent<RectTransform>().anchoredPosition = new Vector3(-offset * growSize, offset * growSize, 0.0f);
    }
}
