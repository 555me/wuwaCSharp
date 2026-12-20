using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

public sealed class DartsHoldBreathRuntimeConfig
{
	public required int SkillConfigId { get; init; }

	public required int ProbabilityPercent { get; init; }

	public required float QteSpeedScale { get; init; }

	public IBubbleIndex? Bubble { get; init; }
}
