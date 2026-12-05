using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConditionGiftCount : ActivityConditionProgressBase, ISolarSchoolProgressCondition
{
	private int[] RoleIds = Array.Empty<int>();

	private int TargetCount;

	private bool UseLocalProgress;

	private int ProgressBaseline;

	protected override bool CanListenInternal => true;

	protected override bool OnInitialize(ConditionParams p)
	{
		RoleIds = p.GetIntList("RoleId").ToArray();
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

	private int GetRawCurrent()
	{
		long num = 0L;
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		int[] roleIds = RoleIds;
		foreach (int roleId in roleIds)
		{
			num += instance.GetConditionGiftReceivedCount(roleId);
		}
		return (int)Math.Min(num, 2147483647L);
	}

	public override int GetTarget()
	{
		return TargetCount;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolGiftCountChanged, OnGiftCountChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolGiftCountChanged, OnGiftCountChanged);
	}

	protected override void OnClear()
	{
		RoleIds = Array.Empty<int>();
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

	private void OnGiftCountChanged(int roleId)
	{
		if (Array.IndexOf(RoleIds, roleId) >= 0)
		{
			FinishExecute();
		}
	}
}
