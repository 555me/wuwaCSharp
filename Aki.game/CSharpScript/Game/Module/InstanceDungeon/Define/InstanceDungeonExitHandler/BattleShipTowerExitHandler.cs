namespace CSharpScript.Game.Module.InstanceDungeon.Define.InstanceDungeonExitHandler;

public class BattleShipTowerExitHandler : InstanceDungeonExitHandlerBase
{
	public override bool Checker()
	{
		return ShipTowerModel.Instance.CheckInBattleShipTower();
	}

	public override void HandleExit(InstanceDungeonExitHandlerData? data)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ShipTowerLeaveInstance);
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.FunctionMap[1] = Leave;
		confirmBoxDataNew.FunctionMap[2] = ReChallenge;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		void Leave()
		{
			ShipTowerModel.Instance.OpenViewMainFromFight();
			data.CancelBack?.Invoke();
		}
		void ReChallenge()
		{
			ShipTowerModel.Instance.AgainChallenge();
			data.ConfirmBack?.Invoke();
		}
	}
}
