using Godot;
using System.Collections.Generic;
using System.Linq;

public partial class BattleManager : Node
{
    public static BattleManager Instance { get; private set; }
    public List<UnitData> AllUnits = new List<UnitData>();
    public UnitData CurrentActor;
    public bool BarPaused = false;
    public bool BattleOver = false;

    public override void _EnterTree()
    {
        base._EnterTree();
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
        // 战斗已结束 直接卡死所有逻辑
        if (BattleOver) return;

        // 有人行动中 不跑条
        if (BarPaused || CurrentActor != null)
            return;

        // 先检测是否有一方全灭
        CheckTeamAllDead();

        // 正常跑条
        foreach (var unit in AllUnits)
        {
            if (unit == null || unit.IsDead) continue;
            unit.AddProgress((float)delta);
        }

        CheckTurnOrder();
    }

    // 核心：检测任意队伍全员阵亡
    private void CheckTeamAllDead()
    {
        // 队伍0 是否全部死亡
        bool team0AllDead = AllUnits
            .Where(u => u != null && u.Team == 0)
            .All(u => u.IsDead);

        // 队伍1 是否全部死亡
        bool team1AllDead = AllUnits
            .Where(u => u != null && u.Team == 1)
            .All(u => u.IsDead);

        // 任意一队全灭 → 战斗结束
        if (team0AllDead || team1AllDead)
        {
            BattleOver = true;
            BarPaused = true;

            if (team0AllDead)
                GD.Print("💀 队伍0 全员阵亡，战斗结束！");
            if (team1AllDead)
                GD.Print("💀 队伍1 全员阵亡，战斗结束！");
        }
    }

    private void CheckTurnOrder()
    {
        foreach (var unit in AllUnits)
        {
            if (unit == null) continue;
            if (unit.CanAct() && !unit.IsActing)
            {
                GD.Print($"🔍 当前列表数量：{AllUnits.Count}");
                StartAction(unit);
                return;
            }
        }
    }

    public void StartAction(UnitData unit)
    {
        if (BattleOver) return;

        BarPaused = true;
        CurrentActor = unit;
        unit.IsActing = true;

        GD.Print($"✅ {unit.Name} 获得回合！列表数量：{AllUnits.Count}");

        
        if (unit is IUnitAI aiUnit)
        {
            aiUnit.AiAct(AllUnits, out UnitData newUnit);
            if (newUnit != null)
            {
                AddUnit(newUnit);
            }
        }
        else
        {
            unit.Attack(AllUnits);
        }

        unit.IsDead = unit.CurrentHP <= 0;
        AutoFinishAction();
    }

    private async void AutoFinishAction()
    {
        await ToSignal(GetTree().CreateTimer(1.0f), "timeout");
        if (CurrentActor == null) return;

        GD.Print($"✅ {CurrentActor.Name} 行动完成");
        CurrentActor.OnTurnEnd();
        EndAction();
    }

    public void EndAction()
    {
        if (CurrentActor == null) return;

        CurrentActor.ResetProgress();
        CurrentActor.IsActing = false;
        CurrentActor = null;
        BarPaused = false;
    }
}