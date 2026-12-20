using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Ability;

public readonly struct DartsEffectCommand(string abilityId, EDartsPlanningAbilityTrigger trigger, EDartsAbilityCommandType type, EDartsAbilityConflictGroup conflictGroup, int priority, int stableIndex, int probabilityPercent, int count, DartsTargetZone? target, in DartsAbilityConditionGroup conditions, DartsTargetZone[]? targetCandidates, IBubbleIndex? bubble = null)
{
	public string AbilityId { get; } = abilityId;

	public EDartsPlanningAbilityTrigger Trigger { get; } = trigger;

	public EDartsAbilityCommandType Type { get; } = type;

	public EDartsAbilityConflictGroup ConflictGroup { get; } = conflictGroup;

	public int Priority { get; } = priority;

	public int StableIndex { get; } = stableIndex;

	public int ProbabilityPercent { get; } = probabilityPercent;

	public int Count { get; } = count;

	public DartsTargetZone? Target { get; } = target;

	public DartsTargetZone[]? TargetCandidates { get; } = targetCandidates;

	public DartsAbilityConditionGroup Conditions { get; } = conditions;

	public IBubbleIndex? Bubble { get; } = bubble;
}
