using System;
using CSharpScript.Game.Module.ActivityGamePlay.CommonFSMManager;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.FSM.State;

public class DangoBrawlGameStartState : ActivityGameplayTurnStateBase<EDangoBrawlFsmState>
{
	public override void Enter(EDangoBrawlFsmState? prev)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager();
		if (battleManager == null)
		{
			Log.Instance.Error((ELogModule)348, (ELogAuthor)78, "[GameStartState] BattleManager 为空，无法决定下一个状态", default(ReadOnlySpan<(string, object)>));
			return;
		}
		EDangoBrawlFsmState stateType = (battleManager.IsRestoreFight ? EDangoBrawlFsmState.LoadingBattle : EDangoBrawlFsmState.ShopState);
		battleManager.GetBattleFsm()?.ChangeState(stateType);
	}

	public override void Exit(EDangoBrawlFsmState? next)
	{
	}
}
