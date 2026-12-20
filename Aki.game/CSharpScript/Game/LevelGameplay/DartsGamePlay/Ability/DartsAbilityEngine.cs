using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Planning;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Ability;

public sealed class DartsAbilityEngine
{
	private const int ProbabilityMaximum = 100;

	public void CollectTriggeredCommands(EDartsPlanningAbilityTrigger trigger, in DartsAbilityEvaluationContext context, DartsCompiledAbilitySet abilities, IDartsRandomSource random, List<DartsEffectCommand> result, List<DartsAbilityTraceEntry>? debugTrace = null)
	{
		result.Clear();
		IReadOnlyList<DartsEffectCommand> commands = abilities.GetCommands(trigger);
		if (commands.Count == 0)
		{
			return;
		}
		if (result.Capacity < commands.Count)
		{
			result.Capacity = commands.Count;
		}
		foreach (DartsEffectCommand item in commands)
		{
			DartsEffectCommand command = item;
			if (!EvaluateConditions(command.Conditions, in context, out var matchedConditionCount, out var requiredConditionCount))
			{
				debugTrace?.Add(new DartsAbilityTraceEntry(in command, in context, matchedConditionCount, requiredConditionCount, float.NaN, EDartsAbilityTraceResult.ConditionFailed));
				continue;
			}
			if (!CanApplyCommand(in command, in context))
			{
				debugTrace?.Add(new DartsAbilityTraceEntry(in command, in context, matchedConditionCount, requiredConditionCount, float.NaN, EDartsAbilityTraceResult.EffectUnavailable));
				continue;
			}
			if (!PassProbability(command.ProbabilityPercent, random, out var probabilityRollPercent))
			{
				debugTrace?.Add(new DartsAbilityTraceEntry(in command, in context, matchedConditionCount, requiredConditionCount, probabilityRollPercent, EDartsAbilityTraceResult.ProbabilityFailed));
				continue;
			}
			result.Add(command);
			debugTrace?.Add(new DartsAbilityTraceEntry(in command, in context, matchedConditionCount, requiredConditionCount, probabilityRollPercent, EDartsAbilityTraceResult.Triggered));
		}
	}

	public DartsAbilityDecision ResolveSelectedCommand(in DartsEffectCommand command, in DartsAbilityEvaluationContext context)
	{
		DartsAbilityDecision dartsAbilityDecision = new DartsAbilityDecision();
		ApplyCommand(in command, in context, dartsAbilityDecision);
		dartsAbilityDecision.TriggeredAbilityIds = new _003C_003Ez__ReadOnlySingleElementList<string>(command.AbilityId);
		return dartsAbilityDecision;
	}

	private static bool EvaluateConditions(in DartsAbilityConditionGroup group, in DartsAbilityEvaluationContext context, out int matchedConditionCount, out int requiredConditionCount)
	{
		if (group.Conditions == null || group.Conditions.Length == 0)
		{
			matchedConditionCount = 0;
			requiredConditionCount = 0;
			return true;
		}
		int num = 0;
		DartsAbilityCondition[] conditions = group.Conditions;
		for (int i = 0; i < conditions.Length; i++)
		{
			DartsAbilityCondition condition = conditions[i];
			if (EvaluateCondition(in condition, in context))
			{
				num++;
			}
		}
		matchedConditionCount = num;
		requiredConditionCount = group.Mode switch
		{
			EDartsConditionGroupMode.All => group.Conditions.Length, 
			EDartsConditionGroupMode.Any => 1, 
			EDartsConditionGroupMode.AtLeast => group.RequiredCount, 
			_ => int.MaxValue, 
		};
		return num >= requiredConditionCount;
	}

	private static bool EvaluateCondition(in DartsAbilityCondition condition, in DartsAbilityEvaluationContext context)
	{
		int num = context.Remain - context.OpponentRemain;
		return condition.Type switch
		{
			EDartsAbilityConditionType.RemainScoreGreaterOrEqual => context.Remain >= condition.Value, 
			EDartsAbilityConditionType.RemainScoreLessOrEqual => context.Remain <= condition.Value, 
			EDartsAbilityConditionType.BehindScoreGreaterOrEqual => num >= condition.Value, 
			EDartsAbilityConditionType.BehindScoreLessOrEqual => num <= condition.Value, 
			EDartsAbilityConditionType.PlayerRemainScoreGreaterOrEqual => context.PlayerRemain >= condition.Value, 
			EDartsAbilityConditionType.PlayerRemainScoreLessOrEqual => context.PlayerRemain <= condition.Value, 
			EDartsAbilityConditionType.PlayerLastRoundScoreGreaterOrEqual => context.PlayerLastRoundScore >= condition.Value, 
			EDartsAbilityConditionType.PlayerLastRoundScoreLessOrEqual => context.PlayerLastRoundScore <= condition.Value, 
			EDartsAbilityConditionType.RemainScoreCanCheckout => context.HasCheckoutRoute, 
			EDartsAbilityConditionType.RoundEquals => context.Round == condition.Value, 
			EDartsAbilityConditionType.FirstRounds => context.Round <= condition.Value, 
			_ => false, 
		};
	}

	private static bool CanApplyCommand(in DartsEffectCommand command, in DartsAbilityEvaluationContext context)
	{
		if (command.Type == EDartsAbilityCommandType.ForceRemainScore)
		{
			return context.CanHitRemainScore;
		}
		return true;
	}

	private static bool PassProbability(int probabilityPercent, IDartsRandomSource random, out float probabilityRollPercent)
	{
		probabilityRollPercent = float.NaN;
		if (probabilityPercent <= 0)
		{
			return false;
		}
		if (probabilityPercent >= 100)
		{
			return true;
		}
		probabilityRollPercent = random.NextUnitFloat() * 100f;
		return probabilityRollPercent < (float)probabilityPercent;
	}

	private static void ApplyCommand(in DartsEffectCommand command, in DartsAbilityEvaluationContext context, DartsAbilityDecision result)
	{
		switch (command.Type)
		{
		case EDartsAbilityCommandType.ForceTarget:
			if (context.ProjectileIndex < command.Count)
			{
				result.ForcedTarget = command.Target;
			}
			break;
		case EDartsAbilityCommandType.ForceRemainScore:
			result.ForcedRawScore = context.Remain;
			break;
		case EDartsAbilityCommandType.TripleThrowAction:
			result.ActionKind = EDartsActionKind.TripleThrow;
			result.ProjectileCount = command.Count;
			result.ForcedTarget = command.Target;
			break;
		case EDartsAbilityCommandType.MirrorPlayerLastTarget:
			result.MirrorPlayerLastTargetCount = command.Count;
			result.MirrorPlayerLastTargetAbilityId = command.AbilityId;
			break;
		case EDartsAbilityCommandType.PreventBust:
		case EDartsAbilityCommandType.LockHitRegionNextPlayerTurn:
		case EDartsAbilityCommandType.BlockFinishRoute:
			break;
		}
	}
}
