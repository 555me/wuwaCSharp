using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConditionDateReached : ActivityConditionBase
{
	private int TargetDate;

	private bool IncludeSelf;

	protected override bool CanListenInternal => true;

	protected override bool OnInitialize(ConditionParams p)
	{
		TargetDate = SolarSchoolUtils.ToMonthDay(p.GetInt("Month"), p.GetInt("Day"));
		IncludeSelf = p.GetBool("IncludeSelf", def: true);
		return true;
	}

	protected override bool OnCheck()
	{
		SolarSchoolTimeData timeData = SolarSchoolGamePlayModel.Instance.TimeData;
		int num = SolarSchoolUtils.ToMonthDay(timeData.Month, timeData.Day);
		if (!IncludeSelf)
		{
			return num > TargetDate;
		}
		return num >= TargetDate;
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
		TargetDate = 0;
		IncludeSelf = false;
	}

	private void OnTimeChanged()
	{
		FinishExecute();
	}
}
