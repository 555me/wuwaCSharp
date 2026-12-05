using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Dango.DangoLogic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RacingBetsDangoBroadcastItem : UiPanelBase
{
	private class EComponent
	{
		public const int RootItem = 0;

		public const int Text = 1;

		public const int DangoIconTexture = 2;

		public const int PosItem = 3;
	}

	private float BroadcastInterval;

	private float ScrollDuration;

	private float CurBroadcastTime;

	private bool IsShowBroadcast;

	private RacingBetsLegMatchData? LegMatchData;

	private LevelSequencePlayer? SequencePlayer;

	private bool IsPlayingHide;

	private bool HasTriggeredHideThisRound;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
		SequencePlayer.BindSequenceCloseEvent(OnSequenceFinish);
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	private void OnSequenceFinish(string sequenceName)
	{
		if (sequenceName == "TipsHide" && IsPlayingHide)
		{
			GetItem(0).SetUIActive(false);
			IsPlayingHide = false;
		}
	}

	public void Init(RacingBetsLegMatchData legMatchData)
	{
		LegMatchData = legMatchData;
	}

	public void OnTick(float deltaTime)
	{
		if (IsShowBroadcast)
		{
			MoveLeft(deltaTime);
			CurBroadcastTime += deltaTime;
			if (CurBroadcastTime > ScrollDuration && !HasTriggeredHideThisRound)
			{
				HasTriggeredHideThisRound = true;
				IsPlayingHide = true;
				SequencePlayer?.PlaySequencePurely("TipsHide");
			}
			if (CurBroadcastTime > BroadcastInterval)
			{
				CurBroadcastTime = 0f;
				IsShowBroadcast = false;
			}
		}
		else
		{
			InitBroadcast();
		}
	}

	private void MoveLeft(float delta)
	{
		UUIItem? item = GetItem(3);
		item.SetAnchorOffsetX(item.GetAnchorOffsetX() - delta * 0.2f);
	}

	private void InitBroadcast()
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		IsShowBroadcast = true;
		IsPlayingHide = false;
		HasTriggeredHideThisRound = false;
		UUIText text = GetText(1);
		UUIItem? item = GetItem(3);
		UUITexture texture = GetTexture(2);
		float ruleRate = RacingBetsConfig.Instance.GetRuleRate();
		if (Random.Shared.NextDouble() < (double)ruleRate)
		{
			string randomRuleText = LegMatchData.GetRandomRuleText();
			text.ShowTextNew(randomRuleText);
			((UUIItem)texture).SetUIActive(false);
		}
		else
		{
			(string, int) dangoBroadcastText = LegMatchData.GetDangoBroadcastText();
			text.ShowTextNew(dangoBroadcastText.Item1);
			Nullable dangoById = DangoConfig.Instance.GetDangoById(dangoBroadcastText.Item2);
			Dango value = dangoById.Value;
			SetTextureShowUntilLoaded(value.Icon, texture);
			((UUIItem)texture).SetUIActive(true);
		}
		GetItem(0).SetUIActive(true);
		SequencePlayer?.PlaySequencePurely("TipsShow");
		float width = GetItem(0).Width;
		item.SetAnchorOffsetX(width);
		float x = text.GetTextRenderSize().X;
		x += ((UUIItem)texture).Width;
		ScrollDuration = (width + x) / 0.2f;
		BroadcastInterval = ScrollDuration + 5000f;
	}
}
