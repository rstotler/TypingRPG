using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuRuneSlot : MonoBehaviour
{
    public TMP_Text textComponent;
    public Image imageComponent;

    void Awake()
    {
        textComponent = transform.Find("Text").gameObject.GetComponent<TMP_Text>();
        imageComponent = transform.Find("Icon").gameObject.GetComponent<Image>();

        textComponent.fontMaterial = new Material(textComponent.fontMaterial);
        textComponent.color = new Color(0.0f, 0.0f, 0.0f);
    }

    public void LoadSlotData(Rune rune)
    {
        if(rune != null) {
            textComponent.text = rune.name;
            imageComponent.sprite = Resources.Load<Sprite>("Images/UI/MenuBullet");
        }

        else {
            textComponent.text = "-";
            imageComponent.sprite = Resources.Load<Sprite>("Images/UI/MenuBulletHollow");
        }
    }
}
