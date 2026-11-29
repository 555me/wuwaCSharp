namespace CSharpScript.Game.Module.InstanceDungeon.Define.InstanceDungeonExitHandler;

public class RoleTeachingExitHandler : InstanceDungeonExitHandlerBase
{
	public override bool Checker()
	{
		return AdventureGuideController.Instance.CanOpenTeachingPopup();
	}

	public override void HandleExit(InstanceDungeonExitHandlerData? data)
	{
		AdventureGuideController.Instance.OpenTeachingPopup(data);
	}
}
