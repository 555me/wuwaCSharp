using System;

namespace Aki.TDConfigMgr.Component;

public static class EProceduralVisualTypeExtensions
{
	public static string ToEnumString(this EProceduralVisualType value)
	{
		return value switch
		{
			EProceduralVisualType.LookAt => "LookAt", 
			EProceduralVisualType.SearchlightRotate => "SearchlightRotate", 
			_ => value.ToString(), 
		};
	}

	public static EProceduralVisualType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EProceduralVisualType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EProceduralVisualType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EProceduralVisualType.LookAt;
			return false;
		}
		if (!(name == "LookAt"))
		{
			if (name == "SearchlightRotate")
			{
				value = EProceduralVisualType.SearchlightRotate;
				return true;
			}
			value = EProceduralVisualType.LookAt;
			return false;
		}
		value = EProceduralVisualType.LookAt;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "LookAt", "SearchlightRotate" };
	}

	public static EProceduralVisualType[] GetValues()
	{
		return new EProceduralVisualType[2]
		{
			EProceduralVisualType.LookAt,
			EProceduralVisualType.SearchlightRotate
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "LookAt", "SearchlightRotate" };
	}
}
