using Godot;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

/// <summary>
/// 战场角色实体（星穹铁道回合制 + 跑条机制）
/// </summary>
public partial class Character : Node2D
{
	public CharacterData Data;

    // ==========================================
    // 运行时实时属性
    // ==========================================
    public float CurrentSpeed { get; set; }
    public float CurrentActionValue { get; set; }
    public int CurrentHP { get; set; }
    public int CurrentDEF { get; set; }
    public int CurrentToughness { get; set; }
    public int CurrentEnergy { get; set; }

    // ==========================================
    // 状态标记
    // ==========================================
    public bool IsActing { get; set; }        // 正在行动
    public bool IsStunned { get; set; }       // 眩晕
    public bool IsWeak { get; set; }          // 击破虚弱
    public bool IsDead => CurrentHP <= 0;


    // ==========================================
    // Buff / Debuff 列表
    // ==========================================
    public List<StatusEffect> StatusEffects = new();

    // ==========================================
    // 初始化
    // ==========================================
    public override void _Ready()
    {
        base._Ready();
        InitCharacter();
    }

    void InitCharacter()
    {
        CurrentSpeed = Data.BaseSpeed;
        CurrentActionValue = 0;
        CurrentHP = Data.MaxHP;
        CurrentToughness = Data.MaxToughness;
        CurrentEnergy = 0;
        CurrentDEF = Data.BaseDEF;
    }

    // ==========================================
    // 【核心】行动条跑条更新
    // ==========================================
    public void UpdateActionBar(float delta)
    {
        // 死亡/行动中/被控 → 不跑条
        if (IsDead || IsActing || IsStunned) return;

        // 虚弱减速
        float speedMult = IsWeak ? 0.5f : 1f;

        // 跑条公式（星铁同款）
        float add = CurrentSpeed * speedMult * delta;
        CurrentActionValue = Mathf.Min(CurrentActionValue + add, Data.MaxActionValue);
    }

    // ==========================================
    // 行动完成 → 清空行动条
    // ==========================================
    public void OnActionEnd()
    {
        IsActing = false;
        CurrentActionValue = 0;
        TickStatusEffects(); // 回合结束触发Buff结算
    }

    // ==========================================
    // 受伤
    // ==========================================
    public void TakeDamage(int damage)
    {
        damage = Mathf.Max(damage, 1);
        CurrentHP = Mathf.Max(CurrentHP - damage, 0);
        GD.Print($"{Data.CharacterName} 受到伤害：{damage}，剩余HP：{CurrentHP}");
    }

    // ==========================================
    // 治疗
    // ==========================================
    public void Heal(int value)
    {
        CurrentHP = Mathf.Min(CurrentHP + value, Data.MaxHP);
        GD.Print($"{Data.CharacterName} 治疗：{value}，当前HP：{CurrentHP}");
    }

    // ==========================================
    // 回能
    // ==========================================
    public void AddEnergy(int value)
    {
        CurrentEnergy = Mathf.Min(CurrentEnergy + value, Data.MaxEnergy);
    }

    // ==========================================
    // 韧性击破
    // ==========================================
    public void BreakToughness()
    {
        IsWeak = true;
        CurrentToughness = 0;
        GD.Print($"{Data.CharacterName} 被击破！进入虚弱");
    }

    // ==========================================
    // Buff / Debuff 回合结算
    // ==========================================
    void TickStatusEffects()
    {
        for (int i = StatusEffects.Count - 1; i >= 0; i--)
        {
            var eff = StatusEffects[i];
            eff.Duration--;

            if (eff.Duration <= 0)
                StatusEffects.RemoveAt(i);
        }
    }
}

/// <summary>
/// 状态效果（Buff/Debuff/控制）
/// </summary>
public class StatusEffect
{
    public string Id;
    public StatusType Type;
    public int Duration;
    public float Value;
}

public enum StatusType
{
    Buff, Debuff, Control
}