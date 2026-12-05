using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConditionWeekday : ActivityConditionBase
{
	private int[] Weekdays = Array.Empty<int>();

	protected override bool CanListenInternal => true;

	protected override bool OnInitialize(ConditionParams p)
	{
		Weekdays = p.GetIntList("Weekdays").ToArray();
		return true;
	}

	protected override bool OnCheck()
	{
		int currentWeekday = SolarSchoolGamePlayModel.Instance.TimeData.CurrentWeekday;
		int[] weekdays = Weekdays;
		for (int i = 0; i < weekdays.Length; i++)
		{
			if (weekdays[i] == currentWeekday)
			{
				return true;
			}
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
		Weekdays = Array.Empty<int>();
	}

	private void OnTimeChanged()
	{
		FinishExecute();
	}
}
