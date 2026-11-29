using System;

namespace Aki.TDConfigMgr.Quest;

public static class ERhythmSpaceshipConditionStepExtensions
{
	public static string ToEnumString(this ERhythmSpaceshipConditionStep value)
	{
		if (value == ERhythmSpaceshipConditionStep.Interact)
		{
			return "Interact";
		}
		return value.ToString();
	}

	public static ERhythmSpaceshipConditionStep FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERhythmSpaceshipConditionStep 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERhythmSpaceshipConditionStep value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERhythmSpaceshipConditionStep.Interact;
			return false;
		}
		if (name == "Interact")
		{
			value = ERhythmSpaceshipConditionStep.Interact;
			return true;
		}
		value = ERhythmSpaceshipConditionStep.Interact;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Interact" };
	}

	public static ERhythmSpaceshipConditionStep[] GetValues()
	{
		return new ERhythmSpaceshipConditionStep[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Interact" };
	}
}
