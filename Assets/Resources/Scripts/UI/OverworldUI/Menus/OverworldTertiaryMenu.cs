using TMPro;
using UnityEngine;

public class OverworldTertiaryMenu : Menu
{
    public static OverworldTertiaryMenu Instance;

    public static GameObject TEXT_CONTAINER;

    public static GameObject headerText;
    public static GameObject bodyText;

    void Awake()
    {
        base.Awake();

        Instance = this;

        TEXT_CONTAINER = transform.Find("Contents").gameObject;

        headerText = TEXT_CONTAINER.transform.Find("Header Text").gameObject;
        bodyText = TEXT_CONTAINER.transform.Find("Body Text").gameObject;
    }

    void Start()
    {
        gameObject.SetActive(false);
    }

    void Update()
    {
        base.Update();

        // Menu Just Finished Resizing //
        if(justFinishedOpening) {

            // Just Finished Opening (Load Shop Screen Data) //
            if(OverworldLogic.currentActiveShop != null
            && currentSize.y == 180.0f) {
                Shop.ResetMenuInput();

                TEXT_CONTAINER.SetActive(true);
                headerText.SetActive(true);
                bodyText.SetActive(true);

                Vector2 fontDeltaSize = new Vector2(currentSize.x - (CORNER_SIZE * 2) - 10.0f, (currentSize.y - (CORNER_SIZE * 2)) / 2);

                headerText.GetComponent<RectTransform>().sizeDelta = fontDeltaSize;
                headerText.GetComponent<RectTransform>().anchoredPosition = new Vector2(CORNER_SIZE, -currentSize.y + (CORNER_SIZE / 2) + (fontDeltaSize.y * 2));
                headerText.GetComponent<TMP_Text>().alignment = TextAlignmentOptions.Right;
                headerText.GetComponent<TMP_Text>().fontSize = 47.0f;
                headerText.GetComponent<TMP_Text>().text = "Buy";

                bodyText.GetComponent<RectTransform>().sizeDelta = fontDeltaSize;
                bodyText.GetComponent<RectTransform>().anchoredPosition = new Vector2(CORNER_SIZE, -currentSize.y + (CORNER_SIZE / 2) + fontDeltaSize.y);
                bodyText.GetComponent<TMP_Text>().alignment = TextAlignmentOptions.Right;
                bodyText.GetComponent<TMP_Text>().fontSize = 47.0f;
                bodyText.GetComponent<TMP_Text>().text = "Sell";

                headerText.GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 0);
                bodyText.GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 0);
            }

            // Just Finished Closing (Load Shop Buy OR Sell Screen) //
            else if(OverworldLogic.currentActiveShop != null
            && currentSize.y == 50.0f) {
                gameObject.SetActive(false);
                OverworldAreaMenu.OVERWORLD_SCREEN_OBJECTS.SetActive(true);

                Shop.ResetMenuInput();

                if(Shop.shopMenuLevel.Equals("Buy")) {
                    OverworldAreaMenu.Instance.LoadShopBuyMenuData();
                    Shop.shopMenuIndex = 0;
                }
                else if(Shop.shopMenuLevel.Equals("Sell")) {
                    OverworldAreaMenu.Instance.LoadShopSellMenuData();
                    Shop.shopMenuIndex = 0;
                }
            }
        }
    }

    public void LoadSelectedItemMenu(Item targetItem)
    {
        SetBorderSize(OverworldUI.OVERWORLD_TERTIARY_ITEMS_MENU_SIZE);

        Vector3 menuPosition = transform.localPosition;
        menuPosition.x = OverworldAreaMenu.Instance.transform.localPosition.x;
        menuPosition.y = -473.0f;
        transform.localPosition = menuPosition;

        headerText.GetComponent<TMP_Text>().text = targetItem.name;
        headerText.GetComponent<TMP_Text>().fontSize = 55.0f;
        headerText.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(currentSize.x - (CORNER_SIZE * 2) - 20.0f, 80.0f);
        headerText.GetComponent<TMP_Text>().alignment = TextAlignmentOptions.Left;

        Vector3 headerPosition = headerText.transform.localPosition;
        headerPosition.x = 35.0f;
        headerPosition.y = currentSize.y - headerText.GetComponent<RectTransform>().sizeDelta.y - (CORNER_SIZE / 2.0f);
        headerText.transform.localPosition = headerPosition;

        bodyText.GetComponent<TMP_Text>().text = targetItem.description;
        bodyText.GetComponent<TMP_Text>().fontSize = 30.0f;
        bodyText.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(currentSize.x - (CORNER_SIZE * 2) - 20.0f, currentSize.y - CORNER_SIZE - 80.0f - 15.0f);
        bodyText.GetComponent<TMP_Text>().alignment = TextAlignmentOptions.TopLeft;

        Vector3 bodyPosition = bodyText.transform.localPosition;
        bodyPosition.x = 35.0f;
        bodyPosition.y = CORNER_SIZE;
        bodyText.transform.localPosition = bodyPosition;

        gameObject.SetActive(true);

        headerText.GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 0);
        bodyText.GetComponent<TMP_AnimatedGradientController>().ApplyToSubstring(0, 0);
    }
}
