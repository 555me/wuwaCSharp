using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GuessJokerCoinFlipItem : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int MaskButton = 0;

		public const int CoinTexture = 1;

		public const int ResultText = 2;

		public const int BackCoinTexture = 3;

		public const int FrontCoinTexture = 4;
	}

	private Action? ClickCallback;

	private bool ClickEnable;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUITexture)),
			(4, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnMaskButtonClick)) };
	}

	public void Refresh()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		EGuessJokerPlayerType firstPlayerTurn = GuessJokerGamePlayModel.Instance.FirstPlayerTurn;
		int levelId = GuessJokerGamePlayModel.Instance.GetLevelId();
		Nullable jokerLevelById = GuessJokerConfig.Instance.GetJokerLevelById(levelId);
		if (jokerLevelById.HasValue)
		{
			GuessJokerLevel value = jokerLevelById.Value;
			string coinIconPath = value.CoinIconPath;
			string resourceId = ((WorldLevelModel.Instance.Sex == 1) ? "T_GhostCardFlipCoin_Boy" : "T_GhostCardFlipCoin_Girl");
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
			if (firstPlayerTurn == EGuessJokerPlayerType.Ai)
			{
				SetTextureByPath(coinIconPath, GetTexture(1));
				SetTextureByPath(coinIconPath, GetTexture(4));
				SetTextureByPath(resourcePath, GetTexture(3));
			}
			else
			{
				SetTextureByPath(resourcePath, GetTexture(1));
				SetTextureByPath(resourcePath, GetTexture(4));
				SetTextureByPath(coinIconPath, GetTexture(3));
			}
			string playerNameByType = GuessJokerGamePlayModel.Instance.GetPlayerNameByType(firstPlayerTurn);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "GuessJoker_FirstPlayerText", new _003C_003Ez__ReadOnlySingleElementList<object>(playerNameByType));
		}
	}

	public void SetClickCallback(Action callback)
	{
		ClickCallback = callback;
	}

	public void SetClickEnable(bool enable)
	{
		ClickEnable = enable;
	}

	private void OnMaskButtonClick()
	{
		if (ClickEnable)
		{
			ClickCallback?.Invoke();
		}
	}
}
