using System;

public class PinballBattleDamageNumFormatRule : IDamageNumFormatRule
{
	public string FormatNumber(float num)
	{
		if (num >= 1000000f)
		{
			double value = Math.Floor(num / 1000000f);
			return $"{value}M";
		}
		if (num >= 1000f)
		{
			double value2 = Math.Floor(num / 1000f);
			return $"{value2}K";
		}
		return num.ToString();
	}
}
