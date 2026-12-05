using System;

namespace Aki.TDConfigMgr.Action;

public static class EOpenQteTypeExtensions
{
	public static string ToEnumString(this EOpenQteType value)
	{
		return value switch
		{
			EOpenQteType.PanelQte => "PanelQte", 
			EOpenQteType.LevelQte => "LevelQte", 
			_ => value.ToString(), 
		};
	}

	public static EOpenQteType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EOpenQteType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EOpenQteType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EOpenQteType.PanelQte;
			return false;
		}
		if (!(name == "PanelQte"))
		{
			if (name == "LevelQte")
			{
				value = EOpenQteType.LevelQte;
				return true;
			}
			value = EOpenQteType.PanelQte;
			return false;
		}
		value = EOpenQteType.PanelQte;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "PanelQte", "LevelQte" };
	}

	public static EOpenQteType[] GetValues()
	{
		return new EOpenQteType[2]
		{
			EOpenQteType.PanelQte,
			EOpenQteType.LevelQte
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "PanelQte", "LevelQte" };
	}
}
