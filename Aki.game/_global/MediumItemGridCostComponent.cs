using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

public class MediumItemGridCostComponent : MediumItemGridComponent
{
	private class ECostItem
	{
		public const int NumberText = 0;

		public const int IconItem = 1;

		public const int BeforeItem = 2;

		public const int BeforeCostText = 3;

		public const int BeforeCostIconItem = 4;
	}

	private static FColor NotEnoughColor
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			return FColor.FromHex("E2524C");
		}
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemEnergy";
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnRefresh(object? data)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		if (!(data is MediumItemGridCostComponentData mediumItemGridCostComponentData))
		{
			return;
		}
		UUIText text = GetText(0);
		if (mediumItemGridCostComponentData.Text != null)
		{
			text.SetText(mediumItemGridCostComponentData.Text, true);
		}
		else if (mediumItemGridCostComponentData.Cost < 0)
		{
			text.ShowTextNew("TowerCostNotEnough");
		}
		else
		{
			text.SetText(mediumItemGridCostComponentData.Cost.ToString(), true);
		}
		FColor color = ((mediumItemGridCostComponentData.Cost < 0) ? NotEnoughColor : mediumItemGridCostComponentData.Color);
		((UUIItem)text).SetColor(color);
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetColor(color);
		}
		UUIItem item2 = GetItem(2);
		bool flag = mediumItemGridCostComponentData.Text == null && mediumItemGridCostComponentData.Cost < 0;
		if (mediumItemGridCostComponentData.BeforeCost.HasValue && !flag)
		{
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
			FColor color2 = mediumItemGridCostComponentData.BeforeColor ?? mediumItemGridCostComponentData.Color;
			UUIText? text2 = GetText(3);
			if (text2 != null)
			{
				text2.SetText(mediumItemGridCostComponentData.BeforeCost.Value.ToString(), true);
			}
			if (text2 != null)
			{
				((UUIItem)text2).SetColor(color2);
			}
			UUIItem? item3 = GetItem(4);
			if (item3 != null)
			{
				item3.SetColor(color2);
			}
		}
		else if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		SetActive(visibility: true);
	}
}
