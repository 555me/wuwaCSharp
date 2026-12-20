using System;

namespace Aki.TDConfigMgr.Action;

public static class ELeisureBezierMoveFacingModeExtensions
{
	public static string ToEnumString(this ELeisureBezierMoveFacingMode value)
	{
		return value switch
		{
			ELeisureBezierMoveFacingMode.None => "None", 
			ELeisureBezierMoveFacingMode.Facing2D => "Facing2D", 
			ELeisureBezierMoveFacingMode.Facing3D => "Facing3D", 
			_ => value.ToString(), 
		};
	}

	public static ELeisureBezierMoveFacingMode FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELeisureBezierMoveFacingMode 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELeisureBezierMoveFacingMode value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELeisureBezierMoveFacingMode.None;
			return false;
		}
		switch (name)
		{
		case "None":
			value = ELeisureBezierMoveFacingMode.None;
			return true;
		case "Facing2D":
			value = ELeisureBezierMoveFacingMode.Facing2D;
			return true;
		case "Facing3D":
			value = ELeisureBezierMoveFacingMode.Facing3D;
			return true;
		default:
			value = ELeisureBezierMoveFacingMode.None;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "None", "Facing2D", "Facing3D" };
	}

	public static ELeisureBezierMoveFacingMode[] GetValues()
	{
		return new ELeisureBezierMoveFacingMode[3]
		{
			ELeisureBezierMoveFacingMode.None,
			ELeisureBezierMoveFacingMode.Facing2D,
			ELeisureBezierMoveFacingMode.Facing3D
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "None", "Facing2D", "Facing3D" };
	}
}
