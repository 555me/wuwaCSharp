using System;
using System.Collections.Generic;
using Aki.Protocol;

public class GuessJokerAiPlayCardTask : GuessJokerTaskBase
{
	public List<int> CardIdList = new List<int>();

	public GuessJokerAiPlayCardTask(JokerGuessPlayCardAction data)
	{
		if (data.PlayCard == null)
		{
			return;
		}
		foreach (int cardId in data.PlayCard.CardIds)
		{
			CardIdList.Add(cardId);
		}
	}

	protected override void OnExecute()
	{
		int roundNumber = GuessJokerGamePlayModel.Instance.RoundNumber;
		if (CardIdList.Count == 0)
		{
			if (roundNumber != 0 || GuessJokerGamePlayModel.Instance.ShowInitialNoPairTip)
			{
				GuessJokerController.Instance.OpenGuessJokerFloatTipsView("GuessJoker_Ai_NoPlayCard");
			}
			FinishWithShuffleCheck();
			return;
		}
		GuessJokerGamePlayView gameplayView = GuessJokerGamePlayModel.Instance.GetGamePlayView();
		Log.Instance.Info((ELogModule)325, (ELogAuthor)79, string.Format("Ai出牌：{0}", string.Join(",", CardIdList)), default(ReadOnlySpan<(string, object)>));
		List<GuessJokerActionBase> list = new List<GuessJokerActionBase>();
		if (roundNumber == 0)
		{
			gameplayView.UpdateCurrentPlayer(EGuessJokerPlayerType.Ai);
			list.Add(new GuessJokerRoundStartTipAction(EGuessJokerPlayerType.Ai));
		}
		GuessJokerGamePlayModel.Instance?.UpdateCardBelongPlayerType(CardIdList.ToArray());
		bool flag = GuessJokerGamePlayModel.Instance.GetHandCardsByPlayer(EGuessJokerPlayerType.Ai).Count == 0;
		list.Add(new GuessJokerCallbackAction(() =>
		{
			gameplayView.SetPositionPanelCardsDark(ECardPositionType.PlayerHand, isDark: true);
		}));
		list.Add(new GuessJokerShowCardsAction(CardIdList.ToArray(), isShow: true));
		list.Add(new GuessJokerCallbackAction(() =>
		{
		}));
		list.Add(new GuessJokerGroupAction(new GuessJokerActionBase[2]
		{
			new GuessJokerMoveCardsAction(CardIdList.ToArray(), ECardPositionType.Middle),
			new GuessJokerCollectCardsAction(EGuessJokerPlayerType.Ai, ECardPositionType.AiHand)
		}));
		if (flag)
		{
			list.Add(new GuessJokerCallbackWithCompleteAction((Action complete) =>
			{
				gameplayView.ShowWinLoseReasonTip(EGuessJokerPlayerType.Ai, "GuessJoker_PlayAllCardsTipText", isGood: true, () =>
				{
					complete();
					FinishTask();
				});
			}));
		}
		else
		{
			list.Add(new GuessJokerRemoveMiddleCardsAction());
			list.Add(new GuessJokerCallbackAction(() =>
			{
				gameplayView.SetPositionPanelCardsDark(ECardPositionType.PlayerHand, isDark: false);
			}));
			list.Add(new GuessJokerCallbackAction(() =>
			{
				GuessJokerGamePlayModel.Instance.UpdateNpcIdleState();
				FinishWithShuffleCheck();
			}));
		}
		GuessJokerGamePlayModel.Instance.PushActions(list.ToArray());
	}

	private void FinishWithShuffleCheck()
	{
		if (GuessJokerGamePlayModel.Instance.HasAiNewCardInHand())
		{
			GuessJokerGamePlayModel.Instance.PushActions(new GuessJokerActionBase[3]
			{
				new GuessJokerCollectCardsAction(EGuessJokerPlayerType.Ai, ECardPositionType.AiHand),
				new GuessJokerShuffleCardsAction(ECardPositionType.AiHand),
				new GuessJokerCallbackAction(() =>
				{
					GuessJokerGamePlayModel.Instance.ClearAiDrawnCard();
					FinishTask();
				})
			});
		}
		else
		{
			GuessJokerGamePlayModel.Instance.ClearAiDrawnCard();
			FinishTask();
		}
	}
}
