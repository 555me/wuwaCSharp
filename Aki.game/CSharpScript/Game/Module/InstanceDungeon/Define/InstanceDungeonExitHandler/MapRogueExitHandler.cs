using CSharpScript.Game.Module.MapRogue;

namespace CSharpScript.Game.Module.InstanceDungeon.Define.InstanceDungeonExitHandler;

public class MapRogueExitHandler : InstanceDungeonExitHandlerBase
{
	public override bool Checker()
	{
		return MapRogueController.Instance.CheckInMapRogueInstance();
	}

	public override void HandleExit(InstanceDungeonExitHandlerData? data)
	{
		MapRogueController.Instance.OpenExploreEnd(exitToMap: true);
	}
}
