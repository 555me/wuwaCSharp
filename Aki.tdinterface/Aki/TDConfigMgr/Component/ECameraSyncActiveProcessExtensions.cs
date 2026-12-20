using System;

namespace Aki.TDConfigMgr.Component;

public static class ECameraSyncActiveProcessExtensions
{
	public static string ToEnumString(this ECameraSyncActiveProcess value)
	{
		if (value == ECameraSyncActiveProcess.AlignThenSync)
		{
			return "AlignThenSync";
		}
		return value.ToString();
	}

	public static ECameraSyncActiveProcess FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ECameraSyncActiveProcess 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ECameraSyncActiveProcess value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ECameraSyncActiveProcess.AlignThenSync;
			return false;
		}
		if (name == "AlignThenSync")
		{
			value = ECameraSyncActiveProcess.AlignThenSync;
			return true;
		}
		value = ECameraSyncActiveProcess.AlignThenSync;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "AlignThenSync" };
	}

	public static ECameraSyncActiveProcess[] GetValues()
	{
		return new ECameraSyncActiveProcess[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "AlignThenSync" };
	}
}
