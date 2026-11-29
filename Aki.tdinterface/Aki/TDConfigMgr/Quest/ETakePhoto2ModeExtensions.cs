using System;

namespace Aki.TDConfigMgr.Quest;

public static class ETakePhoto2ModeExtensions
{
	public static string ToEnumString(this ETakePhoto2Mode value)
	{
		if (value == ETakePhoto2Mode.BeforeYourEyes)
		{
			return "BeforeYourEyes";
		}
		return value.ToString();
	}

	public static ETakePhoto2Mode FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETakePhoto2Mode 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETakePhoto2Mode value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETakePhoto2Mode.BeforeYourEyes;
			return false;
		}
		if (name == "BeforeYourEyes")
		{
			value = ETakePhoto2Mode.BeforeYourEyes;
			return true;
		}
		value = ETakePhoto2Mode.BeforeYourEyes;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "BeforeYourEyes" };
	}

	public static ETakePhoto2Mode[] GetValues()
	{
		return new ETakePhoto2Mode[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "BeforeYourEyes" };
	}
}
