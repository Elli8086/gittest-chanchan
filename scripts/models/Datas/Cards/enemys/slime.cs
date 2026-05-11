using Godot;
using System.Collections.Generic;
using System.Linq;

// 史莱姆：毒属性 + 分裂 + 循环AI
public partial class Slime : UnitData ,IUnitAI
{
    // AI 循环顺序：0=普攻,1=毒液溅射,2=分裂
    public int AiState = 0;

    public Slime()
    {
        Name = "史莱姆";
        Speed = 80;
        MaxHP = 80;
        CurrentHP = 60;
        ATK = 8;
        Team = 1;
        咒属性抗性 = 0.2f;
    }

    // ============================
    // 普攻：毒属性（咒=7）
    // ============================
    public override void Attack(List<UnitData> allUnits)
    {
        var enemies = allUnits.Where(u => !u.IsDead && u.Team != Team).ToList();
        if (enemies.Count == 0) return;
        var tar = enemies[GD.RandRange(0, enemies.Count - 1)];
        float dmg = CalculateDamage(ATK, 7, tar);
        tar.CurrentHP -= dmg;
        GD.Print($"🟢【史莱姆普攻】对 {tar.Name} 造成毒属性伤害 {dmg}");
    }

    // ============================
    // 技能1：毒液溅射
    // ============================
    public void Skill_VenomSplash(List<UnitData> allUnits)
    {
        var enemies = allUnits.Where(u => !u.IsDead && u.Team != Team).ToList();
        if (enemies.Count == 0) return;
        var tar = enemies[GD.RandRange(0, enemies.Count - 1)];

        // 木属性伤害（6）
        float dmg = CalculateDamage(10, 6, tar);
        tar.CurrentHP -= dmg;

        // 叠加1层毒（无视抗性）
        tar.AddPoisonStack(1);

        GD.Print($"🧪【毒液溅射】对 {tar.Name} 造成木属性伤害 {dmg}，并叠加1层中毒！");
    }

    // ============================
    // 技能2：分裂
    // ============================
    public void Skill_Split(out UnitData newSlime)
    {
        newSlime = null;

        float cost = CurrentHP / 2;
        if (CurrentHP <= 10)
        {
            GD.Print("💨 史莱姆血量过低，无法分裂！");
            return;
        }

        CurrentHP -= cost;
        GD.Print($"💥【分裂】消耗自身 {cost} 血量，当前剩余HP：{CurrentHP}");

        // 生成新史莱姆，血量 = 消耗的血量
        newSlime = new Slime();
        newSlime.CurrentHP = cost;
        newSlime.MaxHP = MaxHP;
        newSlime.Name = "小史莱姆";
        newSlime.Team = Team;

        GD.Print($"✅ 分裂成功！生成新史莱姆，血量：{newSlime.CurrentHP}");
    }

    // ============================
    // AI 循环行动
    // 普攻 → 技能1 → 技能2 → 普攻
    // ============================
     public void AiAct(List<UnitData> allUnits, out UnitData spawnUnit)
    {
        Slime newSlime = null;
        spawnUnit = null;
        GD.Print($"🤖 史莱姆AI行动阶段：{AiState}");

        switch (AiState)
        {
            case 0:
                Attack(allUnits);
                break;
            case 1:
                Skill_VenomSplash(allUnits);
                break;
            case 2:
                Skill_Split(out spawnUnit);
                break;
        }

        // 循环 0→1→2→0→1→2...
        AiState = (AiState + 1) % 3;

        if (newSlime != null)
        {
            spawnUnit = newSlime; // 👈 统一返回 UnitData
        }
    }
}