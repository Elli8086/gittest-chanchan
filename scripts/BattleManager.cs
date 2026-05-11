using Godot;
using System.Collections.Generic;

public partial class BattleManager : Node
{
    public static BattleManager Instance { get; private set; }
    public List<UnitData> AllUnits = new List<UnitData>();
    public UnitData CurrentActor;
    public bool BarPaused = false;

    public override void _Ready()
    {
        // 防止重复实例
        if (Instance != null)
        {
            GD.Print("❌ 多余的 BattleManager 已自动销毁！");
            QueueFree();
            return;
        }

        Instance = this;
        GD.Print("✅ 唯一 BattleManager 已启动");
    }

    public void AddUnit(UnitData unit)
    {
        AllUnits.Add(unit);
        GD.Print($"➕ 添加单位：{unit.Name}，当前列表数量：{AllUnits.Count}");
    }

    public override void _Process(double delta)
    {
        // 有人正在行动 → 不跑条
        if (BarPaused || CurrentActor != null)
            return;

        // 所有人一起跑条（速度不同自然会分出先后）
        foreach (var unit in AllUnits)
        {
            if (unit == null || unit.IsDead) continue;
            unit.AddProgress((float)delta);
        }

        // 检查谁先到100
        CheckTurnOrder();
    }

    private void CheckTurnOrder()
    {
        foreach (var unit in AllUnits)
        {
            if (unit == null) continue;

            // 谁先满 → 谁行动
            if (unit.CanAct() && !unit.IsActing)
            {
                GD.Print($"🔍 当前列表数量：{AllUnits.Count}");
                StartAction(unit);
                return;
            }
        }
    }

    // 开始行动
    public void StartAction(UnitData unit)
    {
        BarPaused = true;       // 暂停跑条
        CurrentActor = unit;    // 当前行动者
        unit.IsActing = true;   // 标记行动中

        GD.Print($"✅ {unit.Name} 获得回合！列表数量：{AllUnits.Count}");
        unit.Attack(AllUnits);

        unit.IsDead = unit.CurrentHP<=0;

        // ======================
        // 自动立即完成行动（不需要按键）
        // ======================
        AutoFinishAction();
    }

    // 【全自动核心】自动完成行动
    private async void AutoFinishAction()
    {
        // 等待 1 秒，让你看清楚是谁在行动（可删）
        await ToSignal(GetTree().CreateTimer(1.0f), "timeout");

        // 输出行动完成
        GD.Print($"TODO，{CurrentActor.Name} 行动完成");

        // 结束行动 → 继续跑条
        EndAction();
    }

    // 结束行动，恢复跑条
    public void EndAction()
    {
        if (CurrentActor == null) return;

        CurrentActor.ResetProgress();  // 重置行动条
        CurrentActor.IsActing = false; // 结束行动状态
        CurrentActor = null;           // 清空当前行动者
        BarPaused = false;             // 继续跑条
    }
}