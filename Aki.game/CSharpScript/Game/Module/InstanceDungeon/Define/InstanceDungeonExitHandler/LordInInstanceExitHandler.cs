using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.AdventureGuide;

namespace CSharpScript.Game.Module.InstanceDungeon.Define.InstanceDungeonExitHandler;

public class LordInInstanceExitHandler : InstanceDungeonExitHandlerBase
{
	[StaticVariableRuleIgnore]
	private static readonly HashSet<EDungeonSubType> CheckSubTypes = new HashSet<EDungeonSubType>
	{
		EDungeonSubType.LordInInstance,
		EDungeonSubType.Boss,
		EDungeonSubType.PlayInstShare,
		EDungeonSubType.MonsterSettlementInstShare,
		EDungeonSubType.NightmareLordInstShare,
		EDungeonSubType.LordInstShare,
		EDungeonSubType.SilentAreaInstShare
	};

	public override bool Checker()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (!GameModeController.Instance.IsInInstance())
		{
			return false;
		}
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			HashSet<EDungeonSubType> checkSubTypes = CheckSubTypes;
			InstanceDungeon value = config.Value;
			if (checkSubTypes.Contains((EDungeonSubType)value.InstSubType))
			{
				return true;
			}
		}
		return false;
	}

	public override void HandleExit(InstanceDungeonExitHandlerData? data)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RoleTrialLeaveInstanceConfirm);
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
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			InstanceDungeonEntranceController instance = InstanceDungeonEntranceController.Instance;
			bool currentRechallengeInInst = instance.GetCurrentRechallengeInInst();
			instance.RestartInstanceDungeon(currentRechallengeInInst);
			data?.CancelBack?.Invoke();
		}
	}
}
