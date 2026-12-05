using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.DreamLink;

public class DreamLinkLimitTimeRewardItem : UiPanelBase
{
	private class EComponents
	{
		public const int Button = 0;

		public const int TxtTime = 1;

		public const int RedDot = 2;
	}

	private const int CHECKGAP = 1000;

	private bool LimitTimeRewardOn;

	private string RemainTimeText = "{0}";

	private TimerHandle? RefreshTimeHandle;

	private DreamLinkData Data;

	public DreamLinkLimitTimeRewardItem(DreamLinkData Data)
	{
		this.Data = Data;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedButton));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeHide()
	{
		ClearTimer();
	}

	public void RefreshActive()
	{
		LimitTimeRewardOn = Data.IsLimitTimeRewardOn();
		SetActive(LimitTimeRewardOn);
		if (LimitTimeRewardOn)
		{
			OnRefreshTime(0f);
			RefreshRedDot();
			InitTimer();
		}
		else
		{
			ClearTimer();
		}
	}

	private void RefreshRedDot()
	{
		GetItem(2).SetUIActive(Data.CheckHasLimitTimeReward());
	}

	private void OnRefreshTime(float _)
	{
		long limitTimeEndTime = Data.GetLimitTimeEndTime();
		double serverTime = TimeUtil.Instance.GetServerTime();
		if ((double)limitTimeEndTime - serverTime <= 0.0)
		{
			RefreshActive();
			return;
		}
		string remainTimeText = ActivityModel.Instance.GetRemainTimeText(limitTimeEndTime, RemainTimeText);
		GetText(1).SetText(remainTimeText, true);
	}

	private void InitTimer()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		ClearTimer();
		RefreshTimeHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnRefreshTime, 1000f, 1f, (Stat)null, (string)null, false);
	}

	private void ClearTimer()
	{
		if (RefreshTimeHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(RefreshTimeHandle);
			RefreshTimeHandle = null;
		}
	}

	private void OnClickedButton()
	{
		if (LimitTimeRewardOn)
		{
			Data.SaveFirstCheckRedDotState(4);
			UiManager.Instance.OpenView(EUiViewName.DreamLinkRewardViewLimit);
		}
	}
}
