using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity;

public class GuQinActivityMainViewToggleItem : UiPanelBase
{
	private class EComponent
	{
		public const int PnlNotSelect = 0;

		public const int PnlNotSelectUnlock = 1;

		public const int PnlNotSelectLock = 2;

		public const int PnlNotSelectCompleted = 3;

		public const int TextNotSelectName = 4;

		public const int PnlSelect = 5;

		public const int TextSelectName = 6;

		public const int PnlSelectCompleted = 7;

		public const int Toggle = 8;

		public const int SelectRedDot = 9;

		public const int NotSelectRedDot = 10;
	}

	public GuQinActivityTabData Data;

	public Action<GuQinActivityMainViewToggleItem, GuQinActivityTabData> SelectCallback;

	public Action? FocusBackCallback;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(8).bLockStateOnSelect = true;
		GetExtendToggle(8).CanExecuteChange.Bind((Func<bool>)CanExecuteCallback);
		SetToggleState((EToggleState)0, fireEvent: true);
	}

	private bool CanExecuteCallback()
	{
		if (Data.GetStatus() == EGuQinActivityTabStatus.Lock)
		{
			ScrollingTipsController.Instance.ShowTipsByText(Data.GetLockTip());
			FocusBackCallback?.Invoke();
			return false;
		}
		return true;
	}

	private void OnToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		bool flag = (int)state == 1;
		if (flag)
		{
			SelectCallback(this, Data);
		}
		RefreshDisplay(flag);
	}

	public void RefreshDisplay(bool isSelected)
	{
		EGuQinActivityTabStatus status = Data.GetStatus();
		bool flag = status == EGuQinActivityTabStatus.Progressing;
		bool flag2 = status == EGuQinActivityTabStatus.Lock;
		bool flag3 = status == EGuQinActivityTabStatus.Completed;
		GetItem(0).SetUIActive(!isSelected);
		GetItem(1).SetUIActive(!isSelected & flag);
		GetItem(2).SetUIActive(!isSelected & flag2);
		GetItem(3).SetUIActive(!isSelected & flag3);
		GetItem(5).SetUIActive(isSelected);
		GetItem(7).SetUIActive(isSelected & flag3);
		((UUIItem)GetText(6)).SetUIActive(isSelected);
		((UUIItem)GetText(4)).SetUIActive(!isSelected);
		GetItem(9).SetUIActive(Data.GetIsRedDot());
		GetItem(10).SetUIActive(Data.GetIsRedDot());
	}

	public void SetToggleState(EToggleState state, bool fireEvent)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(8).SetToggleStateForce(state, fireEvent, false, false);
	}

	public void Refresh(GuQinActivityTabData data)
	{
		Data = data;
	}

	public void RefreshRedDot()
	{
		GetItem(9).SetUIActive(Data.GetIsRedDot());
		GetItem(10).SetUIActive(Data.GetIsRedDot());
	}
}
