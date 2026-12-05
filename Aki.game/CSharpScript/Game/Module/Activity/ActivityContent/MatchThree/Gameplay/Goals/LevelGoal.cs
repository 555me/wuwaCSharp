using System;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Goals;

public abstract class LevelGoal : ISolvedSequencesConsumer
{
	public Action<LevelGoal>? Achieved;

	private readonly int[] TargetTiers;

	public bool IsAchieved { get; protected set; }

	public EGoalCondType CondType { get; }

	public int TierIndex { get; private set; }

	public int Current { get; protected set; }

	public int Target
	{
		get
		{
			if (TargetTiers.Length == 0)
			{
				return 0;
			}
			return TargetTiers[TierIndex];
		}
	}

	public bool CanLowerDifficulty => TierIndex + 1 < TargetTiers.Length;

	public abstract void OnSequencesSolved(SolvedData solved);

	protected LevelGoal(EGoalCondType condType, int[] targetTiers)
	{
		CondType = condType;
		TargetTiers = targetTiers;
	}

	public void LowerDifficulty()
	{
		if (CanLowerDifficulty)
		{
			TierIndex++;
		}
	}

	protected void MarkAchieved()
	{
		if (!IsAchieved)
		{
			IsAchieved = true;
			Achieved?.Invoke(this);
		}
	}

	public virtual void Reset()
	{
		IsAchieved = false;
		Current = 0;
	}
}
