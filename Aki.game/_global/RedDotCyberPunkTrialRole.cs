using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

public class RedDotCyberPunkTrialRole : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.OnTrialRoleDataChanged, EventCheckWithUid);
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnTrialRoleDataChanged, EventCheckWithUid);
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, EventCheckWithUid);
	}

	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.CommonActivityPage;
	}

	protected override bool IsMultiple()
	{
		return true;
	}

	protected override bool IsAllEventParamAsUId()
	{
		return false;
	}

	protected override bool OnCheck(int uId = 0)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		CyberPunkData cyberPunkData = CyberPunkController.Instance?.GetCurrentActivityData();
		if (cyberPunkData == null)
		{
			return false;
		}
		IReadOnlyList<EdgeRunnerTrial> configList = ConfigEdgeRunnerTrialByCyberPunkActivityId.GetConfigList(cyberPunkData.Id, true);
		if (configList == null || configList.Count == 0)
		{
			return false;
		}
		foreach (EdgeRunnerTrial item in configList)
		{
			EdgeRunnerTrial current = item;
			if (ActivityModel.Instance.GetActivityById(current.ActivityId) is ActivityRoleTrialData activityRoleTrialData && activityRoleTrialData.GetRewardStateByRoleId(current.Id) == ERoleTrialRewardState.FinishedAndUnClaimed)
			{
				return true;
			}
		}
		return false;
	}
}
