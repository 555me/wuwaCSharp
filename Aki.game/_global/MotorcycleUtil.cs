using System;

public static class MotorcycleUtil
{
	private const int HP_LEVEL1 = 100000;

	private const int HP_LEVEL2 = 100000000;

	private const int SECOND_PER_MINUTE = 60;

	private const int SECOND_PER_HOUR = 3600;

	public static string CompactNumberFormat(float num)
	{
		num = (float)Math.Floor(num);
		if (num >= 100000000f)
		{
			float value = (float)Math.Floor(num / 1000000f);
			return $"{value}M";
		}
		if (num >= 100000f)
		{
			float value2 = (float)Math.Floor(num / 1000f);
			return $"{value2}K";
		}
		return num.ToString();
	}

	public static string TimeFormat(float milliseconds)
	{
		float num = milliseconds * 0.001f;
		int num2 = (int)Math.Floor(num / 3600f);
		int num3 = (int)Math.Floor(num % 3600f / 60f);
		int num4 = (int)Math.Floor(num % 60f);
		return $"{num2.ToString().PadLeft(2, '0')}:{num3.ToString().PadLeft(2, '0')}:{num4.ToString().PadLeft(2, '0')}";
	}
}
