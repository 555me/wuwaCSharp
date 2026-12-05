using System;

namespace Aki.TDConfigMgr.Action;

public static class EBlendAnimTypeExtensions
{
	public static string ToEnumString(this EBlendAnimType value)
	{
		return value switch
		{
			EBlendAnimType.StateMachine => "SetStateMachine", 
			EBlendAnimType.AnimSequence => "AnimSequence", 
			_ => value.ToString(), 
		};
	}

	public static EBlendAnimType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EBlendAnimType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EBlendAnimType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EBlendAnimType.StateMachine;
			return false;
		}
		if (!(name == "SetStateMachine"))
		{
			if (name == "AnimSequence")
			{
				value = EBlendAnimType.AnimSequence;
				return true;
			}
			value = EBlendAnimType.StateMachine;
			return false;
		}
		value = EBlendAnimType.StateMachine;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "SetStateMachine", "AnimSequence" };
	}

	public static EBlendAnimType[] GetValues()
	{
		return new EBlendAnimType[2]
		{
			EBlendAnimType.StateMachine,
			EBlendAnimType.AnimSequence
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "StateMachine", "AnimSequence" };
	}
}
