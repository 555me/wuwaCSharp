using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class SmallItemGridEmptySlotComponent : SmallItemGridVisibleComponent
{
	private enum EChildType
	{
		AddButton
	}

	private Action? OnClickedCallback;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		index = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(index);
		CollectionsMarshal.SetCount(list2, index);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedEmptySlotButton));
		BtnBindInfo = list2;
	}

	protected override string? GetResourceId()
	{
		return "UiItem_ItemBStateAdd";
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Bottom;
	}

	protected override void OnDeactivate()
	{
		OnClickedCallback = null;
	}

	public void BindEmptySlotButtonCallback(Action onClickedEmptySlotButton)
	{
		OnClickedCallback = onClickedEmptySlotButton;
	}

	public void UnBindEmptySlotButtonCallback()
	{
		OnClickedCallback = null;
	}

	private void OnClickedEmptySlotButton()
	{
		if (OnClickedCallback != null)
		{
			OnClickedCallback();
		}
	}
}
