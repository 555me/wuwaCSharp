namespace CSharpScript.Game.KuroSimpleCombat.PB;

public interface IPinballRoleTotalInfo
{
	float Damage { get; set; }

	int SkillTimes { get; set; }

	float DropCostHp { get; set; }

	float HitCostHp { get; set; }

	int DieTimes { get; set; }

	int ReviveTimes { get; set; }
}
