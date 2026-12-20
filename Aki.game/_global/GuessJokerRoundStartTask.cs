using System;
using System.Collections.Generic;
using Aki.Protocol;

public class GuessJokerRoundStartTask : GuessJokerTaskBase
{
	private readonly int RoundNumber;

	private readonly int BlankCardChangeId;

	public GuessJokerRoundStartTask(JokerGuessRoundInfo data)
	{
		RoundNumber = data.RoundNum;
		BlankCardChangeId = data.ChangeResult;
	}

	protected override void OnExecute()
	{
		GuessJokerGamePlayView gamePlayView = GuessJokerGamePlayModel.Instance?.GetGamePlayView();
		if (gamePlayView == null)
		{
			FinishTask();
			return;
		}
		Log.Instance.Info((ELogModule)325, (ELogAuthor)79, $"回合开始：{RoundNumber} 白板变化：{BlankCardChangeId}", default(ReadOnlySpan<(string, object)>));
		bool hasBlankCard = GuessJokerGamePlayModel.Instance.GetBlankCardData() != null;
		GuessJokerGamePlayModel.Instance.NextRound();
		if ((BlankCardChangeId > 0) & hasBlankCard)
		{
			GuessJokerGamePlayModel.Instance.GetBlankCardData()?.ChangeBlankValue(BlankCardChangeId);
		}
		List<GuessJokerActionBase> list = new List<GuessJokerActionBase>();
		if (GuessJokerGamePlayModel.Instance.RoundNumber == 1)
		{
			list.Add(new GuessJokerCallbackWithCompleteAction((Action complete) =>
			{
				gamePlayView.ShowInitialRoundTip(isShow: false, complete);
			}));
			list.Add(new GuessJokerCallbackWithCompleteAction((Action complete) =>
			{
				gamePlayView.ShowOfficialRoundStartTip(() =>
				{
					complete();
					List<GuessJokerPlotAction> list2 = new List<GuessJokerPlotAction>();
					if (GuessJokerGamePlayModel.Instance.FirstPlayerTurn == EGuessJokerPlayerType.Ai)
					{
						list2.Add(new GuessJokerPlotAction(EGuessJokerPlayerType.Ai, EGuessJokerPlotTiming.FirstPlay));
						list2.Add(new GuessJokerPlotAction(EGuessJokerPlayerType.Me, EGuessJokerPlotTiming.SecondPlay));
					}
					else
					{
						list2.Add(new GuessJokerPlotAction(EGuessJokerPlayerType.Ai, EGuessJokerPlotTiming.SecondPlay));
						list2.Add(new GuessJokerPlotAction(EGuessJokerPlayerType.Me, EGuessJokerPlotTiming.FirstPlay));
					}
					GuessJokerGamePlayModel.Instance.PushPlotActions(list2.ToArray());
				});
			}));
		}
		list.Add(new GuessJokerCallbackAction(() =>
		{
			gamePlayView.ClearAllCardsChecking();
			GuessJokerGamePlayModel.Instance.UpdateNpcIdleState();
			if (hasBlankCard)
			{
				gamePlayView.BlankCardAnimPlay();
				gamePlayView.PlayGamePlayViewSequence("LevelChange", FinishTask);
			}
			else
			{
				gamePlayView.UpdateRoundNumber();
				FinishTask();
			}
		}));
		GuessJokerGamePlayModel.Instance.PushActions(list.ToArray());
	}
}
