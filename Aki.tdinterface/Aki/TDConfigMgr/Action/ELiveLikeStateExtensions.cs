using System;

namespace Aki.TDConfigMgr.Action;

public static class ELiveLikeStateExtensions
{
	public static string ToEnumString(this ELiveLikeState value)
	{
		return value switch
		{
			ELiveLikeState.Enable => "Enable", 
			ELiveLikeState.Disable => "Disable", 
			_ => value.ToString(), 
		};
	}

	public static ELiveLikeState FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELiveLikeState 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELiveLikeState value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELiveLikeState.Enable;
			return false;
		}
		if (!(name == "Enable"))
		{
			if (name == "Disable")
			{
				value = ELiveLikeState.Disable;
				return true;
			}
			value = ELiveLikeState.Enable;
			return false;
		}
		value = ELiveLikeState.Enable;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Enable", "Disable" };
	}

	public static ELiveLikeState[] GetValues()
	{
		return new ELiveLikeState[2]
		{
			ELiveLikeState.Enable,
			ELiveLikeState.Disable
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Enable", "Disable" };
	}
}
