using System;

namespace Aki.TDConfigMgr.Component;

public static class EWuWaGoHintStepTypeExtensions
{
	public static string ToEnumString(this EWuWaGoHintStepType value)
	{
		return value switch
		{
			EWuWaGoHintStepType.Move => "Move", 
			EWuWaGoHintStepType.Interact => "Interact", 
			_ => value.ToString(), 
		};
	}

	public static EWuWaGoHintStepType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EWuWaGoHintStepType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EWuWaGoHintStepType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EWuWaGoHintStepType.Move;
			return false;
		}
		if (!(name == "Move"))
		{
			if (name == "Interact")
			{
				value = EWuWaGoHintStepType.Interact;
				return true;
			}
			value = EWuWaGoHintStepType.Move;
			return false;
		}
		value = EWuWaGoHintStepType.Move;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Move", "Interact" };
	}

	public static EWuWaGoHintStepType[] GetValues()
	{
		return new EWuWaGoHintStepType[2]
		{
			EWuWaGoHintStepType.Move,
			EWuWaGoHintStepType.Interact
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Move", "Interact" };
	}
}
