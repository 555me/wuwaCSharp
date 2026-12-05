using System;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolBehaviorData
{
	public int BehaviorId { get; }

	public int CompletedCount { get; private set; }

	public int SuccessCount { get; private set; }

	public ESolarSchoolSpecialState SpecialState { get; private set; }

	public bool SpecialTalkViewed { get; private set; }

	public SolarSchoolBehaviorData(int behaviorId)
	{
		BehaviorId = behaviorId;
	}

	public void MarkSpecialTalkViewed()
	{
		SpecialTalkViewed = true;
	}

	public void OnExecuted(bool success)
	{
		CompletedCount++;
		if (success)
		{
			SuccessCount++;
		}
	}

	public void AddCount(int delta)
	{
		CompletedCount = Math.Max(CompletedCount + delta, 0);
		SuccessCount = Math.Max(SuccessCount + delta, 0);
	}

	public bool SetSpecialState(ESolarSchoolSpecialState state)
	{
		if (SpecialState == state)
		{
			return false;
		}
		SpecialState = state;
		return true;
	}

	public void RestoreFromSave(int completedCount, int successCount, ESolarSchoolSpecialState specialState)
	{
		CompletedCount = completedCount;
		SuccessCount = successCount;
		SpecialState = specialState;
		SpecialTalkViewed = specialState >= ESolarSchoolSpecialState.Accepted;
	}
}
