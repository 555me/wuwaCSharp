using System;

namespace Aki.TDConfigMgr.Action;

public static class EHighlightTypeExtensions
{
	public static string ToEnumString(this EHighlightType value)
	{
		return value switch
		{
			EHighlightType.CommonWhite => "角色.Common.技能通用标识.探索技能高亮", 
			EHighlightType.CommonYellow => "角色.Common.技能通用标识.探索技能高亮黄色", 
			_ => value.ToString(), 
		};
	}

	public static EHighlightType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EHighlightType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EHighlightType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EHighlightType.CommonWhite;
			return false;
		}
		if (!(name == "角色.Common.技能通用标识.探索技能高亮"))
		{
			if (name == "角色.Common.技能通用标识.探索技能高亮黄色")
			{
				value = EHighlightType.CommonYellow;
				return true;
			}
			value = EHighlightType.CommonWhite;
			return false;
		}
		value = EHighlightType.CommonWhite;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "角色.Common.技能通用标识.探索技能高亮", "角色.Common.技能通用标识.探索技能高亮黄色" };
	}

	public static EHighlightType[] GetValues()
	{
		return new EHighlightType[2]
		{
			EHighlightType.CommonWhite,
			EHighlightType.CommonYellow
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "CommonWhite", "CommonYellow" };
	}
}
