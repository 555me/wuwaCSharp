using CSharpScript.Game.Module.HonamiStory;

namespace CSharpScript.Game.Module.InstanceDungeon.Define.InstanceDungeonExitHandler;

public class HonamiStoryExitHandler : InstanceDungeonExitHandlerBase
{
	public override bool Checker()
	{
		return HonamiStoryUtil.CheckInHonamiStoryDungeon();
	}

	public override void HandleExit(InstanceDungeonExitHandlerData? data)
	{
		HonamiStoryController.Instance.TryHonamiStoryInstLeave();
	}
}
