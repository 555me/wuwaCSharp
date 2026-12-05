using System;

namespace Aki.TDConfigMgr.Component;

public static class EDataPersistenceGameplayTypeExtensions
{
	public static string ToEnumString(this EDataPersistenceGameplayType value)
	{
		if (value == EDataPersistenceGameplayType.TetrisBoardGame)
		{
			return "TetrisBoardGame";
		}
		return value.ToString();
	}

	public static EDataPersistenceGameplayType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDataPersistenceGameplayType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDataPersistenceGameplayType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDataPersistenceGameplayType.TetrisBoardGame;
			return false;
		}
		if (name == "TetrisBoardGame")
		{
			value = EDataPersistenceGameplayType.TetrisBoardGame;
			return true;
		}
		value = EDataPersistenceGameplayType.TetrisBoardGame;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "TetrisBoardGame" };
	}

	public static EDataPersistenceGameplayType[] GetValues()
	{
		return new EDataPersistenceGameplayType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "TetrisBoardGame" };
	}
}
