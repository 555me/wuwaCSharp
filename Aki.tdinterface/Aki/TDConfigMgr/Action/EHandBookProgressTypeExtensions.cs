using System;

namespace Aki.TDConfigMgr.Action;

public static class EHandBookProgressTypeExtensions
{
	public static string ToEnumString(this EHandBookProgressType value)
	{
		return value switch
		{
			EHandBookProgressType.GrantEmoji => "GrantEmoji", 
			EHandBookProgressType.RollbackEmoji => "RollbackEmoji", 
			_ => value.ToString(), 
		};
	}

	public static EHandBookProgressType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EHandBookProgressType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EHandBookProgressType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EHandBookProgressType.GrantEmoji;
			return false;
		}
		if (!(name == "GrantEmoji"))
		{
			if (name == "RollbackEmoji")
			{
				value = EHandBookProgressType.RollbackEmoji;
				return true;
			}
			value = EHandBookProgressType.GrantEmoji;
			return false;
		}
		value = EHandBookProgressType.GrantEmoji;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "GrantEmoji", "RollbackEmoji" };
	}

	public static EHandBookProgressType[] GetValues()
	{
		return new EHandBookProgressType[2]
		{
			EHandBookProgressType.GrantEmoji,
			EHandBookProgressType.RollbackEmoji
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "GrantEmoji", "RollbackEmoji" };
	}
}
