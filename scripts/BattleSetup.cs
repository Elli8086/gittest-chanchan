using Godot;

public partial class BattleSetup : Node2D
{
    public override void _Ready()
    {
        // 创建玩家
        UnitData player1 = new UnitData();
        player1.Name = "主角";
        player1.Speed = 150f;
        player1.MaxHP = 200;
        player1.CurrentHP = 200;
        player1.ATK = 25;
        player1.Team = 0;

        UnitData player2 = new UnitData();
        player2.Name = "辅助";
        player2.Speed = 90f;
        player2.MaxHP = 150;
        player2.CurrentHP = 150;
        player2.ATK = 5;

        // 创建敌人
        UnitData enemy1 = new UnitData();
        enemy1.Name = "怪物";
        enemy1.Speed = 100f;
        enemy1.MaxHP = 150;
        enemy1.CurrentHP = 150;
        enemy1.ATK = 20;
        enemy1.Team = 1;

        // 加入行动条
        BattleManager.Instance.AddUnit(player1);
        BattleManager.Instance.AddUnit(player2);
        BattleManager.Instance.AddUnit(enemy1);
    }
}