using System;
using System.Collections.Generic;
using System.Text;
using UnrealEngine;

public class TimeUtil : Singleton, ITickable
{
	public readonly double OneDayHourCount = 24.0;

	public readonly double Hour = 3600.0;

	public readonly double Minute = 60.0;

	public readonly int OneDaySeconds = 86400;

	public readonly double Millisecond = 0.001;

	public readonly int InverseMillisecond = 1000;

	public readonly int CrossDayHour = 4;

	private double NextDayTimeStamp;

	public readonly double TimeDeviation = 0.1;

	private TextConfig? TextConfigInternal;

	private readonly Dictionary<ETimeType, Func<double, (int, int)?>> RemainTimeFunction = new Dictionary<ETimeType, Func<double, (int, int)?>>
	{
		[(ETimeType)0] = (double remainTime) =>
		{
			if (remainTime > 0.0)
			{
				int num = (int)Math.Floor(remainTime);
				return (num, num);
			}
			return ((int, int)?)null;
		},
		[(ETimeType)1] = (double remainTime) =>
		{
			if (remainTime >= 60.0)
			{
				double num = remainTime % 60.0;
				return ((int)((remainTime - num) / 60.0), (int)num);
			}
			return ((int, int)?)null;
		},
		[(ETimeType)2] = (double remainTime) =>
		{
			if (remainTime >= 3600.0)
			{
				double num = remainTime % 3600.0;
				return ((int)((remainTime - num) / 3600.0), (int)num);
			}
			return ((int, int)?)null;
		},
		[(ETimeType)3] = (double remainTime) =>
		{
			if (remainTime >= 86400.0)
			{
				double num = remainTime % 86400.0;
				return ((int)((remainTime - num) / 86400.0), (int)num);
			}
			return ((int, int)?)null;
		}
	};

	private static TimeUtil? _instance;

	public static TimeUtil Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new TimeUtil();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Init(TextConfig textConfig)
	{
		TextConfigInternal = textConfig;
	}

	public double GetServerTimeStamp()
	{
		return Time.Instance.ServerTimeStamp;
	}

	public double GetServerStopTimeStamp()
	{
		return Time.Instance.ServerFlowTimeStamp;
	}

	public double GetServerTime()
	{
		return Time.Instance.ServerTimeStamp * Millisecond;
	}

	public void SetServerTimeStamp(double serverTimeStamp)
	{
		Time.Instance.SetServerTimeStamp(serverTimeStamp);
		InitNextDayTimeStamp();
	}

	public void Tick(float delta)
	{
		if (NextDayTimeStamp > 0.0 && Time.Instance.ServerTimeStamp >= NextDayTimeStamp)
		{
			InitNextDayTimeStamp();
		}
	}

	public void InitNextDayTimeStamp()
	{
		DateTime dateTime = DateTimeOffset.FromUnixTimeMilliseconds((long)Time.Instance.ServerTimeStamp).LocalDateTime;
		if (dateTime.Hour >= CrossDayHour)
		{
			dateTime = dateTime.AddDays(1.0);
		}
		DateTime dateTime2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, CrossDayHour, 0, 0, DateTimeKind.Local);
		NextDayTimeStamp = (double)new DateTimeOffset(dateTime2).ToUnixTimeMilliseconds() + new Random().NextDouble();
	}

	public double GetNextDayTimeStamp()
	{
		return NextDayTimeStamp;
	}

	public double SetTimeMillisecond(double time)
	{
		return time * (double)InverseMillisecond;
	}

	public double SetTimeSecond(double time)
	{
		return time / (double)InverseMillisecond;
	}

	public string DateFormat(DateTime date)
	{
		return date.ToString("yyyy.MM.dd-HH.mm.ss:fff");
	}

	public string DateFormat2(DateTime date)
	{
		return date.ToString("yyyy-MM-dd HH:mm:ss");
	}

	public string DateFormat3(DateTime date)
	{
		return date.ToString("yyyy/MM/dd HH:mm");
	}

	public string DateFormat4(DateTime date)
	{
		return date.ToString("yyyy/MM/dd");
	}

	public string DateFormat4String(double timeStampSecond)
	{
		DateTime localDateTime = DateTimeOffset.FromUnixTimeSeconds((long)timeStampSecond).LocalDateTime;
		return DateFormat4(localDateTime);
	}

	public string DateFormat5(DateTime date)
	{
		return date.ToString("yyyy-MM-dd HH:mm:ss");
	}

	public string DateFormat6String(double timeStampSecond)
	{
		return DateTimeOffset.FromUnixTimeMilliseconds((long)timeStampSecond).LocalDateTime.ToString("MM.dd");
	}

	public string DateFormat7String(double timeStampSecond)
	{
		return DateTimeOffset.FromUnixTimeMilliseconds((long)timeStampSecond).LocalDateTime.ToString("HH:mm");
	}

	public string DateFormat8(in DateTime dateTime, string suffixStr)
	{
		return dateTime.ToString("yyyy-MM-dd HH:mm:ss") + suffixStr;
	}

	public string DateFormat9String(double timeStampSecond)
	{
		return DateTimeOffset.FromUnixTimeSeconds((long)timeStampSecond).LocalDateTime.ToString("yyyy.MM.dd");
	}

	public double GetServerUnixTime()
	{
		return (long)Time.Instance.ServerTimeStamp / InverseMillisecond;
	}

	public string DateFormatString(double timeStampSecond)
	{
		return DateTimeOffset.FromUnixTimeSeconds((long)timeStampSecond).LocalDateTime.ToString("yyyy/MM/dd HH:mm:ss");
	}

	public string DateFormatString2(double timeStampSecond)
	{
		return DateTimeOffset.FromUnixTimeSeconds((long)timeStampSecond).LocalDateTime.ToString("yyyyMMddHHmmss");
	}

	public string GetTimeString(double second)
	{
		if (second < 0.0)
		{
			return "";
		}
		double num = second % Minute;
		string text = ((num < 10.0) ? ("0" + num) : num.ToString());
		double num2 = Math.Floor(second / Minute);
		return ((num2 < 10.0) ? ("0" + num2) : num2.ToString()) + ":" + text;
	}

	public DateTime GetDataFromTimeStamp(double timeStampSecond)
	{
		return DateTimeOffset.FromUnixTimeSeconds((long)timeStampSecond).LocalDateTime;
	}

	public int CalculateMailDayGapByServerTime(double timeStampSeconds)
	{
		DateTime localDateTime = DateTimeOffset.FromUnixTimeMilliseconds((long)GetServerTimeStamp()).LocalDateTime;
		DateTime localDateTime2 = DateTimeOffset.FromUnixTimeSeconds((long)timeStampSeconds).LocalDateTime;
		DateTime dateTime = new DateTime(localDateTime.Year, localDateTime.Month, localDateTime.Day);
		DateTime dateTime2 = new DateTime(localDateTime2.Year, localDateTime2.Month, localDateTime2.Day);
		return Math.Abs((int)Math.Round((dateTime - dateTime2).TotalDays));
	}

	public int CalculateDayGapBetweenNow(double timeStamp, bool isFuture)
	{
		double num = Time.Instance.ServerTimeStamp / (double)InverseMillisecond;
		DateTime now = DateTime.Now;
		DateTime localDateTime = DateTimeOffset.FromUnixTimeSeconds((long)timeStamp).LocalDateTime;
		double num2 = (isFuture ? (timeStamp - num) : (num - timeStamp));
		_ = 0.0;
		double num3;
		if ((num3 = num2 / 86400.0) < 2.0)
		{
			num3 = ((!isFuture) ? ((double)((now.Month > localDateTime.Month) ? 1 : (now.Day - localDateTime.Day))) : ((double)((now.Month < localDateTime.Month) ? 1 : (localDateTime.Day - now.Day))));
		}
		return int.Parse(num3.ToString("0"));
	}

	public int CalculateDayTimeStampGapBetweenNow(double timeStamp, bool isFuture)
	{
		double num = Time.Instance.ServerTimeStamp / (double)InverseMillisecond;
		double num2 = (isFuture ? (timeStamp - num) : (num - timeStamp));
		_ = 0.0;
		return (int)Math.Floor(num2 / 86400.0);
	}

	public double CalculateHourGapBetweenNow(double timeStamp, bool isFuture)
	{
		double num = GetServerTimeStamp() / (double)InverseMillisecond;
		double num2 = (isFuture ? (timeStamp - num) : (num - timeStamp));
		_ = 0.0;
		return num2 / 3600.0;
	}

	public double CalculateMinuteGapBetweenNow(double timeStamp, bool isFuture)
	{
		double num = Time.Instance.ServerTimeStamp / (double)InverseMillisecond;
		double num2 = (isFuture ? (timeStamp - num) : (num - timeStamp));
		_ = 0.0;
		return num2 / 60.0;
	}

	public string GetCoolDown(double leftTime)
	{
		string text = "";
		double num = Math.Floor(leftTime);
		if (num < 10.0)
		{
			return text + $"0{num}";
		}
		return text + $"{num}";
	}

	public float GetHoursFloat()
	{
		DateTime utcDateTime = DateTimeOffset.FromUnixTimeMilliseconds((long)Time.Instance.ServerTimeStamp).UtcDateTime;
		int hour = utcDateTime.Hour;
		int minute = utcDateTime.Minute;
		int second = utcDateTime.Second;
		return (float)((double)hour + (double)minute / Minute + (double)second / Hour);
	}

	public bool IsExceededServerTime(long time)
	{
		return (double)time >= GetServerTime();
	}

	public IRemainTime? CalculateRemainingTime(double time, ETimeType minTimeType = (ETimeType)1)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (time <= 0.0)
		{
			return null;
		}
		ETimeType val = (ETimeType)3;
		RemainTime val2 = new RemainTime
		{
			TimeValue = 0,
			RemainingTime = time + TimeDeviation,
			TextId = CommonDefine.remainTimeTextId[minTimeType]
		};
		while (val >= minTimeType)
		{
			(int, int)? tuple = RemainTimeFunction[val](time);
			if (tuple.HasValue)
			{
				val2.TimeValue = tuple.Value.Item1;
				val2.TextId = CommonDefine.remainTimeTextId[val];
				val2.RemainingTime = (double)tuple.Value.Item2 + TimeDeviation;
				return (IRemainTime?)(object)val2;
			}
			val = (ETimeType)(val - 1);
		}
		return (IRemainTime?)(object)val2;
	}

	private ICountDown GetCountDownInfoByType(double time, ETimeTextType textType, Nullable inStartType = null, Nullable inEndType = null)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected Obj, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		if (!(time <= 0.0))
		{
			StringBuilder stringBuilder = new StringBuilder();
			double num = time;
			ETimeType val = (ETimeType)(((Nullable)inStartType) ?? 3);
			ETimeType val2 = (ETimeType)(((Nullable)inEndType) ?? 1);
			Dictionary<ETimeType, string> dictionary = null;
			if ((int)textType != 0)
			{
				dictionary = (((int)textType != 1) ? CommonDefine.remainTimeTextId : CommonDefine.remainTimeTextIdFormat2);
			}
			else
			{
				dictionary = CommonDefine.remainTimeTextId;
			}
			while (val >= val2)
			{
				(int, int)? tuple = RemainTimeFunction[val](num);
				string? textById = TextConfigInternal.GetTextById(dictionary[val]);
				double num2 = tuple?.Item1 ?? 0;
				string value = StringUtils.Format(textById, new string[1] { num2.ToString() });
				num = ((double?)tuple?.Item2) ?? num;
				stringBuilder.Append(value);
				val = (ETimeType)(val - 1);
			}
			return (ICountDown)new CountDown
			{
				CountDownText = stringBuilder.ToString(),
				RemainingTime = num + TimeDeviation
			};
		}
		return (ICountDown)new CountDown
		{
			CountDownText = null,
			RemainingTime = TimeDeviation
		};
	}

	public ICountDown GetCountDownData(double time, Nullable inStartType = null, Nullable inEndType = null)
	{
		return GetCountDownInfoByType(time, (ETimeTextType)0, inStartType, inEndType);
	}

	public ICountDown GetCountDownDataFormat2(double time, Nullable inStartType = null, Nullable inEndType = null)
	{
		return GetCountDownInfoByType(time, (ETimeTextType)1, inStartType, inEndType);
	}

	public ICountDown GetRemainTimeDataFormat(double remainTime)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		(ETimeType, ETimeType) timeTypeData = GetTimeTypeData(remainTime);
		if ((int)timeTypeData.Item1 == 0)
		{
			return (ICountDown)new CountDown
			{
				CountDownText = TextConfig.Instance.GetTextById("NotEnoughOneHour"),
				RemainingTime = remainTime
			};
		}
		return GetCountDownDataFormat2(remainTime, timeTypeData.Item1, timeTypeData.Item2);
	}

	public (ETimeType, ETimeType) GetTimeTypeData(double remainTime)
	{
		if (remainTime > 86400.0)
		{
			return ((ETimeType)3, (ETimeType)2);
		}
		if (remainTime > 3600.0)
		{
			return ((ETimeType)2, (ETimeType)2);
		}
		return ((ETimeType)0, (ETimeType)0);
	}

	public ICountDown GetRemainTimeDataFormat3(double remainTime)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		(ETimeType, ETimeType) tuple = ((ETimeType)0, (ETimeType)0);
		if (remainTime > 86400.0)
		{
			tuple = ((ETimeType)3, (ETimeType)2);
		}
		else if (remainTime > 3600.0)
		{
			tuple = ((ETimeType)2, (ETimeType)1);
		}
		else if (remainTime > 60.0)
		{
			tuple = ((ETimeType)1, (ETimeType)0);
		}
		return GetCountDownInfoByType(remainTime, (ETimeTextType)1, tuple.Item1, tuple.Item2);
	}

	public ICountDown GetRemainTimeDataFormat4(double remainTime)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		(ETimeType, ETimeType) tuple = ((ETimeType)1, (ETimeType)1);
		if (remainTime < 60.0)
		{
			return GetCountDownInfoByType(60.0, (ETimeTextType)1, tuple.Item1, tuple.Item2);
		}
		return GetCountDownInfoByType(remainTime, (ETimeTextType)1, tuple.Item1, tuple.Item2);
	}

	public string GetRemainTimeDataFormat5(double cdRemainTime)
	{
		double num = Math.Min(Math.Max(0.0, cdRemainTime), Hour);
		double num2 = Math.Floor(num / Minute);
		double num3 = Math.Floor(num % Minute);
		double num4 = Math.Floor((num - Math.Floor(num)) * 100.0);
		string value = num2.ToString().PadLeft(2, '0');
		string value2 = num3.ToString().PadLeft(2, '0');
		string value3 = num4.ToString().PadLeft(2, '0');
		return $"{value}:{value2}:{value3}";
	}

	public string GetRemainTimeDataFormat6(double cdRemainTime)
	{
		double num = Math.Max(0.0, cdRemainTime);
		double num2 = Math.Floor(num % Hour / Minute);
		double num3 = Math.Floor(num % Minute);
		string text = num2.ToString().PadLeft(2, '0');
		string text2 = num3.ToString().PadLeft(2, '0');
		return text + ":" + text2;
	}

	public bool IsInTimeSpan(double startTime, double endTime)
	{
		double serverTime = GetServerTime();
		if (serverTime >= startTime && serverTime <= endTime)
		{
			return true;
		}
		return false;
	}

	public double GetCurrentCrossDayStamp()
	{
		DateTime dateTime = DateTimeOffset.FromUnixTimeMilliseconds((long)Time.Instance.ServerTimeStamp).UtcDateTime;
		if (dateTime.Hour < CrossDayHour)
		{
			dateTime = dateTime.AddDays(-1.0);
		}
		return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, CrossDayHour, 0, 0).Ticks / 10000;
	}

	public int GetCurrentCrossDayIndex()
	{
		return checked((int)(GetCurrentCrossDayStamp() / (double)InverseMillisecond / (double)OneDaySeconds));
	}

	public string GetTimeDataFormat(double secondTime)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(((int)Math.Floor(secondTime / 60.0)).ToString().PadLeft(2, '0'));
		stringBuilder.Append(':');
		stringBuilder.Append(((int)(secondTime % 60.0)).ToString().PadLeft(2, '0'));
		return stringBuilder.ToString();
	}

	public string GetTimeDataFormatWithHour(double secondTime)
	{
		double num = Math.Max(0.0, secondTime);
		double num2 = Math.Floor(num / Hour);
		double num3 = Math.Floor(num % Hour / Minute);
		double num4 = Math.Floor(num % Minute);
		string value = num2.ToString().PadLeft(2, '0');
		string value2 = num3.ToString().PadLeft(2, '0');
		string value3 = num4.ToString().PadLeft(2, '0');
		return $"{value}:{value2}:{value3}";
	}

	public FTimespan GetTimeZoneOffset()
	{
		FDateTime val = UKismetMathLibrary.UtcNow();
		FTimespan val2 = UKismetMathLibrary.Subtract_DateTimeDateTime(UKismetMathLibrary.Now(), val);
		if (UKismetMathLibrary.GetSeconds(val2) < 0)
		{
			FDateTime val3 = UKismetMathLibrary.Now();
			val = UKismetMathLibrary.UtcNow();
			val2 = UKismetMathLibrary.Subtract_DateTimeDateTime(val3, val);
		}
		return val2;
	}

	public string GetTimeZoneOffsetString()
	{
		FTimespan timeZoneOffset = GetTimeZoneOffset();
		int hours = UKismetMathLibrary.GetHours(timeZoneOffset);
		int minutes = UKismetMathLibrary.GetMinutes(timeZoneOffset);
		if (hours >= 0)
		{
			return (minutes == 0) ? $"+{hours}" : $"+{hours}:{minutes}";
		}
		int value = -hours;
		int value2 = -minutes;
		return (minutes == 0) ? $"-{value}" : $"-{value}:{value2}";
	}

	public void LogTimeZoneOffset()
	{
		Log.Instance.Info((ELogModule)159, (ELogAuthor)17, "本地时间和UTC时间的偏移", new ReadOnlySpan<(string, object)>(("", (object)GetTimeZoneOffsetString())));
	}

	public ICountDown GetRemainTimeDataFormat7(double remainTime)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		(ETimeType, ETimeType) tuple = ((ETimeType)0, (ETimeType)0);
		if (remainTime >= 86400.0)
		{
			tuple = ((ETimeType)3, (ETimeType)3);
		}
		else if (remainTime >= 3600.0)
		{
			tuple = ((ETimeType)2, (ETimeType)2);
		}
		else if (remainTime >= 60.0)
		{
			tuple = ((ETimeType)1, (ETimeType)1);
		}
		return Instance.GetCountDownInfoByType(remainTime, (ETimeTextType)1, tuple.Item1, tuple.Item2);
	}

	public ICountDown GetRemainTimeDataFormat8(double remainTime)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		(ETimeType, ETimeType) tuple = ((ETimeType)1, (ETimeType)1);
		if (remainTime >= 86400.0)
		{
			tuple = ((ETimeType)3, (ETimeType)3);
		}
		else if (remainTime >= 3600.0)
		{
			tuple = ((ETimeType)2, (ETimeType)2);
		}
		return GetCountDownInfoByType(remainTime, (ETimeTextType)1, tuple.Item1, tuple.Item2);
	}

	public ICountDown GetRemainTimeDataFormat9(double remainTime)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (remainTime < 60.0)
		{
			return (ICountDown)new CountDown
			{
				CountDownText = TextConfig.Instance.GetTextById("NotEnoughOneMinute"),
				RemainingTime = remainTime
			};
		}
		(ETimeType, ETimeType) tuple = ((ETimeType)0, (ETimeType)0);
		if (remainTime > 86400.0)
		{
			tuple = ((ETimeType)3, (ETimeType)2);
		}
		else if (remainTime > 3600.0)
		{
			tuple = ((ETimeType)2, (ETimeType)1);
		}
		else if (remainTime > 60.0)
		{
			tuple = ((ETimeType)1, (ETimeType)0);
		}
		return GetCountDownInfoByType(remainTime, (ETimeTextType)1, tuple.Item1, tuple.Item2);
	}

	public string GetCountDownTextFormat10(double remainTime)
	{
		if (remainTime >= 86400.0)
		{
			int num = (int)Math.Floor(remainTime / 86400.0);
			string id = CommonDefine.remainTimeTextIdFormat3[(ETimeType)3];
			return StringUtils.Format(TextConfigInternal.GetTextById(id), new string[1] { num.ToString() });
		}
		if (remainTime >= 3600.0)
		{
			int num2 = (int)Math.Floor(remainTime / 3600.0);
			string id2 = CommonDefine.remainTimeTextIdFormat3[(ETimeType)2];
			return StringUtils.Format(TextConfigInternal.GetTextById(id2), new string[1] { num2.ToString() });
		}
		if (remainTime >= 60.0)
		{
			int num3 = (int)Math.Floor(remainTime / 60.0);
			string id3 = CommonDefine.remainTimeTextIdFormat3[(ETimeType)1];
			return StringUtils.Format(TextConfigInternal.GetTextById(id3), new string[1] { num3.ToString() });
		}
		int num4 = (int)Math.Floor((remainTime < 0.0) ? 0.0 : remainTime);
		string id4 = CommonDefine.remainTimeTextIdFormat3[(ETimeType)0];
		return StringUtils.Format(TextConfigInternal.GetTextById(id4), new string[1] { num4.ToString() });
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		TimeUtil? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static TimeUtil()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
