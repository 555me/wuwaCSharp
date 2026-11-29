using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic.Skills;

public sealed class AllureBigSkill(MatchThreeSkill cfg) : ISkill
{
	private readonly int[] SourceRanks = cfg.GetParamsArray();

	private readonly int TargetRank = ((cfg.ExtraParamsLength > 0) ? cfg.ExtraParams(0) : 0);

	public int Id { get; } = cfg.Id;

	public int EnergyNode { get; } = cfg.Energy;

	public string? Icon { get; } = cfg.Icon;

	public string? Name { get; } = cfg.Name;

	public ESkillCastEffect CastEffect => ESkillCastEffect.Allure;

	public void Release(ISkillContext ctx)
	{
		ctx.ApplyAllureUltimateRecolor(Id, SourceRanks, TargetRank);
	}
}
