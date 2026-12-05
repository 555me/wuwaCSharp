using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.View;

internal class TabItem : GridProxyAbstract<int>
{
	private int TabIndex = -1;

	private Action<int>? OnTabClickCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		TabIndex = data;
	}

	private void OnClickToggle(EToggleState _)
	{
		OnTabClickCallBack?.Invoke(TabIndex);
	}

	public void SetTabClickCallback(Action<int> callback)
	{
		OnTabClickCallBack = callback;
	}

	public void SetTabNameKey(string key)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), key);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleSelect(isSelected: false, fireEvent: false);
	}

	public void SetToggleSelect(bool isSelected, bool fireEvent)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isSelected ? 1 : 0), fireEvent, false, false);
		}
	}
}
