using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class GuessJokerSkillExecuteTask : GuessJokerTaskBase
{
	private readonly JokerGuessSkillExecAction? Data;

	public int SkillId;

	public EGuessJokerPlayerType PlayerType = EGuessJokerPlayerType.Ai;

	public bool IsUseSkill;

	public GuessJokerSkillExecuteTask(JokerGuessSkillExecAction data)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		SkillId = data.JokerSkillId;
		PlayerType = GuessJokerUtils.ServerPlayerTransToClient(data.Owner);
		IsUseSkill = GuessJokerUtils.ServerUseSkillTransToClient(data.Result);
		FinishTime = 1500f;
	}

	protected override void OnExecute()
	{
		if (Data == null)
		{
			return;
		}
		Log.Instance.Info((ELogModule)322, (ELogAuthor)79, $"技能执行：玩家类型{PlayerType} 技能ID{SkillId} 是否使用{IsUseSkill}", default(ReadOnlySpan<(string, object)>));
		bool isJokerReturnFlagForGuide = false;
		if (Data.PlayerHandCards != null && Data.PlayerHandCards.CardIds != null)
		{
			List<int> list = new List<int>();
			foreach (int cardId in Data.PlayerHandCards.CardIds)
			{
				list.Add(cardId);
			}
			GuessJokerGamePlayModel.Instance?.UpdateCardBelongPlayerType(list.ToArray(), EGuessJokerPlayerType.Me);
			foreach (int cardId2 in Data.PlayerHandCards.CardIds)
			{
				GuessJokerCardData guessJokerCardData = GuessJokerGamePlayModel.Instance?.GetCardDataById(cardId2);
				if (guessJokerCardData != null && guessJokerCardData.Type == EGuessJokerCardType.Joker)
				{
					isJokerReturnFlagForGuide = true;
					break;
				}
			}
		}
		if (Data.AiHandCards != null && Data.AiHandCards.CardIds != null)
		{
			List<int> list2 = new List<int>();
			foreach (int cardId3 in Data.AiHandCards.CardIds)
			{
				list2.Add(cardId3);
			}
			GuessJokerGamePlayModel.Instance?.UpdateCardBelongPlayerType(list2.ToArray(), EGuessJokerPlayerType.Ai);
		}
		if (IsUseSkill)
		{
			DoUseSkill(isJokerReturnFlagForGuide);
		}
		else
		{
			DoNotUseSkill();
		}
	}

	private void DoUseSkill(bool isJokerReturnFlagForGuide)
	{
		GuessJokerGamePlayView guessJokerGamePlayView = GuessJokerGamePlayModel.Instance?.GetGamePlayView();
		if (guessJokerGamePlayView == null)
		{
			return;
		}
		guessJokerGamePlayView.UpdateSkill(PlayerType);
		if (GuessJokerGamePlayModel.Instance.ShouldPlaySkillEffect(SkillId))
		{
			List<GuessJokerPlotAction> list = new List<GuessJokerPlotAction>();
			list.Add(new GuessJokerPlotAction(PlayerType, EGuessJokerPlotTiming.ExecuteSkill, SkillId));
			list.Add(new GuessJokerPlotAction(GuessJokerUtils.GetOtherPlayerType(PlayerType), EGuessJokerPlotTiming.ExecuteSkill, SkillId));
			GuessJokerGamePlayModel.Instance.PushPlotActions(list.ToArray());
			guessJokerGamePlayView.PlaySkillEffect(SkillId, () =>
			{
				if (isJokerReturnFlagForGuide)
				{
					EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "GuessJokerJokerReturn");
				}
				FinishTask();
			});
		}
		else
		{
			if (isJokerReturnFlagForGuide)
			{
				EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "GuessJokerJokerReturn");
			}
			FinishTask();
		}
	}

	private void DoNotUseSkill()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (GuessJokerGamePlayModel.Instance.ShowPlayGiveUpSkillTip(SkillId))
		{
			Nullable jokerSkill = GuessJokerConfig.Instance.GetJokerSkill(SkillId);
			object obj;
			if (!jokerSkill.HasValue)
			{
				obj = null;
			}
			else
			{
				JokerSkill valueOrDefault = jokerSkill.GetValueOrDefault();
				obj = valueOrDefault.SkillName;
			}
			string text = (string)obj;
			if (text != null)
			{
				string text2 = ConfigMultiTextLang.GetLocalTextNew(text, (string)null) ?? text;
				GuessJokerController.Instance.OpenGuessJokerFloatTipsView("GuessJoker_NotUseSkill", new string[1] { text2 });
			}
		}
		FinishTask();
	}
}
