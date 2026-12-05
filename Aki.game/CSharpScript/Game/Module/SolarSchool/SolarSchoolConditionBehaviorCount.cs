using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConditionBehaviorCount : ActivityConditionProgressBase, ISolarSchoolProgressCondition
{
	private int[] BehaviorIds = Array.Empty<int>();

	private bool OnlySuccess;

	private int TargetCount;

	private bool UseLocalProgress;

	private int ProgressBaseline;

	protected override bool CanListenInternal => true;

	protected override bool OnInitialize(ConditionParams p)
	{
		BehaviorIds = p.GetIntList("BehaviorId").ToArray();
		OnlySuccess = p.GetBool("OnlySuccess");
		TargetCount = p.GetInt("Count");
		return true;
	}

	public override int GetCurrent()
	{
		int rawCurrent = GetRawCurrent();
		if (!UseLocalProgress)
		{
			return rawCurrent;
		}
		return Math.Max(rawCurrent - ProgressBaseline, 0);
	}

	public override int GetTarget()
	{
		return TargetCount;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int, bool>(EEventName.SolarSchoolBehaviorSettled, OnBehaviorSettled);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int, bool>(EEventName.SolarSchoolBehaviorSettled, OnBehaviorSettled);
	}

	protected override void OnClear()
	{
		BehaviorIds = Array.Empty<int>();
		OnlySuccess = false;
		TargetCount = 0;
		UseLocalProgress = false;
		ProgressBaseline = 0;
	}

	public void RestoreProgress(int progress)
	{
		UseLocalProgress = true;
		int rawCurrent = GetRawCurrent();
		ProgressBaseline = Math.Max(rawCurrent - progress, 0);
	}

	public int GetSaveProgress()
	{
		return Math.Clamp(GetCurrent(), 0, GetTarget());
	}

	private int GetRawCurrent()
	{
		long num = 0L;
		SolarSchoolPlayerData playerData = SolarSchoolGamePlayModel.Instance.PlayerData;
		int[] behaviorIds = BehaviorIds;
		foreach (int behaviorId in behaviorIds)
		{
			num += (OnlySuccess ? playerData.GetSuccessCount(behaviorId) : playerData.GetCompletedCount(behaviorId));
		}
		return (int)Math.Min(num, 2147483647L);
	}

	private void OnBehaviorSettled(int behaviorId, bool success)
	{
		if (Array.IndexOf(BehaviorIds, behaviorId) >= 0 && (!OnlySuccess || success))
		{
			FinishExecute();
		}
	}
}
