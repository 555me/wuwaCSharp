using System;

namespace Aki.TDConfigMgr.Component;

public static class EPasserbyNpcMoveTypeExtensions
{
	public static string ToEnumString(this EPasserbyNpcMoveType value)
	{
		return value switch
		{
			EPasserbyNpcMoveType.Spline => "Spline", 
			EPasserbyNpcMoveType.NpcLift => "NPCLift", 
			_ => value.ToString(), 
		};
	}

	public static EPasserbyNpcMoveType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPasserbyNpcMoveType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPasserbyNpcMoveType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPasserbyNpcMoveType.Spline;
			return false;
		}
		if (!(name == "Spline"))
		{
			if (name == "NPCLift")
			{
				value = EPasserbyNpcMoveType.NpcLift;
				return true;
			}
			value = EPasserbyNpcMoveType.Spline;
			return false;
		}
		value = EPasserbyNpcMoveType.Spline;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Spline", "NPCLift" };
	}

	public static EPasserbyNpcMoveType[] GetValues()
	{
		return new EPasserbyNpcMoveType[2]
		{
			EPasserbyNpcMoveType.Spline,
			EPasserbyNpcMoveType.NpcLift
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Spline", "NpcLift" };
	}
}
