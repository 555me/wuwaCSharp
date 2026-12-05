namespace CSharpScript.Game.Module.InstanceDungeon.Define.InstanceDungeonExitHandler;

public class BattleBabelTowerExitHandler : InstanceDungeonExitHandlerBase
{
	public override bool Checker()
	{
		return BabelTowerModel.Instance.CheckInBattleBabelTower();
	}

	public override void HandleExit(InstanceDungeonExitHandlerData? data)
	{
		BabelTowerController.Instance.OnClickInstanceDungeonExitButton();
	}
}
