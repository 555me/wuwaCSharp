using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConditionLocationUnlocked : ActivityConditionProgressBase
{
	private int[] LocationIds = Array.Empty<int>();

	protected override bool CanListenInternal => true;

	protected override bool OnInitialize(ConditionParams p)
	{
		LocationIds = p.GetIntList("LocationId").ToArray();
		return true;
	}

	public override int GetCurrent()
	{
		int num = 0;
		int[] locationIds = LocationIds;
		foreach (int locationId in locationIds)
		{
			if (SolarSchoolGamePlayModel.Instance.MapData.IsLocationUnlocked(locationId))
			{
				num++;
			}
		}
		return num;
	}

	public override int GetTarget()
	{
		return LocationIds.Length;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolLocationUnlocked, OnLocationUnlocked);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolLocationUnlocked, OnLocationUnlocked);
	}

	protected override void OnClear()
	{
		LocationIds = Array.Empty<int>();
	}

	private void OnLocationUnlocked(int locationId)
	{
		int[] locationIds = LocationIds;
		for (int i = 0; i < locationIds.Length; i++)
		{
			if (locationIds[i] == locationId)
			{
				FinishExecute();
				break;
			}
		}
	}
}
