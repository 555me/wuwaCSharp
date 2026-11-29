using System;
using System.Collections.Generic;
using Aki.Config;

internal static class DiceGameRankData
{
	private const float UnselectedCardScale = 0.82f;

	internal static float GetFilledSegmentOffset(float segmentWidth)
	{
		return 0f - Math.Max(0f, segmentWidth);
	}

	internal static int GetBufferedShowItemCount(float viewWidth, float itemWidth)
	{
		if (itemWidth <= 1E-08f || viewWidth <= 1E-08f)
		{
			return 1;
		}
		int num = (int)Math.Ceiling(viewWidth / itemWidth);
		return ((num % 2 == 0) ? (num + 1) : num) + 2;
	}

	internal static float GetCardScale(float position, float itemSpacing)
	{
		if (itemSpacing <= 1E-08f)
		{
			return 1f;
		}
		float num = Math.Min(Math.Abs(position) / itemSpacing, 1f);
		return 1f - 0.18f * num;
	}

	internal static void AddEffect(List<DiceGameRankEffectData> rows, string key, int parameter, bool reached)
	{
		if (!string.IsNullOrWhiteSpace(key) && !(key == "0"))
		{
			string text = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew(key, (string)null) ?? string.Empty, new string[1] { parameter.ToString() });
			if (!string.IsNullOrEmpty(text))
			{
				rows.Add(new DiceGameRankEffectData(text, reached));
			}
		}
	}
}
