using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class TeamTabItem : GridProxyAbstract<string>
{
	private Action<int>? ToggleClickCallback;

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
		span2[num] = (0, new Action<EToggleState>(ToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	public override void Refresh(string data, bool isSelected, int gridIndex)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.ShowTextNew(data);
		}
		SetSelectedState(isSelected);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelectedState(selected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelectedState(selected: false);
	}

	public void SetToggleClickCallback(Action<int> callback)
	{
		ToggleClickCallback = callback;
	}

	private void ToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ToggleClickCallback?.Invoke(GridIndex);
		}
	}

	private void SetSelectedState(bool selected)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(selected ? 1 : 0), false, false, false);
		}
	}
}
