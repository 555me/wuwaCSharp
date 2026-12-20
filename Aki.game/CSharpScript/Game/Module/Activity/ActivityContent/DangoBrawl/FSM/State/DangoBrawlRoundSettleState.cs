using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityGamePlay.CommonFSMManager;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.FSM.State;

public class DangoBrawlRoundSettleState : ActivityGameplayTurnStateBase<EDangoBrawlFsmState>
{
	protected bool? IsFinalRoundRecord;

	public override void Enter(EDangoBrawlFsmState? prev)
	{
		EventSystem.Instance.Emit(EEventName.OnDangoBrawlEnterRoundSettle);
		DangoBrawlModel.Instance.ResetPlayRate();
		DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager();
		if (battleManager == null)
		{
			Log.Instance.Error((ELogModule)348, (ELogAuthor)78, "[RoundSettleState] BattleManager 为空，无法决定下一个状态", default(ReadOnlySpan<(string, object)>));
			return;
		}
		bool valueOrDefault = battleManager.IsWin == true;
		UiManager.Instance.OpenView(valueOrDefault ? EUiViewName.DangoBrawlRoundSuccessSettleView : EUiViewName.DangoBrawlRoundFailureSettleView);
		IsFinalRoundRecord = battleManager.IsFinalRound();
	}

	public override void Tick(float delta)
	{
		DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager();
		if (battleManager?.FightingClock != null)
		{
			battleManager.FightingClock.Tick(delta);
			battleManager.BattleReportPlayer?.Tick(delta);
		}
	}

	public override void Exit(EDangoBrawlFsmState? next)
	{
		DangoBrawlBattleManager? battleManager = DangoBrawlModel.Instance.GetBattleManager();
		battleManager?.ClearTimerSystem();
		battleManager?.DestroyBattleReportPlayer();
	}
}
