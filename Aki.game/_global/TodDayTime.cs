using System;

public class TodDayTime : IStaticVariableResetter
{
	private double SecondInternal;

	private static double RateInternal;

	private static double Rate
	{
		get
		{
			if (RateInternal == 0.0)
			{
				RateInternal = TimeOfDayConfig.Instance.GetRate();
			}
			return RateInternal;
		}
	}

	public double Second
	{
		get
		{
			return SecondInternal;
		}
		set
		{
			SecondInternal = ConvertToOneDaySecond(value);
		}
	}

	public ETodDayState DayState => TimeOfDayConfig.Instance.GetDayStateByGameTimeMinute(Minute);

	public double Hour => Minute / 60.0;

	public double Minute => Second / 60.0;

	public string HourMinuteString => ConvertToHourMinuteString(Second);

	static TodDayTime()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		RateInternal = 0.0;
	}

	public static void ResetStaticDefaultValue()
	{
		RateInternal = 0.0;
	}

	public static double ConvertFromRealTimeSecond(double realTimeSecond)
	{
		if (Rate == 0.0)
		{
			Log.Instance.Error((ELogModule)94, (ELogAuthor)16, "获取时间流速比错误", default(ReadOnlySpan<(string, object)>));
			return 0.0;
		}
		return realTimeSecond * Rate / 10000.0;
	}

	public static ETodDayState ConvertToDayState(double second)
	{
		return TimeOfDayConfig.Instance.GetDayStateByGameTimeMinute(ConvertToMinute(second));
	}

	public static double ConvertToOneDaySecond(double second)
	{
		if (second < 0.0)
		{
			return 0.0;
		}
		return second % 86400.0;
	}

	public static string ConvertToHourMinuteString(double second)
	{
		double num = Math.Floor(second / 3600.0);
		double num2 = Math.Floor((second - num * 3600.0) / 60.0);
		return $"{(int)num:D2}:{(int)num2:D2}";
	}

	public static double ConvertToDay(double second)
	{
		return second / 86400.0;
	}

	public static double ConvertToHour(double second)
	{
		return second / 3600.0;
	}

	public static double ConvertToMinute(double second)
	{
		return second / 60.0;
	}

	public static double ConvertFromMinute(double minute)
	{
		return minute * 60.0;
	}

	public static double ConvertFromHourMinute(double hour, double minute)
	{
		return hour * 3600.0 + minute * 60.0;
	}

	public static bool CheckInMinuteSpan(double minute, TTodTimeSpan minuteSpan)
	{
		if (minute < 0.0 || minute > 1440.0)
		{
			return false;
		}
		int startTime = minuteSpan.StartTime;
		int endTime = minuteSpan.EndTime;
		if (startTime < endTime)
		{
			if (minute >= (double)startTime && minute < (double)endTime)
			{
				return true;
			}
		}
		else if (minute >= (double)startTime || minute < (double)endTime)
		{
			return true;
		}
		return false;
	}
}
