using CSharpScript.Game.Module.BossPiling;

namespace CSharpScript.Game.Module.InstanceDungeon.Define.InstanceDungeonExitHandler;

public class BossPilingExitHandler : InstanceDungeonExitHandlerBase
{
	public override bool Checker()
	{
		return BossPilingModel.Instance.CheckIsBossPiling();
	}

	public override void HandleExit(InstanceDungeonExitHandlerData? data)
	{
		BossPilingController.Instance.OpenPauseView();
	}
}
