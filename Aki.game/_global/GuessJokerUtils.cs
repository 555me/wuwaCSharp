using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;

public class GuessJokerUtils
{
	public static EGuessJokerPlayerType ServerPlayerTransToClient(JokerGuessActor playerType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)playerType != 0)
		{
			return EGuessJokerPlayerType.Ai;
		}
		return EGuessJokerPlayerType.Me;
	}

	public static bool ServerUseSkillTransToClient(JokerGuessSkillOp useSkill)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		return (int)useSkill == 0;
	}

	public static void LogCardsGlobalIndex(GuessJokerCardItem[] cardItems, string logType = "")
	{
		List<int> list = new List<int>();
		for (int i = 0; i < cardItems.Length; i++)
		{
			list.Add(cardItems[i].GetGlobalIndex());
		}
		Log.Instance.Info((ELogModule)325, (ELogAuthor)79, $"{logType}: cards index", new ReadOnlySpan<(string, object)>(("globalIndexList", (object)string.Join(",", list))));
	}

	public static void LogCardsIdList(GuessJokerCardItem[] cardItems, string logType = "")
	{
		List<int> list = new List<int>();
		for (int i = 0; i < cardItems.Length; i++)
		{
			list.Add(cardItems[i].Data.Id);
		}
		Log.Instance.Info((ELogModule)325, (ELogAuthor)79, $"{logType}: cards ids", new ReadOnlySpan<(string, object)>(("idList", (object)string.Join(",", list))));
	}

	public static ICardLayoutInfo[] CalculateCardLayoutInfo(int cardCount, ECardPositionType postionType)
	{
		ICardPositionConfig cardPositionConfig = GuessJokerDefine.GetCardPositionConfig(postionType);
		float spacing = cardPositionConfig.Spacing;
		float num = cardPositionConfig.Size ?? 1f;
		float alpha = cardPositionConfig.Alpha ?? 1f;
		float height = UiLayer.Instance.UiRootItem.GetHeight();
		float y = cardPositionConfig.PositionRate * height / 100f;
		List<CardLayoutInfo> list = new List<CardLayoutInfo>();
		List<float> list2 = new List<float>();
		List<float> list3 = new List<float>();
		float num2 = 0f;
		for (int i = 0; i < cardCount; i++)
		{
			float num3 = GuessJokerDefine.CalculateCardScaleByIndex(i, cardCount);
			float num4 = num * num3;
			list2.Add(num4);
			float item = GuessJokerDefine.CalculateCardRotation(i, cardCount);
			list3.Add(item);
			float num5 = 240f * num4;
			num2 = ((i != 0) ? (num2 + (spacing + num5)) : (num2 + num5));
		}
		float num6 = (0f - num2) / 2f;
		for (int j = 0; j < cardCount; j++)
		{
			float num7 = 240f * list2[j];
			num6 = ((j != 0) ? (num6 + (spacing + num7 / 2f)) : (num6 + num7 / 2f));
			list.Add(new CardLayoutInfo
			{
				X = num6,
				Y = y,
				Scale = list2[j],
				Rotation = list3[j],
				Alpha = alpha
			});
			num6 += num7 / 2f;
		}
		return list.ToArray();
	}

	public static Nullable GetPlotConfig(EGuessJokerPlayerType playerType, EGuessJokerPlotTiming timing, int? extraParam = null)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		Nullable jokerAiPlotConfig = GuessJokerConfig.Instance.GetJokerAiPlotConfig(playerType, timing, extraParam.GetValueOrDefault());
		if (!jokerAiPlotConfig.HasValue)
		{
			return null;
		}
		GuessJokerAIPlotConfig value = jokerAiPlotConfig.Value;
		int[] plotIdListArray = value.GetPlotIdListArray();
		List<int> list = new List<int>();
		int[] array = plotIdListArray;
		foreach (int item in array)
		{
			list.Add(item);
		}
		if (list.Count == 0)
		{
			return null;
		}
		value = jokerAiPlotConfig.Value;
		int id = value.Id;
		int? lastUsedPlotId = GuessJokerGamePlayModel.Instance.GetLastUsedPlotId(id);
		List<int> list2 = list;
		if (lastUsedPlotId.HasValue && list.Count > 1)
		{
			List<int> list3 = new List<int>();
			for (int j = 0; j < list.Count; j++)
			{
				int num = list[j];
				if (num != lastUsedPlotId.Value)
				{
					list3.Add(num);
				}
			}
			list2 = list3;
		}
		if (list2.Count == 0)
		{
			list2 = list;
		}
		int index = new Random().Next(list2.Count);
		int plotId = list2[index];
		return GuessJokerConfig.Instance.GetJokerPlotConfig(plotId);
	}

	public static EPokerStateType CalculateNpcState(ENpcPokerChangeTimingType changeTiming, int relatedCardId = 0)
	{
		GuessJokerGamePlayModel instance = GuessJokerGamePlayModel.Instance;
		if (instance == null)
		{
			return EPokerStateType.Idel;
		}
		List<GuessJokerCardData> handCardsByPlayer = instance.GetHandCardsByPlayer(EGuessJokerPlayerType.Ai);
		int count = handCardsByPlayer.Count;
		int count2 = instance.GetHandCardsByPlayer(EGuessJokerPlayerType.Me).Count;
		bool flag = false;
		for (int i = 0; i < handCardsByPlayer.Count; i++)
		{
			if (handCardsByPlayer[i].Type == EGuessJokerCardType.Joker)
			{
				flag = true;
				break;
			}
		}
		bool flag2 = false;
		GuessJokerCardData guessJokerCardData = null;
		if (relatedCardId > 0)
		{
			guessJokerCardData = instance.GetCardDataById(relatedCardId);
			if (guessJokerCardData != null)
			{
				flag2 = guessJokerCardData.Type == EGuessJokerCardType.Joker;
			}
		}
		EPokerStateType ePokerStateType = EPokerStateType.Idel;
		switch (changeTiming)
		{
		case ENpcPokerChangeTimingType.BeChooseCard:
			if (count > GetJokerParamConfig(EGuessJokerParamKey.GuessJokerBeChooseAiCardCount.ToString()))
			{
				return EPokerStateType.BeChosenCardWeak;
			}
			return EPokerStateType.BeChosenCardStrong;
		case ENpcPokerChangeTimingType.BeDrawCard:
			if (count == 0)
			{
				return EPokerStateType.BeDrawnCardHappy;
			}
			if (flag2)
			{
				return EPokerStateType.BeDrawnCardHappy;
			}
			if (count <= GetJokerParamConfig(EGuessJokerParamKey.GuessJokerBeDrawAiCardCount.ToString()))
			{
				if (flag)
				{
					return EPokerStateType.BeDrawnCardSad;
				}
				return EPokerStateType.Idel;
			}
			return EPokerStateType.Idel;
		case ENpcPokerChangeTimingType.ChooseCard:
			if (count > GetJokerParamConfig(EGuessJokerParamKey.GuessJokerDrawAiCardCount.ToString()))
			{
				return EPokerStateType.DrawCardNormal;
			}
			return EPokerStateType.DrawCardThinking;
		case ENpcPokerChangeTimingType.DrawCard:
			if (count2 == 0)
			{
				return EPokerStateType.GetCardSad;
			}
			if (flag2)
			{
				return EPokerStateType.GetCardSad;
			}
			if (count2 <= GetJokerParamConfig(EGuessJokerParamKey.GuessJokerDrawAiCardCount.ToString()))
			{
				return EPokerStateType.GetCardHappy;
			}
			return EPokerStateType.Idel;
		default:
			return EPokerStateType.Idel;
		}
	}

	public static EGuessJokerPlotTiming GetPlayerGetCardState(int relatedCardId)
	{
		GuessJokerGamePlayModel instance = GuessJokerGamePlayModel.Instance;
		if (instance == null)
		{
			return EGuessJokerPlotTiming.GetCardNormal;
		}
		int count = instance.GetHandCardsByPlayer(EGuessJokerPlayerType.Me).Count;
		int count2 = instance.GetHandCardsByPlayer(EGuessJokerPlayerType.Ai).Count;
		bool flag = false;
		GuessJokerCardData guessJokerCardData = null;
		if (relatedCardId > 0)
		{
			guessJokerCardData = instance.GetCardDataById(relatedCardId);
			if (guessJokerCardData != null)
			{
				flag = guessJokerCardData.Type == EGuessJokerCardType.Joker;
			}
		}
		if (count2 == 0)
		{
			return EGuessJokerPlotTiming.GetCardSad;
		}
		if (flag)
		{
			return EGuessJokerPlotTiming.GetCardSad;
		}
		if (count <= GetJokerParamConfig(EGuessJokerParamKey.GuessJokerBeDrawPlayerCardCount.ToString()))
		{
			return EGuessJokerPlotTiming.GetCardHappy;
		}
		return EGuessJokerPlotTiming.GetCardNormal;
	}

	public static EGuessJokerPlayerType GetOtherPlayerType(EGuessJokerPlayerType playerType)
	{
		if (playerType != EGuessJokerPlayerType.Ai)
		{
			return EGuessJokerPlayerType.Ai;
		}
		return EGuessJokerPlayerType.Me;
	}

	public static string? GetCameraNameByCameraId(int cameraId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable uiCameraMappingConfigById = UiCameraConfig.Instance.GetUiCameraMappingConfigById(cameraId);
		if (!uiCameraMappingConfigById.HasValue)
		{
			return null;
		}
		UiCameraMapping value = uiCameraMappingConfigById.Value;
		return value.ViewName;
	}

	public static string? GetCameraSettingNameByCameraId(int cameraId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable uiCameraMappingConfigById = UiCameraConfig.Instance.GetUiCameraMappingConfigById(cameraId);
		if (!uiCameraMappingConfigById.HasValue)
		{
			return null;
		}
		UiCameraMapping value = uiCameraMappingConfigById.Value;
		return value.DefaultUiCameraSettingsName;
	}

	public static int GetJokerParamConfig(string key)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable jokerParam = GuessJokerConfig.Instance.GetJokerParam(key);
		if (!jokerParam.HasValue)
		{
			return 0;
		}
		GuessJokerParam value = jokerParam.Value;
		return value.Value;
	}
}
