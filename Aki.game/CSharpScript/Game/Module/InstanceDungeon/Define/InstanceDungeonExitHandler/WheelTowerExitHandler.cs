using Aki.Protocol;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.InstanceDungeon.Define.InstanceDungeonExitHandler;

public class WheelTowerExitHandler : InstanceDungeonExitHandlerBase
{
	public override bool Checker()
	{
		return WheelTowerModel.Instance.CheckInInstanceDungeon();
	}

	public override void HandleExit(InstanceDungeonExitHandlerData? data)
	{
		bool flag = UiManager.Instance.IsViewOpen(EUiViewName.WheelTowerModeSelectView);
		bool flag2 = UiManager.Instance.IsViewOpen(EUiViewName.WheelTowerMainView);
		if (flag | flag2)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.WheelTowerReturnWorldConfirm);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				InstanceDungeonEntranceController.Instance.LeaveInstanceDungeonRequest((LeaveInstWay)0);
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew2 = new ConfirmBoxDataNew(EConfirmBoxConfigId.WheelTowerInstanceExitConfirm);
		confirmBoxDataNew2.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew2.FunctionMap[1] = () =>
		{
			WheelTowerController.Instance.SetBanTimeStop(ban: false);
			WheelTowerController.Instance.RequestEndChallenge(() =>
			{
				int selectedRound = WheelTowerModel.Instance.SelectedRound;
				UiManager.Instance.OpenView(EUiViewName.WheelTowerPrepareView, selectedRound);
			});
		};
		confirmBoxDataNew2.FunctionMap[2] = () =>
		{
			WheelTowerController.Instance.RequestSelectedRoundChallenge();
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew2);
	}
}
