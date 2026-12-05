using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Goals;

public class ReachScoreGoal : LevelGoal
{
	public ReachScoreGoal(int[] targetTiers)
		: base(EGoalCondType.Score, targetTiers)
	{
	}

	public override void OnSequencesSolved(SolvedData solved)
	{
		if (!IsAchieved)
		{
			Current += solved.SegmentScore;
			if (Current >= Target)
			{
				Current = Target;
				MarkAchieved();
			}
		}
	}
}
