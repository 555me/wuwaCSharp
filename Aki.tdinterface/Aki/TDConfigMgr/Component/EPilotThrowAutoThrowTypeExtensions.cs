using System;

namespace Aki.TDConfigMgr.Component;

public static class EPilotThrowAutoThrowTypeExtensions
{
	public static string ToEnumString(this EPilotThrowAutoThrowType value)
	{
		return value switch
		{
			EPilotThrowAutoThrowType.LowAngle => "LowAngle", 
			EPilotThrowAutoThrowType.HighAngle => "HighAngle", 
			_ => value.ToString(), 
		};
	}

	public static EPilotThrowAutoThrowType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPilotThrowAutoThrowType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPilotThrowAutoThrowType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPilotThrowAutoThrowType.LowAngle;
			return false;
		}
		if (!(name == "LowAngle"))
		{
			if (name == "HighAngle")
			{
				value = EPilotThrowAutoThrowType.HighAngle;
				return true;
			}
			value = EPilotThrowAutoThrowType.LowAngle;
			return false;
		}
		value = EPilotThrowAutoThrowType.LowAngle;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "LowAngle", "HighAngle" };
	}

	public static EPilotThrowAutoThrowType[] GetValues()
	{
		return new EPilotThrowAutoThrowType[2]
		{
			EPilotThrowAutoThrowType.LowAngle,
			EPilotThrowAutoThrowType.HighAngle
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "LowAngle", "HighAngle" };
	}
}
