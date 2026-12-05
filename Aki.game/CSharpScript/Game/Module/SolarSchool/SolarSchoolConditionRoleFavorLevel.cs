using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConditionRoleFavorLevel : ActivityConditionProgressBase
{
	private int[] RoleIds = Array.Empty<int>();

	private int MinLevel;

	private int MaxLevel;

	private int TargetCount;

	protected override bool CanListenInternal => true;

	protected override bool OnInitialize(ConditionParams p)
	{
		RoleIds = p.GetIntList("RoleId").ToArray();
		MinLevel = p.GetInt("Min", int.MinValue);
		MaxLevel = p.GetInt("Max", int.MaxValue);
		TargetCount = p.GetInt("Count", RoleIds.Length);
		return true;
	}

	public override int GetCurrent()
	{
		int num = 0;
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		int[] roleIds = RoleIds;
		foreach (int roleId in roleIds)
		{
			int conditionFavorLevel = instance.GetConditionFavorLevel(roleId);
			if (conditionFavorLevel >= MinLevel && conditionFavorLevel <= MaxLevel)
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
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolFavorChanged, OnFavorChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolFavorChanged, OnFavorChanged);
	}

	protected override void OnClear()
	{
		RoleIds = Array.Empty<int>();
		MinLevel = 0;
		MaxLevel = 0;
		TargetCount = 0;
	}

	private void OnFavorChanged(int roleId)
	{
		if (Array.IndexOf(RoleIds, roleId) >= 0)
		{
			FinishExecute();
		}
	}
}
