using Godot;
using System.Collections.Generic;

/// <summary>
/// 角色基础数据（星穹铁道回合制标准属性）
/// </summary>
public class CharacterData
{
    // 身份
    public string CharacterId;
    public string CharacterName;
    public bool IsEnemy;

    // ==========================================
    // 跑条核心
    // ==========================================
    public float BaseSpeed = 100;       // 基础速度
    public float MaxActionValue = 10000; // 行动条满值（星铁固定10000）

    // ==========================================
    // 基础战斗属性
    // ==========================================
    public int MaxHP = 1000;
    public int BaseATK = 200;
    public int BaseDEF = 100;


    public float CritRate = 0.05f;    // 暴击率 0~1
    public float CritDmg = 1.5f;      // 暴击伤害
    public float EffectHit = 0f;      // 效果命中
    public float EffectRes = 0f;      // 效果抵抗
    public float BreakEffect = 1f;    // 击破效率

    // ==========================================
    // 韧性/击破（星铁特色）
    // ==========================================
    public int MaxToughness = 500;
    public List<ElementalType> WeaknessTypes = new(); // 弱点属性

    // ==========================================
    // 能量 / 大招
    // ==========================================
    public int MaxEnergy = 120;

    // ==========================================
    // 技能 / 卡牌
    // ==========================================
    public List<SkillData> Skills = new();

}

// 元素类型
public enum ElementalType
{
    Physical, Fire, Ice, Lightning, Wind, Quantum, Imaginary
}

// 技能数据（你可以自己扩展）
public class SkillData
{
    public string SkillId;
    public string SkillName;
    public int SkillCost;
}

