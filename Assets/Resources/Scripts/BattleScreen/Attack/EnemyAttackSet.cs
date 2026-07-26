using System.Collections.Generic;

public class EnemyAttackSet
{
    public bool isInputAttack;
    public int attackCountMax;
    public bool isSimultaneousAttack;
    public string locationPatternName;
    public List<EnemyAttackShape> attackShapeList;

    public EnemyAttackSet(int attackCountMax)
    {
        isInputAttack = false;
        this.attackCountMax = attackCountMax;
        isSimultaneousAttack = false;
        locationPatternName = "";
        attackShapeList = null;
    }

    public EnemyAttackSet(int attackCountMax, bool isSimultaneousAttack, string locationPatternName, List<EnemyAttackShape> attackShapeList)
    {
        isInputAttack = true;
        this.attackCountMax = attackCountMax;
        this.isSimultaneousAttack = isSimultaneousAttack;
        this.locationPatternName = locationPatternName;
        this.attackShapeList = attackShapeList;
    }
}
