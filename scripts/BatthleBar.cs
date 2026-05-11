using Godot;
using System;

public partial class BattleBar : CanvasLayer
{
    [Export] public TextureRect BarFill;
    [Export] public HBoxContainer UnitsContainer;

    public override void _Process(double delta)
    {
        if (BattleManager.Instance.AllUnits.Count == 0)
            return;

        UpdateMainBar();
        UpdateUnitIcons();
    }

    // 更新主进度条（显示当前最前面的单位）
    private void UpdateMainBar()
    {
        float maxProgress = 0;
        foreach (var unit in BattleManager.Instance.AllUnits)
        {
            maxProgress = Mathf.Max(maxProgress, unit.CurrentProgress);
        }

        // 进度映射 0~1
        BarFill.Scale = new Vector2(
            Mathf.Clamp(maxProgress / 100f, 0, 1),
            1
        );
    }

    // 更新所有单位头像在条上的位置
    private void UpdateUnitIcons()
    {
        // 清空旧头像
        foreach (var child in UnitsContainer.GetChildren())
        {
            child.QueueFree();
        }

        // 创建新头像
        foreach (var unit in BattleManager.Instance.AllUnits)
        {
            TextureRect icon = new TextureRect();
            // 替换成你的头像
            icon.Texture = GD.Load<Texture2D>("res://icon.png");
            icon.CustomMinimumSize = new Vector2(30, 30);

            // 根据进度定位（800=行动条长度）
            float posX = (unit.CurrentProgress / 100f) * 800f;
            icon.Position = new Vector2(posX, 0);

            UnitsContainer.AddChild(icon);
        }
    }
}