using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConditionTodayInstance : ActivityConditionBase
{
	private int[] InstanceIds = Array.Empty<int>();

	protected override bool CanListenInternal => true;

	protected override bool OnInitialize(ConditionParams p)
	{
		InstanceIds = p.GetIntList("InstanceIds").ToArray();
		return true;
	}

	protected override bool OnCheck()
	{
		int instanceId = SolarSchoolGamePlayModel.Instance.InstanceId;
		int[] instanceIds = InstanceIds;
		for (int i = 0; i < instanceIds.Length; i++)
		{
			if (instanceIds[i] == instanceId)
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
		InstanceIds = Array.Empty<int>();
	}

	private void OnTimeChanged()
	{
		FinishExecute();
	}
}
