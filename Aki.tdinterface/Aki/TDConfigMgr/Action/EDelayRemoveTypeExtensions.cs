using System;

namespace Aki.TDConfigMgr.Action;

public static class EDelayRemoveTypeExtensions
{
	public static string ToEnumString(this EDelayRemoveType value)
	{
		if (value == EDelayRemoveType.DelayRemoveAfterSkillFinish)
		{
			return "DelayRemoveAfterSkillFinish";
		}
		return value.ToString();
	}

	public static EDelayRemoveType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDelayRemoveType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDelayRemoveType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDelayRemoveType.DelayRemoveAfterSkillFinish;
			return false;
		}
		if (name == "DelayRemoveAfterSkillFinish")
		{
			value = EDelayRemoveType.DelayRemoveAfterSkillFinish;
			return true;
		}
		value = EDelayRemoveType.DelayRemoveAfterSkillFinish;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "DelayRemoveAfterSkillFinish" };
	}

	public static EDelayRemoveType[] GetValues()
	{
		return new EDelayRemoveType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "DelayRemoveAfterSkillFinish" };
	}
}
