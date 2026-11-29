using CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.InstanceDungeon.Define.InstanceDungeonExitHandler;

public class RoverlikeExitHandler : InstanceDungeonExitHandlerBase
{
	public override bool Checker()
	{
		return RoverlikeController.Instance.CheckInRoverlike();
	}

	public override void HandleExit(InstanceDungeonExitHandlerData? data)
	{
		UiManager.Instance.OpenView(EUiViewName.RoverlikePauseView);
	}
}
