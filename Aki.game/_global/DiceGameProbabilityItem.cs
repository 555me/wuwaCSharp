using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

internal sealed class DiceGameProbabilityItem : DiceGameEntryGrid<DiceGameProbability>
{
	private static class EComponents
	{
		public const int TxtDiceNum = 0;

		public const int SprBar = 1;

		public const int TxtPercentage = 2;

		public const int SprPoint = 3;

		public const int SprPointLight = 4;

		public const int SprLightBar = 5;
	}

	private float MaxWidth;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUISprite sprite = GetSprite(1);
		MaxWidth = ((sprite != null) ? ((UUIItem)sprite).GetWidth() : 0f);
	}

	public override void Refresh(DiceGameProbability data, bool isSelected, int gridIndex)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(0);
		if (text != null)
		{
			text.SetText(data.Point.ToString(), true);
		}
		if (text != null)
		{
			bool highest = data.Highest;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(highest, ref val);
		}
		UUIText text2 = GetText(2);
		if (text2 != null)
		{
			text2.SetText($"{data.Probability * 100.0:0.#}%", true);
		}
		if (text2 != null)
		{
			bool highest2 = data.Highest;
			Nullable val = ((UUIItem)text2).changeColor;
			((UUIItem)text2).SetChangeColor(highest2, ref val);
		}
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(!data.Highest);
		}
		UUISprite? sprite2 = GetSprite(4);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(data.Highest);
		}
		UUISprite sprite3 = GetSprite(1);
		UUISprite sprite4 = GetSprite(5);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetUIActive(!data.Highest);
		}
		if (sprite4 != null)
		{
			((UUIItem)sprite4).SetUIActive(data.Highest);
		}
		float width = MaxWidth * (float)data.BarRatio;
		UUISprite val2 = (data.Highest ? sprite4 : sprite3);
		if (val2 != null)
		{
			((UUIItem)val2).SetWidth(width);
		}
	}
}
