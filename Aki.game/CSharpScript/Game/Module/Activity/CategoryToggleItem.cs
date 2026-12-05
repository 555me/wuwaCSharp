using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity;

public class CategoryToggleItem : UiPanelBase
{
	private class EToggleComponents
	{
		public const int Toggle = 0;

		public const int Icon = 1;

		public const int RedDot = 2;
	}

	public Action<EToggleState>? OnToggleClickCallBack { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISprite));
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

	private void ToggleClick(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		OnToggleClickCallBack?.Invoke(state);
	}

	public void SetIcon(string iconPath)
	{
		SetSpriteByPath(iconPath, GetSprite(1), setSize: false);
	}

	public UUIExtendToggle GetTabToggle()
	{
		return GetExtendToggle(0);
	}

	public void SetRedDotState(bool bVisible)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(bVisible);
		}
	}
}
