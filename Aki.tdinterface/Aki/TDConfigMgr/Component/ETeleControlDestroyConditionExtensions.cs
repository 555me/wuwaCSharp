using System;

namespace Aki.TDConfigMgr.Component;

public static class ETeleControlDestroyConditionExtensions
{
	public static string ToEnumString(this ETeleControlDestroyCondition value)
	{
		return value switch
		{
			ETeleControlDestroyCondition.LetGo => "LetGo", 
			ETeleControlDestroyCondition.CreateBullet => "CreateBullet", 
			ETeleControlDestroyCondition.Throw => "Throw", 
			_ => value.ToString(), 
		};
	}

	public static ETeleControlDestroyCondition FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETeleControlDestroyCondition 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETeleControlDestroyCondition value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETeleControlDestroyCondition.LetGo;
			return false;
		}
		switch (name)
		{
		case "LetGo":
			value = ETeleControlDestroyCondition.LetGo;
			return true;
		case "CreateBullet":
			value = ETeleControlDestroyCondition.CreateBullet;
			return true;
		case "Throw":
			value = ETeleControlDestroyCondition.Throw;
			return true;
		default:
			value = ETeleControlDestroyCondition.LetGo;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "LetGo", "CreateBullet", "Throw" };
	}

	public static ETeleControlDestroyCondition[] GetValues()
	{
		return new ETeleControlDestroyCondition[3]
		{
			ETeleControlDestroyCondition.LetGo,
			ETeleControlDestroyCondition.CreateBullet,
			ETeleControlDestroyCondition.Throw
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "LetGo", "CreateBullet", "Throw" };
	}
}
