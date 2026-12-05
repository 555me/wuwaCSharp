using System;

public class EffectiveGachaButtonInfo
{
	public int Times;

	public int Consume;

	public bool IsDiscount;

	public int? OriginConsume;

	public string? TagCustomText;

	public GachaTagInfo? GetCustomTag()
	{
		if (!string.IsNullOrEmpty(TagCustomText))
		{
			return new GachaTagInfo(EGachaTagKind.Custom, TagCustomText);
		}
		return null;
	}

	public GachaTagInfo? GetDiscountTag()
	{
		if (Consume == 0)
		{
			return new GachaTagInfo(EGachaTagKind.Free);
		}
		if (IsDiscount && OriginConsume.HasValue && OriginConsume.Value > 0)
		{
			int value = (int)Math.Floor((double)((OriginConsume.Value - Consume) * 100) / (double)OriginConsume.Value);
			return new GachaTagInfo(EGachaTagKind.Discount, null, value);
		}
		return null;
	}

	public static EffectiveGachaButtonInfo MakeDiscount(int times, int consume, int originConsume, string? tagCustomText)
	{
		return new EffectiveGachaButtonInfo
		{
			Times = times,
			Consume = consume,
			IsDiscount = true,
			OriginConsume = originConsume,
			TagCustomText = tagCustomText
		};
	}

	public static EffectiveGachaButtonInfo MakePlain(int times, int consume, string? tagCustomText)
	{
		return new EffectiveGachaButtonInfo
		{
			Times = times,
			Consume = consume,
			TagCustomText = tagCustomText
		};
	}
}
