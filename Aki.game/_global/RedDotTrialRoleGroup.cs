using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;

public class RedDotTrialRoleGroup : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnGroupTrialRoleRedDotUpdate, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.CurWorldLevelChange, (Action)EventCheck);
		EventSystem.Instance.Add<int, int, int>(EEventName.OnGroupTrialRoleChanged, OnGroupTrialRoleChanged);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnGroupTrialRoleRedDotUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.CurWorldLevelChange, (Action)EventCheck);
		EventSystem.Instance.Remove<int, int, int>(EEventName.OnGroupTrialRoleChanged, OnGroupTrialRoleChanged);
	}

	protected override bool IsAllEventParamAsUId()
	{
		return false;
	}

	protected override bool IsMultiple()
	{
		return true;
	}

	protected override bool OnCheck(int uId = 0)
	{
		if (uId == 0 || !RoleUtils.IsTrialRole(uId))
		{
			return false;
		}
		bool trialRoleUnlockRedDotById = TrialRoleModel.Instance.GetTrialRoleUnlockRedDotById(uId);
		bool upgradeRedDotById = TrialRoleModel.Instance.GetUpgradeRedDotById(uId);
		return trialRoleUnlockRedDotById | upgradeRedDotById;
	}

	private void OnGroupTrialRoleChanged(int preRoleId, int curRoleId, int groupId)
	{
		EventCheck();
	}
}
