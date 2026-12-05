using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class CommonCostItem : UiPanelBase
{
	private enum ECommonCostItemDefine
	{
		Tips,
		CostText,
		Icon
	}

	private int ItemId;

	private int Count;

	public bool IsEnough
	{
		get
		{
			if (ItemId == 0)
			{
				return false;
			}
			return InventoryModel.Instance.GetItemCountByConfigId(ItemId) >= Count;
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public void UpdateItem(int id, int count)
	{
		ItemId = id;
		Count = count;
		SetItemIcon(GetTexture(2), id);
		GetText(1).SetText(count.ToString(), true);
	}

	public void RefreshCountEnableState()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(1);
		bool flag = !IsEnough;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag, ref val);
	}
}
