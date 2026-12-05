using System;

namespace Aki.TDConfigMgr.Action;

public static class EGroupAiCommunicateTypeExtensions
{
	public static string ToEnumString(this EGroupAiCommunicateType value)
	{
		return value switch
		{
			EGroupAiCommunicateType.AddTag => "AddTag", 
			EGroupAiCommunicateType.RemoveTag => "RemoveTag", 
			_ => value.ToString(), 
		};
	}

	public static EGroupAiCommunicateType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EGroupAiCommunicateType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EGroupAiCommunicateType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EGroupAiCommunicateType.AddTag;
			return false;
		}
		if (!(name == "AddTag"))
		{
			if (name == "RemoveTag")
			{
				value = EGroupAiCommunicateType.RemoveTag;
				return true;
			}
			value = EGroupAiCommunicateType.AddTag;
			return false;
		}
		value = EGroupAiCommunicateType.AddTag;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "AddTag", "RemoveTag" };
	}

	public static EGroupAiCommunicateType[] GetValues()
	{
		return new EGroupAiCommunicateType[2]
		{
			EGroupAiCommunicateType.AddTag,
			EGroupAiCommunicateType.RemoveTag
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "AddTag", "RemoveTag" };
	}
}
