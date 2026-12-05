using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingRewardMainTabItem : CommonTabItemBase, ITabViewRegister
{
	private class EComponentDefine
	{
		public const int Toggle = 0;

		public const int RedDot = 1;
	}

	public int TabIndex;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		SetRedDotVisible(bVisible: false);
	}

	public void RegisterViewModule(UiTabViewBase tabView)
	{
		tabView.AddUiTabViewBehavior<UiTabSequence>().SetRootItem(tabView);
	}

	public void SetRedDotVisible(bool bVisible)
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(bVisible);
		}
	}

	protected override void OnUpdateTabIcon(string iconPath)
	{
	}

	protected override void OnSetToggleState(EToggleState state, bool bFire)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(state, bFire, false, false);
		}
	}

	protected override UUIExtendToggle GetTabToggle()
	{
		return GetExtendToggle(0);
	}

	protected void OnToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			SelectedCallBack?.Invoke(TabIndex);
		}
	}
}
