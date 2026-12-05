using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlHandBookTabItem : UiPanelBase
{
	private enum ETabItemComponent
	{
		RedDotItem,
		TogItem
	}

	private int TabIndex;

	public Action<int, UUIExtendToggle>? OnClickToggleBack;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	public void SetRedDotVisible(bool visible)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
	}

	public void RefreshTabIndex(int index)
	{
		TabIndex = index;
	}

	public void SetToggleState(EToggleState state, bool bFire)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce(state, bFire, false, false);
		}
	}

	private void OnToggleClick(EToggleState state)
	{
		OnClickToggleBack?.Invoke(TabIndex, GetExtendToggle(1));
	}
}
