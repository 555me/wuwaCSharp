using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WeekCardCostGrid : GridProxyAbstract<IWeekCostData>
{
	private class EComponent
	{
		public const int TipsText = 0;

		public const int CostText = 1;

		public const int CostIcon = 2;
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

	public void Refresh(IWeekCostData costData)
	{
		UUIText text = GetText(0);
		((UUIItem)text).SetUIActive(!string.IsNullOrEmpty(costData.Tips));
		if (!string.IsNullOrEmpty(costData.Tips))
		{
			LguiUtil.Instance.SetLocalTextNew(text, costData.Tips);
		}
		GetText(1).SetText(costData.Count.ToString(), true);
		SetItemIcon(GetTexture(2), costData.ItemId);
	}

	public override void Refresh(IWeekCostData? data, bool isSelected, int gridIndex)
	{
		if (data != null)
		{
			Refresh(data);
		}
	}
}
