namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic;

public interface ISkill
{
	int Id { get; }

	int EnergyNode { get; }

	string? Icon { get; }

	string? Name { get; }

	ESkillCastEffect CastEffect { get; }

	void Release(ISkillContext ctx);
}
