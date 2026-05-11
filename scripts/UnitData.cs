using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

// 引用类型，存储角色战斗属性
public partial class UnitData : RefCounted
{
    // 基础配置
    public string Name;
    public float Speed = 100f;       // 速度 = 跑条速度
    public float MaxProgress = 100f; // 行动条终点
    public float MaxHP = 100;
    public float CurrentHP = 100;
    public float ATK = 10;
    public int Team = 0;


    // 跑条状态
    public float CurrentProgress = 0f;
    public bool IsActing = false;
    public bool IsDead = false;

    // 每帧增加跑条进度
    public void AddProgress(float delta)
    {
        if (IsActing || IsDead) return;
        CurrentProgress += Speed * delta;
    }

    // 是否可以行动（到达终点）
    public bool CanAct()
    {
        return CurrentProgress >= MaxProgress;
    }

    // 行动结束 → 保留溢出进度（星穹铁道核心机制）
    public void ResetProgress()
    {
        float overflow = CurrentProgress - MaxProgress;
        CurrentProgress = Mathf.Max(overflow, 0);
        IsActing = false;
    }

    // ======================================
    // 攻击函数：把【全场单位列表】当参数传进来
    // ======================================
    public void Attack(List<UnitData> allUnits)
    {
        // 1. 筛选敌人（Team不同 + 没死）
        var enemies = allUnits
            .Where(u => u != null && !u.IsDead && u.Team != this.Team)
            .ToList();

        if (enemies.Count == 0)
        {
            GD.Print($"❌ {Name} 没有找到目标！");
            return;
        }

        // 2. 随机选一个敌人
        var target = enemies[GD.RandRange(0, enemies.Count - 1)];

        target.CurrentHP = target.CurrentHP - ATK;
        
        // 3. 攻击表现（你以后可以加伤害、动画、效果）
        GD.Print($"⚔️【攻击】{this.Name} 对 {target.Name} 发起攻击！造成伤害：{ATK}！目标生命剩余：{target.CurrentHP}");
    }
}