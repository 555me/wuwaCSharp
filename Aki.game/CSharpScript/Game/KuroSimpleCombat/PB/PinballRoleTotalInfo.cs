namespace CSharpScript.Game.KuroSimpleCombat.PB;

public class PinballRoleTotalInfo : IPinballRoleTotalInfo
{
	public float Damage { get; set; }

	public int SkillTimes { get; set; }

	public float DropCostHp { get; set; }

	public float HitCostHp { get; set; }

	public int DieTimes { get; set; }

	public int ReviveTimes { get; set; }
}
