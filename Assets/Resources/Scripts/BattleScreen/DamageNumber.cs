using UnityEngine;

public class DamageNumber : MonoBehaviour
{
    float decayTimer = 2.50f;

    void Update()
    {
        decayTimer -= Time.deltaTime;
        if(decayTimer <= 0.0)
            GameObject.Destroy(gameObject);
    }
}
