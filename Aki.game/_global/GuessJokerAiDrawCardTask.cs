using System;
using System.Collections.Generic;
using Aki.Protocol;

public class GuessJokerAiDrawCardTask : GuessJokerTaskBase
{
	private readonly int CardId;

	private readonly int SkillId;

	public GuessJokerAiDrawCardTask(JokerGuessDrawCardAction data)
	{
		CardId = data.DrawCard;
		SkillId = data.PreSkill;
	}

	protected override void OnExecute()
	{
		GuessJokerGamePlayView guessJokerGamePlayView = GuessJokerGamePlayModel.Instance?.GetGamePlayView();
		if (guessJokerGamePlayView == null)
		{
			FinishTask();
			return;
		}
		Log.Instance.Info((ELogModule)325, (ELogAuthor)79, $"【task】Ai抽牌：{CardId}，技能ID：{SkillId}", default(ReadOnlySpan<(string, object)>));
		if (SkillId == 0)
		{
			guessJokerGamePlayView.UpdateCurrentPlayer(EGuessJokerPlayerType.Ai);
		}
		List<GuessJokerActionBase> list = new List<GuessJokerActionBase>();
		foreach (GuessJokerActionBase item in GetDrawCardActionsBySkill())
		{
			list.Add(item);
		}
		foreach (GuessJokerActionBase defaultGetCardAction in GetDefaultGetCardActions())
		{
			list.Add(defaultGetCardAction);
		}
		GuessJokerGamePlayModel.Instance.PushActions(list.ToArray());
	}

	private List<GuessJokerActionBase> GetDrawCardActionsBySkill()
	{
		if (SkillId == 151001)
		{
			return GetLuhesiDrawCardActions();
		}
		if (SkillId == 100001 || SkillId == 130401)
		{
			return GetPlayerDrawCardActions();
		}
		return GetDefaultDrawCardActions();
	}

	private List<GuessJokerActionBase> GetDefaultDrawCardActions()
	{
		GuessJokerGamePlayView gamePlayView = GuessJokerGamePlayModel.Instance.GetGamePlayView();
		List<GuessJokerActionBase> list = new List<GuessJokerActionBase>();
		list.Add(new GuessJokerCollectCardsAction(EGuessJokerPlayerType.Me, ECardPositionType.PlayerBeDrawCard));
		if (GuessJokerGamePlayModel.Instance.RoundNumber >= 1 && SkillId == 0)
		{
			list.Add(new GuessJokerRoundStartTipAction(EGuessJokerPlayerType.Ai));
		}
		list.Add(new GuessJokerNpcPerformAction(ENpcPokerChangeTimingType.ChooseCard, CardId));
		list.Add(new GuessJokerCallbackWithCompleteAction((Action complete) =>
		{
			gamePlayView.ShowAiSelectCardTip(isShow: true, complete);
		}));
		list.Add(new GuessJokerUpCardsAction(new int[1] { CardId }));
		list.Add(new GuessJokerCallbackWithCompleteAction((Action complete) =>
		{
			gamePlayView.SetCardsSelect(CardId, complete);
		}));
		return list;
	}

	private List<GuessJokerActionBase> GetPlayerDrawCardActions()
	{
		GuessJokerGamePlayView gamePlayView = GuessJokerGamePlayModel.Instance.GetGamePlayView();
		List<GuessJokerActionBase> list = new List<GuessJokerActionBase>();
		list.Add(new GuessJokerCollectCardsAction(EGuessJokerPlayerType.Me, ECardPositionType.PlayerBeDrawCard));
		list.Add(new GuessJokerShuffleCardsAction(ECardPositionType.PlayerBeDrawCard));
		if (GuessJokerGamePlayModel.Instance.RoundNumber >= 1 && SkillId == 0)
		{
			list.Add(new GuessJokerRoundStartTipAction(EGuessJokerPlayerType.Ai));
		}
		list.Add(new GuessJokerNpcPerformAction(ENpcPokerChangeTimingType.ChooseCard, CardId));
		list.Add(new GuessJokerCallbackWithCompleteAction((Action complete) =>
		{
			gamePlayView.ShowAiSelectCardTip(isShow: true, complete);
		}));
		list.Add(new GuessJokerUpCardsAction(new int[1] { CardId }));
		list.Add(new GuessJokerCallbackWithCompleteAction((Action complete) =>
		{
			gamePlayView.SetCardsSelect(CardId, complete);
		}));
		return list;
	}

	private List<GuessJokerActionBase> GetLuhesiDrawCardActions()
	{
		int jokerCardId = GuessJokerGamePlayModel.Instance.GetJokerCardId();
		GuessJokerCardData cardDataById = GuessJokerGamePlayModel.Instance.GetCardDataById(jokerCardId);
		if (cardDataById != null && cardDataById.GetBelongPlayerType() == EGuessJokerPlayerType.Ai)
		{
			return GetDefaultDrawCardActions();
		}
		GuessJokerGamePlayView gamePlayView = GuessJokerGamePlayModel.Instance.GetGamePlayView();
		List<GuessJokerActionBase> list = new List<GuessJokerActionBase>();
		list.Add(new GuessJokerCollectCardsAction(EGuessJokerPlayerType.Me, ECardPositionType.PlayerBeDrawCard));
		list.Add(new GuessJokerNpcPerformAction(ENpcPokerChangeTimingType.ChooseCard, CardId));
		list.Add(new GuessJokerCallbackWithCompleteAction((Action complete) =>
		{
			gamePlayView.ShowAiSelectCardTip(isShow: true, complete);
		}));
		list.Add(new GuessJokerGroupAction(new GuessJokerActionBase[2]
		{
			new GuessJokerCallbackWithCompleteAction((Action complete) =>
			{
				gamePlayView.SetCardsSelect(jokerCardId, complete);
			}),
			new GuessJokerUpCardsAction(new int[1] { jokerCardId })
		}));
		list.Add(new GuessJokerCallbackAction(() =>
		{
			GuessJokerGamePlayModel.Instance.PushPlotActions(new GuessJokerPlotAction[1]
			{
				new GuessJokerPlotAction(EGuessJokerPlayerType.Ai, EGuessJokerPlotTiming.ExecuteSkill, SkillId)
			});
		}));
		list.Add(new GuessJokerWaitAction(500f));
		list.Add(new GuessJokerGroupAction(new GuessJokerActionBase[3]
		{
			new GuessJokerCallbackWithCompleteAction((Action complete) =>
			{
				gamePlayView.SetCardsSelect(CardId, complete);
			}),
			new GuessJokerUpCardsAction(new int[1] { jokerCardId }, isUp: false),
			new GuessJokerUpCardsAction(new int[1] { CardId })
		}));
		return list;
	}

	private List<GuessJokerActionBase> GetDefaultGetCardActions()
	{
		List<GuessJokerActionBase> list = new List<GuessJokerActionBase>();
		GuessJokerGamePlayView gamePlayView = GuessJokerGamePlayModel.Instance.GetGamePlayView();
		GuessJokerCardData cardDataById = GuessJokerGamePlayModel.Instance.GetCardDataById(CardId);
		bool flag = cardDataById?.IsJoker() ?? false;
		bool flag2 = cardDataById?.IsBlank() ?? false;
		list.Add(new GuessJokerCallbackAction(() =>
		{
			GuessJokerGamePlayModel.Instance.UpdateCardBelongPlayerType(new _003C_003Ez__ReadOnlySingleElementList<int>(CardId), EGuessJokerPlayerType.Ai);
			GuessJokerGamePlayModel.Instance?.SetAiDrawnCard(CardId);
		}));
		list.Add(new GuessJokerGroupAction(new GuessJokerActionBase[3]
		{
			new GuessJokerMoveCardsAction(new int[1] { CardId }, ECardPositionType.Middle),
			new GuessJokerCollectCardsAction(EGuessJokerPlayerType.Me, ECardPositionType.PlayerHand),
			new GuessJokerCallbackWithCompleteAction((Action complete) =>
			{
				gamePlayView.ShowAiSelectCardTip(isShow: false, complete);
			})
		}));
		if (flag)
		{
			list.Add(new GuessJokerCallbackWithCompleteAction((Action complete) =>
			{
				gamePlayView.ShowDrawSpecialTip(isShow: true, isGood: false, EGuessJokerPlayerType.Ai, complete);
			}));
		}
		else if (flag2)
		{
			list.Add(new GuessJokerCallbackWithCompleteAction((Action complete) =>
			{
				gamePlayView.ShowDrawSpecialTip(isShow: true, isGood: true, EGuessJokerPlayerType.Ai, complete);
			}));
		}
		list.Add(new GuessJokerNpcPerformAction(ENpcPokerChangeTimingType.DrawCard, CardId, GuessJokerUtils.GetJokerParamConfig(EGuessJokerParamKey.GuessJokerNpcDrawCardWaitTime.ToString())));
		if (flag)
		{
			list.Add(new GuessJokerCallbackWithCompleteAction((Action complete) =>
			{
				gamePlayView.ShowDrawSpecialTip(isShow: false, isGood: false, EGuessJokerPlayerType.Ai, complete);
			}));
		}
		else if (flag2)
		{
			list.Add(new GuessJokerCallbackWithCompleteAction((Action complete) =>
			{
				gamePlayView.ShowDrawSpecialTip(isShow: false, isGood: true, EGuessJokerPlayerType.Ai, complete);
			}));
		}
		list.Add(new GuessJokerCallbackAction(() =>
		{
			GuessJokerGamePlayModel.Instance.UpdateNpcIdleState();
			FinishTask();
		}));
		return list;
	}
}
