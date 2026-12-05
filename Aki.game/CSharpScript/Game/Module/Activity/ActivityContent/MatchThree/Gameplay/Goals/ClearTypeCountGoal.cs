using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Goals;

public class ClearTypeCountGoal : LevelGoal
{
	public readonly EPieceType TargetType;

	public ClearTypeCountGoal(EGoalCondType condType, EPieceType targetType, int[] targetTiers)
		: base(condType, targetTiers)
	{
		TargetType = targetType;
	}

	public override void OnSequencesSolved(SolvedData solved)
	{
		if (IsAchieved)
		{
			return;
		}
		List<EPieceType> clearedThisSegment = solved.ClearedThisSegment;
		for (int i = 0; i < clearedThisSegment.Count; i++)
		{
			if (clearedThisSegment[i] == TargetType)
			{
				Current++;
			}
		}
		if (Current >= Target)
		{
			Current = Target;
			MarkAchieved();
		}
	}
}
