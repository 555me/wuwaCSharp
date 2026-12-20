using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class GuessJokerPlayerDrawCardTask : GuessJokerTaskBase
{
	private bool HasPlayerDrawn;

	public GuessJokerPlayerDrawCardTask()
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
		gamePlayView.UpdateCurrentPlayer(EGuessJokerPlayerType.Me);
		gamePlayView.SetPlayerCardClickCallback((int cardId, int prevSelectedCardId, bool isSelected) =>
		{
			if (IsFinished())
			{
				Log.Instance.Warn((ELogModule)325, (ELogAuthor)79, "任务已完成，忽略点击", default(ReadOnlySpan<(string, object)>));
			}
			else if (isSelected)
			{
				OnPlayerDrawCard(cardId);
			}
			else
			{
				OnPlayerChooseCard(cardId, prevSelectedCardId);
			}
		});
		List<GuessJokerActionBase> list = new List<GuessJokerActionBase>();
		list.Add(new GuessJokerCollectCardsAction(EGuessJokerPlayerType.Ai, ECardPositionType.AiBeDrawCard));
		if (GuessJokerGamePlayModel.Instance.RoundNumber >= 1)
		{
			list.Add(new GuessJokerRoundStartTipAction(EGuessJokerPlayerType.Me));
		}
		list.Add(new GuessJokerCallbackWithCompleteAction((Action complete) =>
		{
			gamePlayView.ShowPlayerDrawCardTip(isShow: true, complete);
		}));
		list.Add(new GuessJokerCallbackAction(() =>
		{
			gamePlayView.GetPositionPanel(ECardPositionType.AiBeDrawCard)?.SetCardsClickableExcept(isClickable: true);
		}));
		GuessJokerGamePlayModel.Instance.PushActions(list.ToArray());
		if (GuessJokerGamePlayModel.Instance.GetHandCardsByPlayer(EGuessJokerPlayerType.Ai).Count > 1)
		{
			GuessJokerGamePlayModel.Instance.PushPlotActions(new GuessJokerPlotAction[1]
			{
				new GuessJokerPlotAction(EGuessJokerPlayerType.Ai, EGuessJokerPlotTiming.PlayerStartDrawCard)
			});
		}
	}

	private void OnPlayerChooseCard(int cardId, int prevSelectedCardId)
	{
		if (HasPlayerDrawn)
		{
			Log.Instance.Warn((ELogModule)325, (ELogAuthor)79, "已经抽过牌，忽略选牌操作", default(ReadOnlySpan<(string, object)>));
			return;
		}
		GuessJokerGamePlayView gamePlayView = GuessJokerGamePlayModel.Instance.GetGamePlayView();
		if (gamePlayView == null)
		{
			return;
		}
		GuessJokerPositionPanelBase aiPanel = gamePlayView.GetPositionPanel(ECardPositionType.AiBeDrawCard);
		if (aiPanel != null)
		{
			gamePlayView.SetCardChoose(cardId, isSelected: true);
			List<GuessJokerActionBase> list = new List<GuessJokerActionBase>();
			list.Add(new GuessJokerCallbackAction(() =>
			{
				aiPanel.SetCardsClickableExcept(isClickable: false);
			}));
			list.Add(new GuessJokerGroupAction(new GuessJokerActionBase[3]
			{
				new GuessJokerNpcPerformAction(ENpcPokerChangeTimingType.BeChooseCard, cardId, GuessJokerUtils.GetJokerParamConfig(EGuessJokerParamKey.GuessJokerCardUpTime.ToString())),
				new GuessJokerUpCardsAction(new int[1] { cardId }),
				new GuessJokerUpCardsAction(new int[1] { prevSelectedCardId }, isUp: false)
			}));
			list.Add(new GuessJokerCallbackAction(() =>
			{
				aiPanel.SetCardsClickableExcept(isClickable: true);
			}));
			GuessJokerGamePlayModel.Instance.PushActions(list.ToArray());
			if (GuessJokerGamePlayModel.Instance.GetHandCardsByPlayer(EGuessJokerPlayerType.Ai).Count > 1)
			{
				GuessJokerGamePlayModel.Instance.PushPlotActions(new GuessJokerPlotAction[1]
				{
					new GuessJokerPlotAction(EGuessJokerPlayerType.Ai, EGuessJokerPlotTiming.PlayerChooseCard)
				});
			}
		}
	}

	private void OnPlayerDrawCard(int cardId)
	{
		if (HasPlayerDrawn)
		{
			Log.Instance.Warn((ELogModule)325, (ELogAuthor)79, "已经抽过牌，忽略重复点击", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!CanSendRequest())
		{
			Log.Instance.Warn((ELogModule)325, (ELogAuthor)79, "抽卡请求进行中，忽略重复点击", default(ReadOnlySpan<(string, object)>));
			return;
		}
		GuessJokerGamePlayView gamePlayView = GuessJokerGamePlayModel.Instance.GetGamePlayView();
		if (gamePlayView == null)
		{
			return;
		}
		GuessJokerPositionPanelBase aiPanel = gamePlayView.GetPositionPanel(ECardPositionType.AiBeDrawCard);
		if (aiPanel == null)
		{
			return;
		}
		SetRequestFinished(isFinished: true);
		HasPlayerDrawn = true;
		gamePlayView.GetCardItemById(cardId)?.SetToggleState(isSelect: true);
		GuessJokerController.Instance.RequestJokerGuessDrawCard(cardId, (int actualCardId) =>
		{
			int finalCardId = cardId;
			if (actualCardId != cardId)
			{
				aiPanel.SwapCardPositionsSilently(cardId, actualCardId);
				finalCardId = actualCardId;
			}
			GuessJokerCardData cardDataById = GuessJokerGamePlayModel.Instance.GetCardDataById(finalCardId);
			bool flag = cardDataById?.IsJoker() ?? false;
			bool flag2 = cardDataById?.IsBlank() ?? false;
			GuessJokerGamePlayModel.Instance?.UpdateCardBelongPlayerType(new int[1] { finalCardId }, EGuessJokerPlayerType.Me);
			EGuessJokerPlotTiming plotTiming = GuessJokerUtils.GetPlayerGetCardState(finalCardId);
			GuessJokerGamePlayModel.Instance?.SetPlayerDrawnCard(finalCardId);
			aiPanel.SetCardsClickableExcept(isClickable: false, finalCardId);
			gamePlayView.ClearChooseCard();
			gamePlayView.GetCardItemById(finalCardId)?.SetClickEnable(enable: false);
			List<GuessJokerActionBase> list = new List<GuessJokerActionBase>
			{
				new GuessJokerCallbackWithCompleteAction((Action complete) =>
				{
					gamePlayView.SetCardsSelect(finalCardId, complete);
				}),
				new GuessJokerCallbackWithCompleteAction((Action complete) =>
				{
					gamePlayView.ShowPlayerDrawCardTip(isShow: false, complete);
				}),
				new GuessJokerGroupAction(new GuessJokerActionBase[5]
				{
					new GuessJokerShowCardsAction(new int[1] { finalCardId }, isShow: true),
					new GuessJokerNpcPerformAction(ENpcPokerChangeTimingType.BeDrawCard, finalCardId, GuessJokerUtils.GetJokerParamConfig(EGuessJokerParamKey.GuessJokerNpcDrawCardWaitTime.ToString())),
					new GuessJokerMoveCardsAction(new int[1] { finalCardId }, ECardPositionType.Middle),
					new GuessJokerCallbackAction(() =>
					{
						GuessJokerGamePlayModel.Instance?.PushPlotActions(new GuessJokerPlotAction[1]
						{
							new GuessJokerPlotAction(EGuessJokerPlayerType.Me, plotTiming)
						});
					}),
					new GuessJokerCollectCardsAction(EGuessJokerPlayerType.Ai, ECardPositionType.AiHand)
				})
			};
			if (flag)
			{
				list.Add(new GuessJokerCallbackWithCompleteAction((Action complete) =>
				{
					gamePlayView.ShowDrawSpecialTip(isShow: true, isGood: false, EGuessJokerPlayerType.Me, complete);
				}));
				list.Add(new GuessJokerCallbackWithCompleteAction((Action complete) =>
				{
					gamePlayView.ShowDrawSpecialTip(isShow: false, isGood: false, EGuessJokerPlayerType.Me, complete);
				}));
				list.Add(new GuessJokerCallbackAction(() =>
				{
					EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "GuessJokerDrawJoker");
				}));
			}
			else if (flag2)
			{
				list.Add(new GuessJokerCallbackWithCompleteAction((Action complete) =>
				{
					gamePlayView.ShowDrawSpecialTip(isShow: true, isGood: true, EGuessJokerPlayerType.Me, complete);
				}));
				list.Add(new GuessJokerCallbackWithCompleteAction((Action complete) =>
				{
					gamePlayView.ShowDrawSpecialTip(isShow: false, isGood: true, EGuessJokerPlayerType.Me, complete);
				}));
				list.Add(new GuessJokerCallbackAction(() =>
				{
					EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "GuessJokerDrawChange");
				}));
			}
			list.Add(new GuessJokerCallbackAction(() =>
			{
				EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "GuessJokerAfterDraw");
			}));
			list.Add(new GuessJokerCallbackAction(() =>
			{
				gamePlayView.HidePlayerButtons();
				GuessJokerGamePlayModel.Instance.UpdateNpcIdleState();
				FinishTask();
			}));
			GuessJokerGamePlayModel.Instance.PushActions(list.ToArray());
		});
	}

	protected override void OnComplete()
	{
		GuessJokerGamePlayModel.Instance.SetNpcEnterInteractiveStage(isInteractive: false);
	}
}
