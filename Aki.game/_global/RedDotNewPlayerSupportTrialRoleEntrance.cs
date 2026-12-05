using System;
using CSharpScript.Game.Common.Event;

public class RedDotNewPlayerSupportTrialRoleEntrance : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.CurWorldLevelChange, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.OnActivityNewPlayerSupportEntranceRedDotUpdate, (Action)EventCheck);
		EventSystem.Instance.Add<int, int, int>(EEventName.OnGroupTrialRoleChanged, OnGroupTrialRoleChanged);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.CurWorldLevelChange, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.OnActivityNewPlayerSupportEntranceRedDotUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove<int, int, int>(EEventName.OnGroupTrialRoleChanged, OnGroupTrialRoleChanged);
	}

	protected override bool OnCheck(int uId = 0)
	{
		ActivityNewPlayerSupportData activityData = ActivityNewPlayerSupportController.Instance.ActivityData;
		if (activityData == null)
		{
			return false;
		}
		if (!activityData.IsTrialRoleUpgradeRedPoint())
		{
			return activityData.IsTrialRoleEntranceRedDot();
		}
		return true;
	}

	private void OnGroupTrialRoleChanged(int preRoleId, int curRoleId, int groupId)
	{
		EventCheck();
	}
}
