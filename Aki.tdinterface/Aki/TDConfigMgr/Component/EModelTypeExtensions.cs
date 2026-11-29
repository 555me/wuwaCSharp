using System;

namespace Aki.TDConfigMgr.Component;

public static class EModelTypeExtensions
{
	public static string ToEnumString(this EModelType value)
	{
		return value switch
		{
			EModelType.LevelPrefab => "LevelPrefab", 
			EModelType.ModelId => "ModelId", 
			EModelType.Npc => "Npc", 
			EModelType.Animal => "Animal", 
			_ => value.ToString(), 
		};
	}

	public static EModelType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EModelType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EModelType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EModelType.LevelPrefab;
			return false;
		}
		switch (name)
		{
		case "LevelPrefab":
			value = EModelType.LevelPrefab;
			return true;
		case "ModelId":
			value = EModelType.ModelId;
			return true;
		case "Npc":
			value = EModelType.Npc;
			return true;
		case "Animal":
			value = EModelType.Animal;
			return true;
		default:
			value = EModelType.LevelPrefab;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "LevelPrefab", "ModelId", "Npc", "Animal" };
	}

	public static EModelType[] GetValues()
	{
		return new EModelType[4]
		{
			EModelType.LevelPrefab,
			EModelType.ModelId,
			EModelType.Npc,
			EModelType.Animal
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "LevelPrefab", "ModelId", "Npc", "Animal" };
	}
}
