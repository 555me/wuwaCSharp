using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RacingBets;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RacingBetsDangoDiceItem : GridProxyAbstract<DangoIdToDiceNum>
{
	private enum EComponent
	{
		DiceTexture,
		DiceNumTexture,
		DangoBgTexture,
		DangoTexture,
		ArrowItem
	}

	private DangoIdToDiceNum DiceInfo;

	public UiBehaviorLevelSequence? UiLevelSequence;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIItem))
		};
	}

	protected override void OnBeforeCreateImplement()
	{
		UiLevelSequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(UiLevelSequence);
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add<int>(EEventName.OnRacingBetsDangoRoundStart, OnRacingBetsDangoRoundStart);
		EventSystem.Instance.Add<int, IReadOnlyList<DangoIdToDiceNum>, CustomPromise>(EEventName.OnRacingBetsDangoOrderRefresh, OnRacingBetsDangoOrderRefresh);
	}

	public override void Refresh(DangoIdToDiceNum diceInfo, bool isSelected, int gridIndex)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		DiceInfo = diceInfo;
		DangoData dangoData = DangoManager.Instance.GetDangoData(diceInfo.DangoId);
		Dango value = dangoData.DangoConfig.Value;
		SetTextureShowUntilLoaded(value.IconSmall, GetTexture(3));
		RacingBetsDungeonDangoInfo dungeonDangoInfo = RacingBetsModel.Instance.GetDungeonDangoInfo(diceInfo.DangoId);
		if (dungeonDangoInfo != null)
		{
			string diceIcon = dungeonDangoInfo.GetDiceIcon(diceInfo.Num);
			Nullable diceConfig = dungeonDangoInfo.GetDiceConfig();
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			SetTextureShowUntilLoaded(diceIcon, GetTexture(1));
			if (diceConfig.HasValue)
			{
				Dice value2 = diceConfig.Value;
				SetTextureShowUntilLoaded(value2.DiceBackgroundIcon, GetTexture(0));
			}
		}
	}

	protected override void OnAfterHide()
	{
		EventSystem.Instance.Remove(EEventName.OnRacingBetsDangoRoundStart, (Delegate)new Action<int>(OnRacingBetsDangoRoundStart));
		EventSystem.Instance.Remove<int, IReadOnlyList<DangoIdToDiceNum>, CustomPromise>(EEventName.OnRacingBetsDangoOrderRefresh, OnRacingBetsDangoOrderRefresh);
	}

	private void OnRacingBetsDangoRoundStart(int dangoId)
	{
		if (DiceInfo.DangoId == dangoId)
		{
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UiLevelSequence?.PlaySequence("Select");
		}
		else
		{
			UUIItem? item2 = GetItem(4);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			UiLevelSequence?.StopPrevSequence(needEvent: false, toLastFrame: true);
		}
	}

	private void OnRacingBetsDangoOrderRefresh(int _1, IReadOnlyList<DangoIdToDiceNum> _2, CustomPromise _3)
	{
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UiLevelSequence?.StopPrevSequence(needEvent: false, toLastFrame: true);
	}
}
