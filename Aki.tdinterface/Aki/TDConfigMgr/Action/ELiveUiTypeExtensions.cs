using System;

namespace Aki.TDConfigMgr.Action;

public static class ELiveUiTypeExtensions
{
	public static string ToEnumString(this ELiveUiType value)
	{
		return value switch
		{
			ELiveUiType.Start => "Start", 
			ELiveUiType.Resume => "Resume", 
			ELiveUiType.Show => "Show", 
			ELiveUiType.Finish => "Finish", 
			ELiveUiType.Pause => "Pause", 
			ELiveUiType.Hide => "Hide", 
			_ => value.ToString(), 
		};
	}

	public static ELiveUiType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELiveUiType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELiveUiType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELiveUiType.Start;
			return false;
		}
		switch (name)
		{
		case "Start":
			value = ELiveUiType.Start;
			return true;
		case "Resume":
			value = ELiveUiType.Resume;
			return true;
		case "Show":
			value = ELiveUiType.Show;
			return true;
		case "Finish":
			value = ELiveUiType.Finish;
			return true;
		case "Pause":
			value = ELiveUiType.Pause;
			return true;
		case "Hide":
			value = ELiveUiType.Hide;
			return true;
		default:
			value = ELiveUiType.Start;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[6] { "Start", "Resume", "Show", "Finish", "Pause", "Hide" };
	}

	public static ELiveUiType[] GetValues()
	{
		return new ELiveUiType[6]
		{
			ELiveUiType.Start,
			ELiveUiType.Resume,
			ELiveUiType.Show,
			ELiveUiType.Finish,
			ELiveUiType.Pause,
			ELiveUiType.Hide
		};
	}

	public static string[] GetNames()
	{
		return new string[6] { "Start", "Resume", "Show", "Finish", "Pause", "Hide" };
	}
}
