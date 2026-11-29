using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConditionDateInRange : ActivityConditionBase
{
	private int StartDate;

	private int EndDate;

	protected override bool CanListenInternal => true;

	protected override bool OnInitialize(ConditionParams p)
	{
		StartDate = SolarSchoolUtils.ToMonthDay(p.GetInt("StartMonth"), p.GetInt("StartDay"));
		EndDate = SolarSchoolUtils.ToMonthDay(p.GetInt("EndMonth"), p.GetInt("EndDay"));
		return true;
	}

	protected override bool OnCheck()
	{
		SolarSchoolTimeData timeData = SolarSchoolGamePlayModel.Instance.TimeData;
		int num = SolarSchoolUtils.ToMonthDay(timeData.Month, timeData.Day);
		if (StartDate > EndDate)
		{
			if (num < StartDate)
			{
				return num <= EndDate;
			}
			return true;
		}
		if (num >= StartDate)
		{
			return num <= EndDate;
		}
		return false;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.SolarSchoolTimeChanged, (Action)OnTimeChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.SolarSchoolTimeChanged, (Action)OnTimeChanged);
	}

	protected override void OnClear()
	{
		StartDate = 0;
		EndDate = 0;
	}

	private void OnTimeChanged()
	{
		FinishExecute();
	}
}
