using System;

namespace Aki.TDConfigMgr.Component;

public static class EQuickHackAutoCloseTypeExtensions
{
	public static string ToEnumString(this EQuickHackAutoCloseType value)
	{
		return value switch
		{
			EQuickHackAutoCloseType.OnSkillSelected => "OnSkillSelected", 
			EQuickHackAutoCloseType.OnUploadComplete => "OnUploadComplete", 
			_ => value.ToString(), 
		};
	}

	public static EQuickHackAutoCloseType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EQuickHackAutoCloseType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EQuickHackAutoCloseType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EQuickHackAutoCloseType.OnSkillSelected;
			return false;
		}
		if (!(name == "OnSkillSelected"))
		{
			if (name == "OnUploadComplete")
			{
				value = EQuickHackAutoCloseType.OnUploadComplete;
				return true;
			}
			value = EQuickHackAutoCloseType.OnSkillSelected;
			return false;
		}
		value = EQuickHackAutoCloseType.OnSkillSelected;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "OnSkillSelected", "OnUploadComplete" };
	}

	public static EQuickHackAutoCloseType[] GetValues()
	{
		return new EQuickHackAutoCloseType[2]
		{
			EQuickHackAutoCloseType.OnSkillSelected,
			EQuickHackAutoCloseType.OnUploadComplete
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "OnSkillSelected", "OnUploadComplete" };
	}
}
