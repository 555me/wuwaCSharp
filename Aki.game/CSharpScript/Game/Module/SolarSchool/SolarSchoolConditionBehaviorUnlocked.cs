using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConditionBehaviorUnlocked : ActivityConditionProgressBase
{
	private int[] BehaviorIds = Array.Empty<int>();

	private int TargetCount;

	protected override bool CanListenInternal => true;

	protected override bool OnInitialize(ConditionParams p)
	{
		BehaviorIds = p.GetIntList("BehaviorId").ToArray();
		TargetCount = p.GetInt("Count", BehaviorIds.Length);
		return true;
	}

	public override int GetCurrent()
	{
		int num = 0;
		int[] behaviorIds = BehaviorIds;
		foreach (int behaviorId in behaviorIds)
		{
			if (SolarSchoolGamePlayModel.Instance.IsBehaviorUnlocked(behaviorId))
			{
				num++;
			}
		}
		return num;
	}

	public override int GetTarget()
	{
		return TargetCount;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolBehaviorUnlocked, OnBehaviorUnlocked);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolBehaviorUnlocked, OnBehaviorUnlocked);
	}

	protected override void OnClear()
	{
		BehaviorIds = Array.Empty<int>();
		TargetCount = 0;
	}

	private void OnBehaviorUnlocked(int behaviorId)
	{
		if (Array.IndexOf(BehaviorIds, behaviorId) >= 0)
		{
			FinishExecute();
		}
	}
}
