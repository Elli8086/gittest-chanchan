using Godot;
using System;
using System.Collections.Generic;
using System.Linq;


public partial class Phainon : UnitData
{
    // 角色专属资源
    public int Energy = 0;        // 能量
    public int FireCore = 0;      // 火种

    public Phainon()
    {

    }

    // ======================
    // 重写攻击！！！
    // ======================
    public override void Attack(List<UnitData> allUnits)
    {
        GD.Print($"🔥【菲尼克斯普攻】");
        
        // 调用父类基础攻击
        base.Attack(allUnits);

        // 角色专属效果：攻击获得 1 火种
        FireCore += 1;
        Energy += 10;

        GD.Print($"✅ 火种 +1 = {FireCore} | 能量 +10 = {Energy}");
    }
}