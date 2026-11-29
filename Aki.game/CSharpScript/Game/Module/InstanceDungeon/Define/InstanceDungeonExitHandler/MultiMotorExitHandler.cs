using CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor;

namespace CSharpScript.Game.Module.InstanceDungeon.Define.InstanceDungeonExitHandler;

public class MultiMotorExitHandler : InstanceDungeonExitHandlerBase
{
	public override bool Checker()
	{
		MultiMotorController instance = MultiMotorController.Instance;
		if (instance == null || !instance.CheckInMultiMotorParkourDungeon())
		{
			return false;
		}
		return true;
	}

	public override void HandleExit(InstanceDungeonExitHandlerData? data)
	{
		if (!GameModeModel.Instance.IsMulti)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.BattleViewLeaveInstance);
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				//IL_0005: Unknown result type (might be due to invalid IL or missing references)
				InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon();
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else if (OnlineModel.Instance.GetIsMyTeam())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("MultiMotorHostCannotExit");
		}
		else
		{
			ConfirmBoxDataNew confirmBoxDataNew2 = new ConfirmBoxDataNew(EConfirmBoxConfigId.BattleViewLeaveInstance);
			confirmBoxDataNew2.IsEscViewTriggerCallBack = false;
			confirmBoxDataNew2.FunctionMap[2] = () =>
			{
				OnlineController.Instance.LeaveWorldTeamRequest(PlayerInfoModel.Instance.GetId().GetValueOrDefault());
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew2);
		}
	}
}
