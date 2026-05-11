using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

// 战斗单位基类
public partial class UnitData : RefCounted
{
    // 基础属性
    public string Name;
    public float Speed = 100f;
    public float MaxProgress = 100f;
    public float MaxHP = 100;
    public float CurrentHP = 100;
    public float ATK = 10;
    public int Team = 0;

    // 新增高级属性
    public float Defense = 5;               // 防御
    public float ResistPercent = 0f;      // 百分比抗性（0%）
    public float 火属性抗性 = 0f;           // 火属性抗性
    public float 冰属性抗性 = 0f;            // 冰属性抗性
    public float 雷属性抗性 = 0f;
    public float 风属性抗性 = 0f;
    public float 岩属性抗性 = 0f;
    public float 木属性抗性 = 0f;
    public float 咒属性抗性 = 0f;
    public float 魂属性抗性 = 0f;

    public float DamageBoost = 0f;          // 增伤（+20% = 0.2）
    public float Vulnerable = 0f;           // 易伤（+30% = 0.3）
    public float CritRate = 0.05f;          // 暴击率 5%
    public float CritDamage = 0.5f;         // 暴击效果 50%

    // 跑条状态
    public float CurrentProgress = 0f;
    public bool IsActing = false;
    public bool IsDead = false;

    public List<Buff> Buffs = new List<Buff>();  //状态栏

    // ======================
    // 跑条
    // ======================
    public void AddProgress(float delta)
    {
        if (IsActing || IsDead) return;
        CurrentProgress += Speed * delta;
    }

    public bool CanAct() => CurrentProgress >= MaxProgress;

    public void ResetProgress()
    {
        float overflow = CurrentProgress - MaxProgress;
        CurrentProgress = Mathf.Max(overflow, 0);
        IsActing = false;
    }

    // ======================
    // 基础攻击（可被重写）
    // ======================
    public virtual void Attack(List<UnitData> allUnits)
    {
        var enemies = allUnits
            .Where(u => u != null && !u.IsDead && u.Team != Team)
            .ToList();

        if (enemies.Count == 0) return;

        var target = enemies[GD.RandRange(0, enemies.Count - 1)];

        // 基础伤害传入 ATK
        // 伤害类型：0=真实伤害，1=火，2=冰 ... 8=魂
        float damage = CalculateDamage(ATK, 0, target);

        target.CurrentHP -= damage;

        GD.Print($"⚔️ {Name} 攻击 {target.Name}，造成 {damage} 点伤害！剩余HP：{target.CurrentHP}");
    }


    // 伤害计算公式
    // baseDamage：基础伤害（外部传入）
    // damageType：伤害类型 0~8
    public virtual float CalculateDamage(float baseDamage, int damageType, UnitData target)
    {
        float damage = baseDamage;

        // === 1. 攻击者增伤 ===
        damage *= (1 + DamageBoost);

        // === 2. 目标易伤（受到伤害提升）===
        damage *= (1 + target.Vulnerable);

        // === 3. 目标总体抗性减伤 ===
        damage *= (1 - target.ResistPercent);
        damage = Mathf.Max(damage, 0f); // 防止负数

        // -------------------------------------------------------------------------
        // 【伤害类型 0~8 → 对应元素抗性】
        // 0 = 真实伤害（不吃任何元素抗性）
        // -------------------------------------------------------------------------
        if (damageType > 0 && damageType <= 8)
        {
            float resist = damageType switch
            {
                1 => target.火属性抗性,
                2 => target.冰属性抗性,
                3 => target.雷属性抗性,
                4 => target.风属性抗性,
                5 => target.岩属性抗性,
                6 => target.木属性抗性,
                7 => target.咒属性抗性,
                8 => target.魂属性抗性,
                _ => 0f
            };

            // 元素抗性减伤
            float resistMulti = 1 - resist;
            resistMulti = Mathf.Max(resistMulti, 0.1f); // 最低 10% 伤害
            damage *= resistMulti;
        }

        // === 防御减伤 ===
        damage = Mathf.Max(damage - target.Defense, 1f);

        // === 暴击 ===
        bool isCrit = GD.Randf() < CritRate;
        if (isCrit)
        {
            damage *= (1 + CritDamage);
            GD.Print("💥 暴击！");
        }

        return Mathf.Round(damage);
    }

    // 给单位挂虚弱：2回合，易伤 +30%
    public void AddWeakDebuff()
    {
        Buffs.Add(new Buff
        {
            Type = BuffType.Weak,
            Duration = 2,
            Value = 0.3f
        });
        GD.Print($"💀 {Name} 被施加了【虚弱】2回合！受到伤害增加30%");
    }

    // ============================
    // 中毒：每回合掉血
    // ============================
    public void OnTurnStart_PoisonTick()
    {
        var poisons = Buffs.Where(b => b.Type == BuffType.Poison).ToList();
        foreach (var p in poisons)
        {
            float dmg = p.Stack * 10;
            CurrentHP -= dmg;
            GD.Print($"☠️ {Name} 中毒发作！每层10点，共受到{dmg}点伤害！剩余HP：{CurrentHP}");
        }
    }

        // ============================
    // 叠加中毒
    // ============================
    public void AddPoisonStack(int count = 1)
    {
        var exist = Buffs.FirstOrDefault(b => b.Type == BuffType.Poison);
        if (exist != null)
        {
            exist.Stack += count;
            GD.Print($"⚠️ {Name} 中毒层数叠加 → {exist.Stack} 层！");
        }
        else
        {
            Buffs.Add(new Buff { Type = BuffType.Poison, Stack = count, Value = 10 });
            GD.Print($"⚠️ {Name} 中毒了！1层");
        }
    }

    // 回合结束时调用
    public void OnTurnEnd()
    {
        for (int i = Buffs.Count - 1; i >= 0; i--)
        {
            Buffs[i].Duration--;
            if (Buffs[i].Duration <= 0)
            {
                GD.Print($"✅ {Name} 的【虚弱】消失了");
                Buffs.RemoveAt(i);
            }
        }
    }


}

public enum BuffType
{
    Poison,  // 毒（持续掉血，可叠加）
    Weak,       // 虚弱（伤害减少）
    Burn,       // 燃烧
    Shield,     // 护盾
    SpeedUp     // 加速
}

// Buff 实例
public partial class Buff : RefCounted
{
    public BuffType Type;
    public int Stack;     // 毒层数（可叠加）
    public int Duration; // 持续几回合
    public float Value;  // 效果数值
}