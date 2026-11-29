using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WheelTowerBossHandBookModeItem : GridProxyAbstract<bool>
{
	private bool IsEndless;

	public Action<bool, UUIExtendToggle, bool>? OnClickToggleBack { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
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
		span2[num] = (0, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	public override void Refresh(bool isEndless, bool isSelected, int gridIndex)
	{
		IsEndless = isEndless;
		string textStringId = (isEndless ? "WheelTowerModeTitle_Endless" : "WheelTowerModeTitle_Normal");
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		InvokeToggleClick(fireEvent);
	}

	private void OnToggleClick(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		InvokeToggleClick((int)state == 1);
	}

	private void InvokeToggleClick(bool fireEvent)
	{
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			OnClickToggleBack?.Invoke(IsEndless, extendToggle, fireEvent);
		}
	}
}
