using CSharpScript.Game.Module.Battle;

namespace CSharpScript.Game.Module.InstanceDungeon.Define.InstanceDungeonExitHandler;

public class FlagChallengeExitHandler : InstanceDungeonExitHandlerBase
{
	public override bool Checker()
	{
		return FlagChallengeBattleModel.Instance.IsInFlagChallengeDungeon;
	}

	public override void HandleExit(InstanceDungeonExitHandlerData? data)
	{
		FlagChallengeBattleController.Instance.OpenPauseView();
	}
}
