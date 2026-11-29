using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PayShopSecondTabItem : UiPanelBase
{
	private class EPayShopSecondTabItemDefine
	{
		public const int Name = 0;

		public const int RedDotActor = 1;

		public const int Toggle = 2;
	}

	protected int TabId;

	protected bool IsSelected;

	protected Action<int>? ToggleFunction;

	protected UUIExtendToggle? Toggle;

	public PayShopSecondTabItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action<EToggleState>(ToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		Toggle = GetExtendToggle(2);
		Toggle.CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
		SetToggleState(bSelected: false);
	}

	protected override void OnBeforeDestroy()
	{
		SetToggleState(bSelected: false);
		((FScriptDelegate)Toggle.CanExecuteChange).Unbind();
	}

	private void ToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			IsSelected = true;
			ToggleFunction?.Invoke(TabId);
		}
	}

	private bool CanExecuteChange()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		EToggleState toggleState = Toggle.GetToggleState();
		if (IsSelected && (int)toggleState == 1)
		{
			return false;
		}
		return true;
	}

	public void SetName(PayShopDefine.EPayShopTabType payShopId, int tabId)
	{
		TabId = tabId;
		PayShopTabData payShopTabDataByPayShopIdAndTabId = PayShopModel.Instance.GetPayShopTabDataByPayShopIdAndTabId(payShopId, tabId);
		GetText(0).SetText((payShopTabDataByPayShopIdAndTabId != null) ? payShopTabDataByPayShopIdAndTabId.Name : "", true);
	}

	public void SetToggleFunction(Action<int> callBack)
	{
		ToggleFunction = callBack;
	}

	public void SetToggleState(bool bSelected)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		IsSelected = bSelected;
		EToggleState val = (EToggleState)(bSelected ? 1 : 0);
		Toggle.SetToggleState(val, false, false, false);
	}
}
