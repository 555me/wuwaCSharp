using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Ability;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Planning;

public sealed class DartsSkillBubblePlan
{
	public string AbilityId { get; }

	public EDartsAbilityCommandType AbilityType { get; }

	public int Priority { get; }

	public int StableIndex { get; }

	public IBubbleIndex Flow { get; }

	public DartsSkillBubblePlan(string abilityId, EDartsAbilityCommandType abilityType, int priority, int stableIndex, IBubbleIndex flow)
	{
		AbilityId = abilityId;
		AbilityType = abilityType;
		Priority = priority;
		StableIndex = stableIndex;
		Flow = flow;
	}
}
