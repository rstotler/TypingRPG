using UnityEngine;

public class BattleWord : MonoBehaviour
{
    float decayTimer = 1.0f;

    void Update()
    {
        decayTimer -= Time.deltaTime;
        if(decayTimer <= 0.0)
            GameObject.Destroy(gameObject);
    }
}
