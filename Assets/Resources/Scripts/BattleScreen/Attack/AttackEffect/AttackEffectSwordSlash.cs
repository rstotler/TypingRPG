using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AttackEffectSwordSlash : AttackEffectController
{
    List<GameObject> particleGameObjects = new List<GameObject>();
    List<Vector3> startPositions = new List<Vector3>();
    List<Vector3> endPositions = new List<Vector3>();
    List<float> effectTimers = new List<float>();
    List<bool> colorFlashTriggered = new List<bool>();
    List<float> destroyParticleTimers = new List<float>();
    
    float effectSpeed = 10.0f;

    public void InitiateAttackEffect(Attack attack, Mob targetMob)
    {
        this.targetMob = targetMob;
        this.attack = attack;

        Vector3 targetPosition = targetMob.transform.position;
        float angle = Random.Range(0.0f, 360.0f);
        float range = Random.Range(4.5f, 5.0f);

        startPositions.Add(FindPointOnCircumference(targetPosition, range - 0.25f, angle));
        endPositions.Add(FindPointOnCircumference(targetPosition, range, angle + 180.0f));
        effectTimers.Add(0.0f);
        colorFlashTriggered.Add(false);
        destroyParticleTimers.Add(1.0f);

        GameObject particleGameObject = GameObject.Instantiate(Resources.Load<GameObject>("Prefabs/BattleScreen/AttackEffects/Particles/Sword Slash (Particle Effect)"));
        particleGameObject.name = "Sword Slash (Particle Effect)";
        particleGameObject.transform.parent = transform;

        particleGameObjects.Add(particleGameObject);
    }

    void Update()
    {
        base.Update();

        List<int> deleteParticleIndexList = new List<int>();

        for(int i = 0; i < particleGameObjects.Count; i++) {
            if(effectTimers[i] < 1.0) {
                effectTimers[i] += effectSpeed * Time.deltaTime;
                particleGameObjects[i].transform.position = Vector3.Lerp(startPositions[i], endPositions[i], effectTimers[i]);

                // Start Color Flash/Create Battle Words //
                if(effectTimers[i] >= .975 && !colorFlashTriggered[i]) {
                    Color colorFlashColor = new Color(1.0f, 0.0f, 0.0f);

                    // Block/Parry/Dodge OR Miss Attack //
                    if((targetMob.currentBattleAction != null && targetMob.currentBattleAction.attack != null
                    && (targetMob.currentBattleAction.attack.keyName.Equals("Block") || targetMob.currentBattleAction.attack.keyName.Equals("Parry") || targetMob.currentBattleAction.attack.keyName.Equals("Dodge")))
                    || (targetMob.destructionInitiated.Equals("Fleeing") && targetMob.gameObject.transform.Find("Image").GetComponent<Image>().material.GetFloat("_AlphaFadeAlpha") <= 0.50)) {
                        string battleWordString = "*Missed*";
                        
                        // Block/Parry/Dodge Attack //
                        if(targetMob.currentBattleAction != null && targetMob.currentBattleAction.attack != null) {
                            colorFlashColor = new Color(1.0f, 1.0f, 1.0f);

                            if(targetMob.currentBattleAction.attack.keyName.Equals("Block")) battleWordString = "*Blocked*";
                            else if(targetMob.currentBattleAction.attack.keyName.Equals("Parry")) battleWordString = "*Parried*";
                            else if(targetMob.currentBattleAction.attack.keyName.Equals("Dodge")) battleWordString = "*Dodged*";
                        }

                        Vector3 targetWordPosition = targetMob.gameObject.transform.position;
                        targetWordPosition.x -= (targetMob.gameObject.transform.Find("Image").GetComponent<RectTransform>().rect.width * UI.Instance.transform.localScale.x) / 1.80f;
                        targetWordPosition.y += (targetMob.gameObject.transform.Find("Image").GetComponent<RectTransform>().rect.height * UI.Instance.transform.localScale.y) * 0.05f;

                        Attack.CreateBattleWord(battleWordString, targetWordPosition);
                    }

                    // Attack Hit //
                    else {
                        int attackDamage = Random.Range(1, 10000);
                        attack.CreateDamageNumber(attackDamage);
                        if(targetMob != null) targetMob.currentHealth -= attackDamage;
                    }

                    if(!(targetMob.destructionInitiated.Equals("Fleeing") && targetMob.gameObject.transform.Find("Image").GetComponent<Image>().material.GetFloat("_AlphaFadeAlpha") <= 0.0)) {
                        colorFlashTriggered[i] = true;
                        targetMob.transform.Find("Image").gameObject.GetComponent<FX_MultiEffectController>().StartColorFlash(colorFlashColor, 1);
                    }

                    if(decayTimer == 0.0)
                        decayTimer = 1.50f;
                }
            }

            destroyParticleTimers[i] -= Time.deltaTime;
            if(destroyParticleTimers[i] <= 0.0) {
                deleteParticleIndexList.Add(i);
            }
        }

        for(int i = deleteParticleIndexList.Count - 1; i >= 0; i--) {
            GameObject.Destroy(particleGameObjects[i]);

            particleGameObjects.RemoveAt(i);
            effectTimers.RemoveAt(i);
            destroyParticleTimers.RemoveAt(i);
            startPositions.RemoveAt(i);
            endPositions.RemoveAt(i);
        }
    }
}
