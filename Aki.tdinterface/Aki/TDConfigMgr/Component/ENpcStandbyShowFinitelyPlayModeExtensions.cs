using System;

namespace Aki.TDConfigMgr.Component;

public static class ENpcStandbyShowFinitelyPlayModeExtensions
{
	public static string ToEnumString(this ENpcStandbyShowFinitelyPlayMode value)
	{
		return value switch
		{
			ENpcStandbyShowFinitelyPlayMode.Randomly => "Randomly", 
			ENpcStandbyShowFinitelyPlayMode.Orderly => "Orderly", 
			_ => value.ToString(), 
		};
	}

	public static ENpcStandbyShowFinitelyPlayMode FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ENpcStandbyShowFinitelyPlayMode 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ENpcStandbyShowFinitelyPlayMode value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ENpcStandbyShowFinitelyPlayMode.Randomly;
			return false;
		}
		if (!(name == "Randomly"))
		{
			if (name == "Orderly")
			{
				value = ENpcStandbyShowFinitelyPlayMode.Orderly;
				return true;
			}
			value = ENpcStandbyShowFinitelyPlayMode.Randomly;
			return false;
		}
		value = ENpcStandbyShowFinitelyPlayMode.Randomly;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Randomly", "Orderly" };
	}

	public static ENpcStandbyShowFinitelyPlayMode[] GetValues()
	{
		return new ENpcStandbyShowFinitelyPlayMode[2]
		{
			ENpcStandbyShowFinitelyPlayMode.Randomly,
			ENpcStandbyShowFinitelyPlayMode.Orderly
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Randomly", "Orderly" };
	}
}
