using System;

public static class RoleTowerTimeUtil
{
	public static string Format(long ms)
	{
		if (ms <= 0)
		{
			return "00:00:00";
		}
		return FormatCore(ms);
	}

	public static string FormatZero(long ms)
	{
		return FormatCore((ms > 0) ? ms : 0);
	}

	private static string FormatCore(long ms)
	{
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(ms, 0L);
		int value = (int)timeSpan.TotalMinutes;
		int value2 = timeSpan.Milliseconds / 10;
		return $"{value:D2}:{timeSpan.Seconds:D2}:{value2:D2}";
	}

	public static string FormatHud(long ms)
	{
		if (ms <= 0)
		{
			return "00:00:00";
		}
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(ms, 0L);
		int value = (int)timeSpan.TotalMinutes;
		int value2 = timeSpan.Milliseconds / 10;
		return $"{value:D2}:{timeSpan.Seconds:D2}:{value2:D2}";
	}

	public static string FormatHudZero(long ms)
	{
		TimeSpan timeSpan = TimeSpan.FromMilliseconds((ms > 0) ? ms : 0, 0L);
		int value = (int)timeSpan.TotalMinutes;
		int value2 = timeSpan.Milliseconds / 10;
		return $"{value:D2}:{timeSpan.Seconds:D2}:{value2:D2}";
	}

	public static string FormatDelta(long ms)
	{
		return ((ms >= 0) ? "+" : "-") + FormatCore(Math.Abs(ms));
	}

	public static string FormatDeltaHud(long ms)
	{
		string value = ((ms >= 0) ? "+" : "-");
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(Math.Abs(ms), 0L);
		int value2 = (int)timeSpan.TotalMinutes;
		int value3 = timeSpan.Milliseconds / 10;
		return $"{value}{value2:D2}:{timeSpan.Seconds:D2}:{value3:D2}";
	}
}
