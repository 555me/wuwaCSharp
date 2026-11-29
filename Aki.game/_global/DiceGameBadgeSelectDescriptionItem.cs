using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

internal sealed class DiceGameBadgeSelectDescriptionItem : DiceGameEntryGrid<DiceGameBadgeSelectDescriptionData>
{
	private class EComponents
	{
		public const int SprPoint = 0;

		public const int TxtLevel = 1;

		public const int TxtDescribe = 2;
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
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(DiceGameBadgeSelectDescriptionData data, bool isSelected, int gridIndex)
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(data.Title, true);
		}
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			text2.SetText(data.Description, true);
		}
	}

	public override void Clear()
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(string.Empty, true);
		}
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			text2.SetText(string.Empty, true);
		}
	}
}
