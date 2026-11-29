using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.InstanceDungeon.Define.InstanceDungeonExitHandler;

public class TowerExitHandler : InstanceDungeonExitHandlerBase
{
	public override bool Checker()
	{
		return TowerModel.Instance.CheckInTower();
	}

	public override void HandleExit(InstanceDungeonExitHandlerData? data)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.TowerLeave);
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.FunctionMap[1] = Leave;
		confirmBoxDataNew.FunctionMap[2] = ReChallenge;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		void Leave()
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag("TowerGuide");
			TowerController.Instance.OpenTowerView(openCurrentFloor: true);
			data?.CancelBack?.Invoke();
		}
		void ReChallenge()
		{
			if (!TowerModel.Instance.IsWaitTowerSettlement)
			{
				UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag("TowerGuide");
				TowerController.Instance.ReChallengeTower();
				data?.ConfirmBack?.Invoke();
			}
		}
	}
}
