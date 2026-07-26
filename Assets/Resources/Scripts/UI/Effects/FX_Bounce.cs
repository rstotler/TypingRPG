using TMPro;
using UnityEngine;

public class FX_Bounce : MonoBehaviour
{
    public float bounceSpeed = 6.0f;
    public float bounceAmplitude = 2.20f;
    public int maxBounces = 5;
    public float countdownTimer = 0.0f;
    public float bounceXDirection = 0.0f;
    float bounceTimer = 0.0f;
    float totalBounceTimer = 0.0f;
    int bounceCount = 0;

    Vector3 startPosition;
    bool startPositionInitialized = false;

    void Update()
    {
        if(!startPositionInitialized) {
            startPosition = transform.position;
            startPositionInitialized = true;
        }

        if(countdownTimer < 1.0) {
            countdownTimer += 2.50f * Time.deltaTime;
            
            if(countdownTimer >= 1.0 && !gameObject.GetComponent<TMP_Text>().enabled)
                gameObject.GetComponent<TMP_Text>().enabled = true;
        }

        else if(bounceCount < maxBounces) {
            bounceTimer += bounceSpeed * Time.deltaTime;
            totalBounceTimer += (bounceSpeed * Time.deltaTime) / maxBounces;
            float sinValue = Mathf.Sin(bounceTimer);
            float verticalDisplacement = sinValue * bounceAmplitude;

            if(sinValue <= 0.0) {
                bounceTimer = 0.0f;
                verticalDisplacement = 0.0f;
                bounceSpeed *= 1.20f;
                bounceAmplitude /= 1.50f;
                bounceCount += 1;
            }

            transform.position = startPosition + (transform.up * verticalDisplacement) + (transform.right * bounceXDirection * totalBounceTimer);
        }
    }
}
