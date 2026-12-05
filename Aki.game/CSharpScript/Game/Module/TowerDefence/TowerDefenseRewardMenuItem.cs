using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseRewardMenuItem : GridProxyAbstract<TowerDefenseRewardMenuItemData>
{
	private class EMenuComponent
	{
		public const int Toggle = 0;

		public const int Text = 1;

		public const int RedDotItem = 2;
	}

	public Action<int>? OnClick;

	private TowerDefenseRewardMenuItemData? Data;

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
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	public override void Refresh(TowerDefenseRewardMenuItemData data, bool isSelected, int gridIndex)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		GetText(1).SetText(data.Page.TabName ?? "", true);
		GetExtendToggle(0).SetToggleState((EToggleState)(data.IsSelected ? 1 : 0), false, false, false);
		GetItem(2).SetUIActive(data.HasRedDot);
	}

	public void SetSelected(bool isSelected)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null)
		{
			Data.IsSelected = isSelected;
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}
	}

	public void SetRedDot(bool hasRedDot)
	{
		if (Data != null)
		{
			Data.HasRedDot = hasRedDot;
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(hasRedDot);
		}
	}

	private void OnClickToggle(EToggleState state)
	{
		if (Data != null)
		{
			OnClick?.Invoke(Data.Index);
		}
	}
}
