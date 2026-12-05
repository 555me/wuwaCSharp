using System;

namespace Aki.TDConfigMgr.Action;

public static class EAoiNotifyStateExtensions
{
	public static string ToEnumString(this EAoiNotifyState value)
	{
		return value switch
		{
			EAoiNotifyState.Open => "Open", 
			EAoiNotifyState.Close => "Close", 
			_ => value.ToString(), 
		};
	}

	public static EAoiNotifyState FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAoiNotifyState 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAoiNotifyState value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAoiNotifyState.Open;
			return false;
		}
		if (!(name == "Open"))
		{
			if (name == "Close")
			{
				value = EAoiNotifyState.Close;
				return true;
			}
			value = EAoiNotifyState.Open;
			return false;
		}
		value = EAoiNotifyState.Open;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Open", "Close" };
	}

	public static EAoiNotifyState[] GetValues()
	{
		return new EAoiNotifyState[2]
		{
			EAoiNotifyState.Open,
			EAoiNotifyState.Close
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Open", "Close" };
	}
}
