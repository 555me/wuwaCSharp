using System;
using System.Collections.Generic;

public class GuessJokerPlayerPlayCardTask : GuessJokerTaskBase
{
	public GuessJokerPlayerPlayCardTask()
	{
		TaskType = EGuessJokerTaskType.Interactive;
	}

	protected override void OnExecute()
	{
		GuessJokerGamePlayView gamePlayView = GuessJokerGamePlayModel.Instance.GetGamePlayView();
		if (gamePlayView == null)
		{
			FinishTask();
			return;
		}
		GuessJokerGamePlayModel.Instance.SetNpcEnterInteractiveStage(isInteractive: true);
		Log.Instance.Info((ELogModule)322, (ELogAuthor)79, "【task】玩家出牌", default(ReadOnlySpan<(string, object)>));
		List<IPlayCardInfo> playerPlayCardIdList = GuessJokerGamePlayModel.Instance.GetPlayerPlayCardIdList();
		List<int> playCardList = new List<int>();
		int normalCardPairCount = 0;
		for (int i = 0; i < playerPlayCardIdList.Count; i++)
		{
			IPlayCardInfo playCardInfo = playerPlayCardIdList[i];
			for (int j = 0; j < playCardInfo.CardIdList.Length; j++)
			{
				playCardList.Add(playCardInfo.CardIdList[j]);
			}
			normalCardPairCount++;
		}
		if (normalCardPairCount == 0)
		{
			if (GuessJokerGamePlayModel.Instance.RoundNumber != 0 || GuessJokerGamePlayModel.Instance.ShowInitialNoPairTip)
			{
				GuessJokerController.Instance.OpenGuessJokerFloatTipsView("GuessJoker_Player_NoPlayCard");
			}
			GuessJokerGamePlayModel.Instance.PushActions(new _003C_003Ez__ReadOnlyArray<GuessJokerActionBase>(new GuessJokerActionBase[2]
			{
				new GuessJokerCollectCardsAction(EGuessJokerPlayerType.Me, ECardPositionType.PlayerHand),
				new GuessJokerCallbackAction(() =>
				{
					SetRequestFinished(isFinished: true);
					GuessJokerController.Instance.RequestJokerGuessPlayCard(Array.Empty<int>(), FinishWithShuffleCheck);
				})
			}));
			return;
		}
		gamePlayView.SetPlayerPlayCardInteractiveCallback((int[] selectedPlayCardList) =>
		{
			if (!CanSendRequest())
			{
				Log.Instance.Warn((ELogModule)322, (ELogAuthor)79, "出牌请求进行中，忽略重复点击", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				SetRequestFinished(isFinished: true);
				GuessJokerController.Instance.RequestJokerGuessPlayCard(selectedPlayCardList, () =>
				{
					if (selectedPlayCardList.Length == 0)
					{
						GuessJokerController.Instance.OpenGuessJokerFloatTipsView("GuessJoker_Player_GiveUpPlayCard");
					}
					GuessJokerGamePlayModel.Instance.UpdateCardBelongPlayerType(selectedPlayCardList);
					bool flag = GuessJokerGamePlayModel.Instance.GetHandCardsByPlayer(EGuessJokerPlayerType.Me).Count == 0;
					List<GuessJokerActionBase> list2 = new List<GuessJokerActionBase>
					{
						new GuessJokerGroupAction(new GuessJokerActionBase[2]
						{
							new GuessJokerMoveCardsAction(selectedPlayCardList, ECardPositionType.Middle),
							new GuessJokerCollectCardsAction(EGuessJokerPlayerType.Me, ECardPositionType.PlayerHand)
						})
					};
					if (flag)
					{
						list2.Add(new GuessJokerCallbackWithCompleteAction((Action complete) =>
						{
							gamePlayView.ShowWinLoseReasonTip(EGuessJokerPlayerType.Me, "GuessJoker_PlayAllCardsTipText", isGood: true, () =>
							{
								complete();
								FinishTask();
							});
						}));
					}
					else
					{
						list2.Add(new GuessJokerRemoveMiddleCardsAction());
						list2.Add(new GuessJokerCallbackAction(() =>
						{
							gamePlayView.SetPositionPanelCardsDark(ECardPositionType.PlayerHand, isDark: false);
							GuessJokerGamePlayModel.Instance.UpdateNpcIdleState();
							gamePlayView.SetPlayerCardClickCallback(null);
							FinishWithShuffleCheck();
						}));
					}
					GuessJokerGamePlayModel.Instance.PushActions(list2.ToArray());
				});
			}
		});
		int roundNumber = GuessJokerGamePlayModel.Instance.RoundNumber;
		List<GuessJokerActionBase> list = new List<GuessJokerActionBase>();
		if (roundNumber == 0)
		{
			gamePlayView.UpdateCurrentPlayer(EGuessJokerPlayerType.Me);
			list.Add(new GuessJokerRoundStartTipAction(EGuessJokerPlayerType.Me));
		}
		list.Add(new GuessJokerCollectCardsAction(EGuessJokerPlayerType.Me, ECardPositionType.PlayerPlay));
		list.Add(new GuessJokerCallbackAction(() =>
		{
			gamePlayView.SetPositionPanelCardsDark(ECardPositionType.PlayerPlay, isDark: true, playCardList.ToArray());
		}));
		list.Add(new GuessJokerUpCardsAction(playCardList.ToArray()));
		list.Add(new GuessJokerCallbackAction(() =>
		{
			gamePlayView.ShowPlayerButtons(normalCardPairCount);
		}));
		GuessJokerGamePlayModel.Instance.PushActions(list.ToArray());
	}

	private void FinishWithShuffleCheck()
	{
		if (GuessJokerGamePlayModel.Instance.HasPlayerNewCardInHand())
		{
			GuessJokerGamePlayModel.Instance.PushActions(new GuessJokerActionBase[2]
			{
				new GuessJokerShuffleCardsAction(ECardPositionType.PlayerHand),
				new GuessJokerCallbackAction(() =>
				{
					GuessJokerGamePlayModel.Instance.ClearPlayerDrawnCard();
					FinishTask();
				})
			});
		}
		else
		{
			GuessJokerGamePlayModel.Instance.ClearPlayerDrawnCard();
			FinishTask();
		}
	}

	protected override void OnComplete()
	{
		GuessJokerGamePlayModel.Instance.SetNpcEnterInteractiveStage(isInteractive: false);
	}
}
