using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolScheduleTabItem : GridProxyAbstract<SolarSchoolScheduleTabItemData>
{
	private static class EComponents
	{
		public const int Toggle = 0;

		public const int Icon = 1;

		public const int NormalPanel = 2;

		public const int SpecialPanel = 3;
	}

	private SolarSchoolScheduleTabItemData? Data;

	public Action<SolarSchoolScheduleTabItemData>? ClickCallback { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleStateChanged));
		BtnBindInfo = list2;
	}

	public override void Refresh(SolarSchoolScheduleTabItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		TrySetSpriteByPath(data.IconPath, GetSprite(1), setSize: false);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(!data.IsSpecialCategory);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(data.IsSpecialCategory);
		}
		SetSelectedState(isSelected);
	}

	public override void Clear()
	{
		Data = null;
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelectedState(selected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelectedState(selected: false);
	}

	public UUIItem? GetGuideToggleItem()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)extendToggle).GetRootComponent();
	}

	private void OnToggleStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && Data != null)
		{
			ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: false);
			ClickCallback?.Invoke(Data);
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
