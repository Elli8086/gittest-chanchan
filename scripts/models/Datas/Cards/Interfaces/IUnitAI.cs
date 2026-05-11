using System.Collections.Generic;

public interface IUnitAI
{
    // 所有带AI的怪物，必须实现这个方法
    void AiAct(List<UnitData> allUnits, out UnitData spawnUnit);
}