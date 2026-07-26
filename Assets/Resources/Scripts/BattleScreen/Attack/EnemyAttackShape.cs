using System.Collections.Generic;
using UnityEngine;

public class EnemyAttackShape
{
    public string shapeName;
    public List<Vector2> shapeCoordinates;
    public float shapeScale = 200.0f;

    public int attackGeneratedCount;
    public int attackCountMax;
    public List<int> enemyShapeAttackPositionIndexList = null;
    public int rotateDirection = 0;
    public float rotateSpeed = 0.025f;
    public bool startedPopulating = false;

    public EnemyAttackShape(string shapeName, int attackCountMax, int rotateDirection)
    {
        this.shapeName = shapeName;
        shapeCoordinates = CreateShape(shapeName);

        attackGeneratedCount = 0;
        this.attackCountMax = attackCountMax;
        
        this.rotateDirection = rotateDirection;

        enemyShapeAttackPositionIndexList = new List<int>();
        for(int i = 0; i < shapeCoordinates.Count; i++)
            enemyShapeAttackPositionIndexList.Add(i);
    }

    public static List<Vector2> CreateShape(string targetShape)
    {
        List<Vector2> coordinateList = new List<Vector2>();

        if(targetShape.Equals("Triangle-3")) {
            coordinateList.Add(new Vector2(0.0f, 1.0f));
            coordinateList.Add(new Vector2(-0.866f, -0.5f));
            coordinateList.Add(new Vector2(0.866f, -0.5f));
        }

        else if(targetShape.Equals("Square-4")) {
            coordinateList.Add(new Vector2(-1.0f, 1.0f));
            coordinateList.Add(new Vector2(1.0f, -1.0f));
            coordinateList.Add(new Vector2(1.0f, 1.0f));
            coordinateList.Add(new Vector2(-1.0f, -1.0f));
        }

        else if (targetShape.Equals("Circle-6")) {
            int segments = 6;

            float angleStep = Mathf.PI * 2.0f / segments;
            float radius = 1.0f;

            for(int i = 0; i < segments; i++) {
                float angle = i * angleStep;
                coordinateList.Add(new Vector2(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius));
            }
        }

        return coordinateList;
    }
}
