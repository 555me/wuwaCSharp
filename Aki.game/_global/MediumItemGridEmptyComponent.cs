using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class MediumItemGridEmptyComponent : MediumItemGridVisibleComponent
{
	private class EChildType
	{
		public const int BtnRoot = 0;
	}

	public Action? OnClickedCallback;

	private bool IsClickable;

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
		span2[num] = (0, new Action(OnBtnClick));
		BtnBindInfo = list2;
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemBtnEmpty";
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Bottom;
	}

	protected override void OnDeactivate()
	{
		OnClickedCallback = null;
	}

	private void OnBtnClick()
	{
		OnClickedCallback?.Invoke();
	}

	public void SetClickable(bool isClickable)
	{
		IsClickable = isClickable;
		UpdateClickable();
	}

	protected override void OnRefresh(object? data)
	{
		base.OnRefresh(data);
		UpdateClickable();
	}

	private void UpdateClickable()
	{
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(IsClickable);
		}
	}
}
