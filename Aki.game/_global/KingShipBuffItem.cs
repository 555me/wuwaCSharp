using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class KingShipBuffItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int Button = 0;

		public const int IconSprite = 1;

		public const int TipsItem = 2;

		public const int TipsTitleText = 3;

		public const int TipsDesText = 4;
	}

	private int BuffId;

	private int Rounds;

	private LevelSequencePlayer? LevelSequencePlayer;

	public Action<bool>? OnClickTipsCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickButton)) };
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}

	protected override void OnStart()
	{
		GetItem(2).SetUIActive(false);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent((string name) =>
		{
			if (name == "Close")
			{
				SetUiActive(visibility: false);
			}
		});
	}

	public void RefreshItem()
	{
		Rounds--;
		if (Rounds <= 0)
		{
			LevelSequencePlayer?.StopCurrentSequence();
			LevelSequencePlayer?.PlayOrReplaySequenceByName("Close");
		}
	}

	public void ShowBuffItem(int data, int rounds)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		BuffId = data;
		Rounds = rounds;
		SetUiActive(visibility: true);
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlayOrReplaySequenceByName("Start");
		KingShipBuff kingShipBuff = KingShipConfig.Instance.GetKingShipBuff(data);
		SetSpriteByPath(kingShipBuff.Icon, GetSprite(1), setSize: false);
	}

	private void OnClickButton()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (BuffId != 0)
		{
			GetItem(2).SetUIActive(true);
			OnClickTipsCallBack?.Invoke(obj: true);
			LevelSequencePlayer?.StopCurrentSequence();
			LevelSequencePlayer?.PlayOrReplaySequenceByName("InfoIn");
			KingShipBuff kingShipBuff = KingShipConfig.Instance.GetKingShipBuff(BuffId);
			LguiUtil.Instance.SetLocalTextNew(GetText(4), kingShipBuff.DesText);
			LguiUtil.Instance.SetLocalTextNew(GetText(3), kingShipBuff.NameText);
		}
	}

	public void CloseTipsItem()
	{
		GetItem(2).SetUIActive(false);
		OnClickTipsCallBack?.Invoke(obj: false);
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlayOrReplaySequenceByName("InfoOut");
	}

	public bool GetIsShowingRoundsBuff()
	{
		return Rounds > 0;
	}
}
