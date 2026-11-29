using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic.Skills;

public sealed class AllureSmallSkill(MatchThreeSkill cfg) : ISkill
{
	public int Id { get; } = cfg.Id;

	public int EnergyNode { get; } = cfg.Energy;

	public string? Icon { get; } = cfg.Icon;

	public string? Name { get; } = cfg.Name;

	public ESkillCastEffect CastEffect => ESkillCastEffect.Allure;

	public void Release(ISkillContext ctx)
	{
		ctx.ApplyAllureSmallRecolor(Id);
	}
}
