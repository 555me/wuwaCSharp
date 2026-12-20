using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

internal sealed class DiceGameRankEffectItem : DiceGameEntryGrid<DiceGameRankEffectData>
{
	private class EComponents
	{
		public const int IconSprite = 0;

		public const int DescriptionText = 1;

		public const int LockedSprite = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(DiceGameRankEffectData data, bool isSelected, int gridIndex)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(data.Text, true);
		}
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(data.Reached);
		}
		UUISprite? sprite2 = GetSprite(2);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(!data.Reached);
		}
	}
}
