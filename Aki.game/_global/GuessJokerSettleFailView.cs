using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Ui;

public class GuessJokerSettleFailView : GuessJokerSettleViewBase
{
	public GuessJokerSettleFailView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override string GetWinnerName()
	{
		return GuessJokerGamePlayModel.Instance.GetPlayerNameByType(EGuessJokerPlayerType.Ai);
	}

	protected override EPokerStateType GetNpcPokerState()
	{
		return EPokerStateType.Win;
	}

	protected override string GetEmojiTexturePath()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		int levelId = GuessJokerGamePlayModel.Instance.GetLevelId();
		Nullable jokerLevelById = GuessJokerConfig.Instance.GetJokerLevelById(levelId);
		if (!jokerLevelById.HasValue)
		{
			return "";
		}
		int num = ((WorldLevelModel.Instance.Sex == 0) ? 1 : 0);
		GuessJokerLevel value = jokerLevelById.Value;
		string text = value.FailEmojiPath(num);
		if (text == null)
		{
			return "";
		}
		return text;
	}

	protected override string GetDescText()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		int levelId = GuessJokerGamePlayModel.Instance.GetLevelId();
		Nullable jokerLevelById = GuessJokerConfig.Instance.GetJokerLevelById(levelId);
		if (!jokerLevelById.HasValue)
		{
			return "";
		}
		GuessJokerLevel value = jokerLevelById.Value;
		Dictionary<int, string> dictionary = value.FailText();
		int roundNumber = GuessJokerGamePlayModel.Instance.RoundNumber;
		int num = 0;
		string result = "";
		foreach (KeyValuePair<int, string> item in dictionary)
		{
			int key = item.Key;
			string value2 = item.Value;
			if (key >= roundNumber && (num == 0 || key < num))
			{
				num = key;
				result = value2;
			}
		}
		if (num == 0)
		{
			dictionary.TryGetValue(0, out var value3);
			return value3 ?? "";
		}
		return result;
	}

	protected override EUiViewName GetViewName()
	{
		return EUiViewName.GuessJokerSettleFailView;
	}
}
