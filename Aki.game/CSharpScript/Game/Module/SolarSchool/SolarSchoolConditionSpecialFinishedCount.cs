using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConditionSpecialFinishedCount : ActivityConditionProgressBase, ISolarSchoolProgressCondition
{
	private int TargetCount;

	private bool UseLocalProgress;

	private int ProgressBaseline;

	protected override bool CanListenInternal => true;

	protected override bool OnInitialize(ConditionParams p)
	{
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
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolSpecialStateChanged, OnSpecialStateChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolSpecialStateChanged, OnSpecialStateChanged);
	}

	protected override void OnClear()
	{
		TargetCount = 0;
		UseLocalProgress = false;
		ProgressBaseline = 0;
	}

	public void RestoreProgress(int progress)
	{
		UseLocalProgress = true;
		ProgressBaseline = Math.Max(GetRawCurrent() - progress, 0);
	}

	public int GetSaveProgress()
	{
		return Math.Clamp(GetCurrent(), 0, GetTarget());
	}

	private int GetRawCurrent()
	{
		return SolarSchoolGamePlayModel.Instance.PlayerData.GetFinishedSpecialCount();
	}

	private void OnSpecialStateChanged(int behaviorId)
	{
		FinishExecute();
	}
}
