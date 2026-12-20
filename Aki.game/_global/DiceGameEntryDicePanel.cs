using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

internal sealed class DiceGameEntryDicePanel : DiceGameEntryGrid<DiceGameEntryDiceData>
{
	private class EComponents
	{
		public const int SprDice = 0;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(DiceGameEntryDiceData data, bool isSelected, int gridIndex)
	{
		UUISprite sprite = GetSprite(0);
		string diceSprite = DiceGamePresentationConfig.GetDiceSprite(data.ConfigId);
		bool flag = sprite != null && !string.IsNullOrEmpty(diceSprite);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(flag);
		}
		if (sprite != null)
		{
			((UUIItem)sprite).SetAlpha(data.IconAlpha);
		}
		if (flag)
		{
			SetSpriteByPath(diceSprite, sprite, setSize: false);
		}
	}
}
