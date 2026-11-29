using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConditionTimeSlot : ActivityConditionBase
{
	private int[] TimeSlots = Array.Empty<int>();

	protected override bool CanListenInternal => true;

	protected override bool OnInitialize(ConditionParams p)
	{
		TimeSlots = p.GetIntList("TimeSlots").ToArray();
		return true;
	}

	protected override bool OnCheck()
	{
		int currentSlot = (int)SolarSchoolGamePlayModel.Instance.TimeData.CurrentSlot;
		int[] timeSlots = TimeSlots;
		for (int i = 0; i < timeSlots.Length; i++)
		{
			if (timeSlots[i] == currentSlot)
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
		TimeSlots = Array.Empty<int>();
	}

	private void OnTimeChanged()
	{
		FinishExecute();
	}
}
