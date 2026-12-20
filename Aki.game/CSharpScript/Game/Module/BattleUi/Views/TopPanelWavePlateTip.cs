using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class TopPanelWavePlateTip : BattleVisibleChildView
{
	private enum EComponent
	{
		WavePlateCrystalCount,
		WavePlateCount
	}

	private UiBehaviorLevelSequence? UiLevelSequence;

	private bool IsRefresh;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeCreate()
	{
		UiLevelSequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(UiLevelSequence);
	}

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		InitChildType(EBattleUiChild.MiniMap);
		SetVisible(0, bVisible: true);
	}

	protected override void OnShowBattleChildView()
	{
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected Obj, but got Unknown
		if (IsRefresh)
		{
			Log.Instance.Info((ELogModule)99, (ELogAuthor)59, "TopPanelWavePlateTip-OnShow Return", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!PowerModel.Instance.GetCanShowPowerTip())
		{
			Log.Instance.Info((ELogModule)99, (ELogAuthor)59, "TopPanelWavePlateTip-Hide", default(ReadOnlySpan<(string, object)>));
			SetVisible(0, bVisible: false);
			return;
		}
		IsRefresh = true;
		SetVisible(0, bVisible: true);
		PowerData powerDataById = PowerModel.Instance.GetPowerDataById(5);
		PowerData powerDataById2 = PowerModel.Instance.GetPowerDataById(6);
		GetText(1).SetText($"{powerDataById.GetCurrentPower()}/{powerDataById.GetPowerLimit()}", true);
		GetText(0).SetText(powerDataById2.GetCurrentPower().ToString(), true);
		int value = ConfigCommonParamById.GetIntConfig("PowerTipShowTime").Value;
		PowerModel.Instance.SetCanShowPowerTip(state: false);
		Log.Instance.Info((ELogModule)99, (ELogAuthor)59, "TopPanelWavePlateTip-PlaySequence Show", default(ReadOnlySpan<(string, object)>));
		UiLevelSequence.PlaySequence("Show");
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			UiLevelSequence?.PlaySequence("Hide");
			Log.Instance.Info((ELogModule)99, (ELogAuthor)59, "TopPanelWavePlateTip-PlaySequence Hide", default(ReadOnlySpan<(string, object)>));
		}), (float)value, (Stat)null, (string)null, true, 1f);
	}

	protected override void OnHideBattleChildView()
	{
		Log.Instance.Info((ELogModule)99, (ELogAuthor)59, "TopPanelWavePlateTip-OnHide", default(ReadOnlySpan<(string, object)>));
		IsRefresh = false;
	}
}
