using System.Collections.Generic;
using UnityEngine;

public class Menu : MonoBehaviour
{
    public float CORNER_SIZE = 25.0f;

    public float resizeTimer = 1.0f;
    bool moveOnlyCheck = false;
    float resizeSpeed = 6.0f;
    public Vector2 currentSize;
    Vector2 currentLocation;
    Vector2 targetSize;
    Vector2 targetLocation;
    public bool justFinishedOpening = false;

    float shakeTimer = 0.0f;
    float shakeDuration = 0.0f;
    float shakeStrength = 0.0f;
    Vector2 shakePosition;

    GameObject background;
    Dictionary<string, GameObject> borderDict = new Dictionary<string, GameObject>();

    protected virtual void Awake()
    {
        if(transform.Find("Background") != null)
            background = transform.Find("Background").Find("Image").gameObject;

        borderDict.Add("Top Left", transform.Find("Border").Find("TopLeft").gameObject);
        borderDict.Add("Top Right", transform.Find("Border").Find("TopRight").gameObject);
        borderDict.Add("Bottom Left", transform.Find("Border").Find("BottomLeft").gameObject);
        borderDict.Add("Bottom Right", transform.Find("Border").Find("BottomRight").gameObject);
        borderDict.Add("Top", transform.Find("Border").Find("Top").gameObject);
        borderDict.Add("Bottom", transform.Find("Border").Find("Bottom").gameObject);
        borderDict.Add("Left", transform.Find("Border").Find("Left").gameObject);
        borderDict.Add("Right", transform.Find("Border").Find("Right").gameObject);

        currentSize = new Vector2(borderDict["Top"].gameObject.GetComponent<RectTransform>().sizeDelta.x + (CORNER_SIZE * 2), borderDict["Left"].gameObject.GetComponent<RectTransform>().sizeDelta.y + (CORNER_SIZE * 2));
    }

    protected virtual void Update()
    {
        if(justFinishedOpening)
            justFinishedOpening = false;

        if(resizeTimer < 1.0) {
            resizeTimer += Time.deltaTime * resizeSpeed;
            if(resizeTimer > 1.0) resizeTimer = 1.0f;

            if(!moveOnlyCheck)
                UpdateResizeMenu();

            UpdateMoveMenu();

            if(resizeTimer == 1.0) {
                currentSize = new Vector2(borderDict["Top"].gameObject.GetComponent<RectTransform>().sizeDelta.x + (CORNER_SIZE * 2), borderDict["Left"].gameObject.GetComponent<RectTransform>().sizeDelta.y + (CORNER_SIZE * 2));
                justFinishedOpening = true;
            }
        }

        else {
            if(shakeTimer > 0.0)
                UpdateShakeEffect();
        }
    }

    public void InitiateShake(float duration, float strength)
    {
        shakeDuration = duration;
        shakeTimer = duration;
        shakeStrength = strength;
        shakePosition = transform.GetComponent<RectTransform>().anchoredPosition;
    }

    void UpdateShakeEffect()
    {
        shakeTimer -= Time.deltaTime;

        float progress = 1.0f - (shakeTimer / shakeDuration);
        float damper = 1.0f - progress;
        float shakeTime = shakeDuration - shakeTimer;
        float y = Mathf.PerlinNoise(shakeTime * 30.0f, 0.0f) * 2.0f - 1.0f;

        transform.GetComponent<RectTransform>().anchoredPosition = shakePosition + new Vector2(0.0f, y) * shakeStrength * damper;

        if(shakeTimer <= 0.0)
            transform.GetComponent<RectTransform>().anchoredPosition = shakePosition;
    }

    public void SetBorderSize(Vector2 newSize)
    {
        borderDict["Left"].GetComponent<RectTransform>().sizeDelta = new Vector2(CORNER_SIZE, newSize.y - (CORNER_SIZE * 2.0f));
        borderDict["Right"].GetComponent<RectTransform>().sizeDelta = new Vector2(CORNER_SIZE, newSize.y - (CORNER_SIZE * 2.0f));
        borderDict["Bottom"].GetComponent<RectTransform>().sizeDelta = new Vector2(newSize.x - (CORNER_SIZE * 2.0f), CORNER_SIZE);
        borderDict["Top"].GetComponent<RectTransform>().sizeDelta = new Vector2(newSize.x - (CORNER_SIZE * 2.0f), CORNER_SIZE);

        borderDict["Left"].GetComponent<RectTransform>().anchoredPosition = new Vector2(0, newSize.y - CORNER_SIZE);
        borderDict["Right"].GetComponent<RectTransform>().anchoredPosition = new Vector2(newSize.x - CORNER_SIZE, newSize.y - CORNER_SIZE);
        borderDict["Bottom Right"].GetComponent<RectTransform>().anchoredPosition = new Vector2(newSize.x - CORNER_SIZE, 0);
        borderDict["Top Left"].GetComponent<RectTransform>().anchoredPosition = new Vector2(0, newSize.y - CORNER_SIZE);
        borderDict["Top Right"].GetComponent<RectTransform>().anchoredPosition = new Vector2(newSize.x - CORNER_SIZE, newSize.y - CORNER_SIZE);
        borderDict["Top"].GetComponent<RectTransform>().anchoredPosition = new Vector2(CORNER_SIZE, newSize.y - CORNER_SIZE);
        borderDict["Bottom"].GetComponent<RectTransform>().anchoredPosition = new Vector2(CORNER_SIZE, 0);
        borderDict["Bottom Left"].GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);

        if(background != null) {
            Vector2 backgroundSize = new Vector2(newSize.x, newSize.y);
            backgroundSize.x -= CORNER_SIZE;
            backgroundSize.y -= CORNER_SIZE;
            background.GetComponent<RectTransform>().sizeDelta = backgroundSize;
            background.GetComponent<RectTransform>().anchoredPosition = new Vector2(CORNER_SIZE / 2.0f, backgroundSize.y + (CORNER_SIZE / 2.0f));
        }

        currentSize = new Vector2(borderDict["Top"].gameObject.GetComponent<RectTransform>().sizeDelta.x + (CORNER_SIZE * 2), borderDict["Left"].gameObject.GetComponent<RectTransform>().sizeDelta.y + (CORNER_SIZE * 2));
    }

    public void ResizeMenu(Vector2 newSize, Vector2 newLocation, bool instantResize)
    {
        resizeTimer = 0.0f;
        moveOnlyCheck = false;

        Transform menuParent = gameObject.transform.parent;
        int previousIndex = gameObject.transform.GetSiblingIndex();
        gameObject.transform.SetParent(UI.OVERWORLD_UI.transform.parent.transform, true);

        currentSize = new Vector2(borderDict["Top"].gameObject.GetComponent<RectTransform>().sizeDelta.x + (CORNER_SIZE * 2), borderDict["Left"].gameObject.GetComponent<RectTransform>().sizeDelta.y + (CORNER_SIZE * 2));
        currentLocation = gameObject.GetComponent<RectTransform>().anchoredPosition;
        
        gameObject.transform.SetParent(menuParent, true);
        gameObject.transform.SetSiblingIndex(previousIndex);

        targetSize = newSize;
        targetLocation = newLocation;

        if(instantResize) {
            resizeTimer = 0.99999f;
            UpdateResizeMenu();
        }
    }

    public void MoveMenu(Vector2 newLocation, bool instantMove)
    {
        resizeTimer = 0.0f;
        moveOnlyCheck = true;

        Transform menuParent = gameObject.transform.parent;
        int previousIndex = gameObject.transform.GetSiblingIndex();
        gameObject.transform.SetParent(UI.OVERWORLD_UI.transform.parent.transform, true);

        currentLocation = gameObject.GetComponent<RectTransform>().anchoredPosition;

        gameObject.transform.SetParent(menuParent, true);
        gameObject.transform.SetSiblingIndex(previousIndex);

        targetLocation = newLocation;

        if(instantMove) {
            resizeTimer = 0.99999f;
            UpdateMoveMenu();
        }
    }

    void UpdateResizeMenu()
    {
        Vector2 newSizeDiff = new Vector2(targetSize.x - currentSize.x, targetSize.y - currentSize.y);

        float horizontalSize = (currentSize.x - (CORNER_SIZE * 2)) + (newSizeDiff.x * resizeTimer);
        borderDict["Top"].GetComponent<RectTransform>().sizeDelta = new Vector2(horizontalSize, borderDict["Top"].GetComponent<RectTransform>().sizeDelta.y);
        borderDict["Bottom"].GetComponent<RectTransform>().sizeDelta = new Vector2(horizontalSize, borderDict["Bottom"].GetComponent<RectTransform>().sizeDelta.y);

        float verticalSize = (currentSize.y - (CORNER_SIZE * 2)) + (newSizeDiff.y * resizeTimer);
        borderDict["Left"].GetComponent<RectTransform>().sizeDelta = new Vector2(borderDict["Left"].GetComponent<RectTransform>().sizeDelta.x, verticalSize);
        borderDict["Right"].GetComponent<RectTransform>().sizeDelta = new Vector2(borderDict["Right"].GetComponent<RectTransform>().sizeDelta.x, verticalSize);

        Vector3 rightPosition = borderDict["Right"].transform.localPosition;
        rightPosition.x = (currentSize.x - CORNER_SIZE) + (newSizeDiff.x * resizeTimer);
        borderDict["Right"].transform.localPosition = rightPosition;

        Vector3 topRightPosition = borderDict["Top Right"].transform.localPosition;
        topRightPosition.x = (currentSize.x - CORNER_SIZE) + (newSizeDiff.x * resizeTimer);
        borderDict["Top Right"].transform.localPosition = topRightPosition;

        Vector3 bottomLeftPosition = borderDict["Left"].GetComponent<RectTransform>().anchoredPosition;
        bottomLeftPosition.y -= CORNER_SIZE + borderDict["Left"].GetComponent<RectTransform>().sizeDelta.y;
        borderDict["Bottom Left"].GetComponent<RectTransform>().anchoredPosition = bottomLeftPosition;

        Vector3 bottomRightPosition = borderDict["Right"].GetComponent<RectTransform>().anchoredPosition;
        bottomRightPosition.y -= CORNER_SIZE + borderDict["Right"].GetComponent<RectTransform>().sizeDelta.y;
        borderDict["Bottom Right"].GetComponent<RectTransform>().anchoredPosition = bottomRightPosition;

        Vector3 bottomPosition = borderDict["Bottom"].GetComponent<RectTransform>().anchoredPosition;
        bottomPosition.y = bottomRightPosition.y;
        borderDict["Bottom"].GetComponent<RectTransform>().anchoredPosition = bottomPosition;

        if(background != null) {
            Vector2 backgroundSize = currentSize;
            backgroundSize.x -= CORNER_SIZE;
            backgroundSize.y -= CORNER_SIZE;
            backgroundSize.x += (newSizeDiff.x) * resizeTimer;
            backgroundSize.y += (newSizeDiff.y) * resizeTimer;
            background.GetComponent<RectTransform>().sizeDelta = backgroundSize;
        }
    }

    public void UpdateMoveMenu()
    {
        Vector2 positionDiff = targetLocation - currentLocation;
        positionDiff *= resizeTimer;

        Transform menuParent = gameObject.transform.parent;
        int previousIndex = gameObject.transform.GetSiblingIndex();
        gameObject.transform.SetParent(UI.OVERWORLD_UI.transform.parent.transform, true);

        transform.gameObject.GetComponent<RectTransform>().anchoredPosition = currentLocation + positionDiff;

        gameObject.transform.SetParent(menuParent, true);
        gameObject.transform.SetSiblingIndex(previousIndex);
    }
}
