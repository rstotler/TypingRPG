using UnityEngine;

public class AttackEffectController : MonoBehaviour
{
    protected Attack attack = null;
    protected Mob targetMob = null;

    protected float decayTimer = 0.0f;

    public void Update()
    {
        if(decayTimer > 0.0) {
            decayTimer -= Time.deltaTime;
            if(decayTimer <= 0.0) {
                GameObject.Destroy(gameObject);
                
                if(attack != null)
                    attack.destroyCheck = true;
            }
        }
    }

    public static Vector2 FindPointOnCircumference(Vector2 centerPoint, float radius, float angleInDegrees)
    {
        float angleInRadians = angleInDegrees * Mathf.Deg2Rad;
        float x = centerPoint.x + radius * Mathf.Cos(angleInRadians);
        float y = centerPoint.y + radius * Mathf.Sin(angleInRadians);

        return new Vector2(x, y);
    }
}
