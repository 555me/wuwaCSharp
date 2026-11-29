using System;

namespace Aki.TDConfigMgr.Action;

public static class EModifyActorMediaTypeExtensions
{
	public static string ToEnumString(this EModifyActorMediaType value)
	{
		if (value == EModifyActorMediaType.ChangeMediaPlayDA)
		{
			return "ChangeMediaPlayDA";
		}
		return value.ToString();
	}

	public static EModifyActorMediaType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EModifyActorMediaType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EModifyActorMediaType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EModifyActorMediaType.ChangeMediaPlayDA;
			return false;
		}
		if (name == "ChangeMediaPlayDA")
		{
			value = EModifyActorMediaType.ChangeMediaPlayDA;
			return true;
		}
		value = EModifyActorMediaType.ChangeMediaPlayDA;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "ChangeMediaPlayDA" };
	}

	public static EModifyActorMediaType[] GetValues()
	{
		return new EModifyActorMediaType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "ChangeMediaPlayDA" };
	}
}
