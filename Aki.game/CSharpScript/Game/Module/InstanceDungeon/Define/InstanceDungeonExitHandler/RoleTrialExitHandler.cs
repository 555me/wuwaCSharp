using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

namespace CSharpScript.Game.Module.InstanceDungeon.Define.InstanceDungeonExitHandler;

public class RoleTrialExitHandler : InstanceDungeonExitHandlerBase
{
	public override bool Checker()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (!GameModeController.Instance.IsInInstance())
		{
			return false;
		}
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			if (value.InstSubType == 40)
			{
				return true;
			}
		}
		return false;
	}

	public override void HandleExit(InstanceDungeonExitHandlerData? data)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(IsCyberPunkRoleTrialInstance() ? EConfirmBoxConfigId.CyberPunkRoleTrialExitConfirm : EConfirmBoxConfigId.RoleTrialLeaveInstanceConfirm);
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.FunctionMap[0] = data?.CancelBack;
		confirmBoxDataNew.FunctionMap[1] = ReChallenge;
		confirmBoxDataNew.FunctionMap[2] = Leave;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		void Leave()
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			InstanceDungeonEntranceController.Instance.LeaveInstanceDungeonRequest((LeaveInstWay)0);
			data?.ConfirmBack?.Invoke();
		}
		void ReChallenge()
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			InstanceDungeonEntranceController.Instance.RestartInstanceDungeon();
			data?.CancelBack?.Invoke();
		}
	}

	private bool IsCyberPunkRoleTrialInstance()
	{
		foreach (ActivityBaseData item in ActivityModel.Instance.GetCurrentActivitiesByType(8))
		{
			if (item is ActivityRoleTrialData activityRoleTrialData && activityRoleTrialData.IsRoleInstanceOn())
			{
				IReadOnlyList<EdgeRunnerTrial> readOnlyList = CyberPunkConfig.Instance?.GetTrialRoleListByTrialActivityId(activityRoleTrialData.Id);
				if (readOnlyList != null && readOnlyList.Count > 0)
				{
					return true;
				}
			}
		}
		return false;
	}
}
