using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleFloatTipsView : UiViewBase
{
	private enum EChildType
	{
		TxtTip,
		TxtTime,
		IconItem
	}

	private const int TIMER_INTERVAL = 100;

	private const string COUNTDOWN_TEXT_KEY = "BattleTipCountdown";

	private BattleUiFloatTip? CurTip;

	private int CurSeconds;

	private TimerHandle? Timer;

	public BattleFloatTipsView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		if (Timer == null)
		{
			Timer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnTimerUpdate, 100f, 1f, (Stat)null, (string)null, true);
		}
		BattleUiFloatTipsData floatTipsData = BattleUiModel.Instance.FloatTipsData;
		BattleUiFloatTip battleUiFloatTip = floatTipsData.CurTip;
		if (floatTipsData.CheckIsExpired(battleUiFloatTip))
		{
			battleUiFloatTip = floatTipsData.GetNextFloatTip();
		}
		if (battleUiFloatTip != null)
		{
			CurTip = battleUiFloatTip;
			InitText();
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (Timer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(Timer);
			Timer = null;
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.BattleUiFloatTipUpdate, (Action)OnBattleUiFloatTipUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.BattleUiFloatTipUpdate, (Action)OnBattleUiFloatTipUpdate);
	}

	public void OnTimerUpdate(float _)
	{
		if (CurTip == null || (double)CurTip.EndTime <= Time.Instance.WorldTimeSeconds)
		{
			TryPlayNextTip();
		}
		else if (CurTip.Type == EBattleUiFloatTip.Countdown)
		{
			int num = (int)Math.Max(Math.Ceiling((double)CurTip.CountdownEndTime - Time.Instance.WorldTimeSeconds), 0.0);
			if (num != CurSeconds)
			{
				CurSeconds = num;
				LguiUtil.Instance.SetLocalText(GetText(1), "BattleTipCountdown", new _003C_003Ez__ReadOnlySingleElementList<object>(CurSeconds));
			}
		}
	}

	private void OnBattleUiFloatTipUpdate()
	{
		BattleUiFloatTipsData floatTipsData = BattleUiModel.Instance.FloatTipsData;
		CurTip = floatTipsData.CurTip;
		InitText();
	}

	private void TryPlayNextTip()
	{
		BattleUiFloatTip nextFloatTip = BattleUiModel.Instance.FloatTipsData.GetNextFloatTip();
		if (nextFloatTip == null)
		{
			CloseMe();
			return;
		}
		CurTip = nextFloatTip;
		InitText();
	}

	private void InitText()
	{
		switch (CurTip.Type)
		{
		case EBattleUiFloatTip.Normal:
			LguiUtil.Instance.SetLocalText(GetText(0), CurTip.TextKey);
			GetText(1).SetText("", true);
			GetItem(2).SetUIActive(false);
			break;
		case EBattleUiFloatTip.Countdown:
			CurSeconds = (int)Math.Max(Math.Ceiling((double)CurTip.CountdownEndTime - Time.Instance.WorldTimeSeconds), 0.0);
			LguiUtil.Instance.SetLocalText(GetText(0), CurTip.TextKey);
			LguiUtil.Instance.SetLocalText(GetText(1), "BattleTipCountdown", new _003C_003Ez__ReadOnlySingleElementList<object>(CurSeconds));
			GetItem(2).SetUIActive(true);
			break;
		}
	}
}
