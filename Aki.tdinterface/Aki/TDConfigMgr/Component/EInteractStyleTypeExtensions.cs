using System;

namespace Aki.TDConfigMgr.Component;

public static class EInteractStyleTypeExtensions
{
	public static string ToEnumString(this EInteractStyleType value)
	{
		return value switch
		{
			EInteractStyleType.Panorama => "Panorama", 
			EInteractStyleType.EntityPart => "EntityPart", 
			_ => value.ToString(), 
		};
	}

	public static EInteractStyleType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EInteractStyleType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EInteractStyleType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EInteractStyleType.Panorama;
			return false;
		}
		if (!(name == "Panorama"))
		{
			if (name == "EntityPart")
			{
				value = EInteractStyleType.EntityPart;
				return true;
			}
			value = EInteractStyleType.Panorama;
			return false;
		}
		value = EInteractStyleType.Panorama;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Panorama", "EntityPart" };
	}

	public static EInteractStyleType[] GetValues()
	{
		return new EInteractStyleType[2]
		{
			EInteractStyleType.Panorama,
			EInteractStyleType.EntityPart
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Panorama", "EntityPart" };
	}
}
