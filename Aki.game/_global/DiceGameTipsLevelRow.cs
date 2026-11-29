using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

internal sealed class DiceGameTipsLevelRow : DiceGameEntryGrid<DiceGameTipsLevelRowData>
{
	private static class EComponents
	{
		public const int TxtBondsName = 0;

		public const int TxtBondNun = 1;

		public const int TxtSkill = 2;

		public const int PnlBonds = 3;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(DiceGameTipsLevelRowData data, bool isSelected, int gridIndex)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(!string.IsNullOrEmpty(data.Title));
		}
		FColor color = FColor.FromHex(data.TitleColorHex);
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(data.Title, true);
		}
		if (text != null)
		{
			((UUIItem)text).SetColor(color);
		}
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(!string.IsNullOrEmpty(data.State));
		}
		if (text2 != null)
		{
			text2.SetText(data.State, true);
		}
		if (text2 != null)
		{
			((UUIItem)text2).SetColor(color);
		}
		UUIText? text3 = GetText(2);
		if (text3 != null)
		{
			text3.SetText(data.Description, true);
		}
		if (text3 != null)
		{
			((UUIItem)text3).SetColor(FColor.FromHex(data.DescriptionColorHex));
		}
	}
}
