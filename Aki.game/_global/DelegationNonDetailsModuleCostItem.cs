using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class DelegationNonDetailsModuleCostItem : UiPanelBase
{
	private static class ECostItemDefine
	{
		public const int CostText = 0;

		public const int Icon = 1;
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
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUITexture))
		};
	}

	public void UpdateItem(int id, int count)
	{
		ItemId = id;
		Count = count;
		SetItemIcon(GetTexture(1), id);
		GetText(0).SetText(count.ToString(), true);
		RefreshCountEnableState();
	}

	public void RefreshCountEnableState()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(0);
		bool flag = !IsEnough;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag, ref val);
	}
}
