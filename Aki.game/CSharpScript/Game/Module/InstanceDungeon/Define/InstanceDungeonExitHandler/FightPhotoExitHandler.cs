using System;
using Aki.Config;

namespace CSharpScript.Game.Module.InstanceDungeon.Define.InstanceDungeonExitHandler;

public class FightPhotoExitHandler : InstanceDungeonExitHandlerBase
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
			if (value.InstSubType == 42)
			{
				return true;
			}
		}
		return false;
	}

	public override void HandleExit(InstanceDungeonExitHandlerData? data)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(FightPhotoController.Instance.GetActivityData().GetCurrentLevelData().IsFinished ? EConfirmBoxConfigId.FinishFightPhotoLeaveInstanceConfirm : EConfirmBoxConfigId.UnFinishFightPhotoLeaveInstanceConfirm);
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.FunctionMap[0] = data?.CancelBack;
		confirmBoxDataNew.FunctionMap[1] = data?.CancelBack;
		confirmBoxDataNew.FunctionMap[2] = Leave;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		void Leave()
		{
			FightPhotoController.Instance.LeaveInstanceDungeon();
			data?.ConfirmBack?.Invoke();
		}
	}
}
