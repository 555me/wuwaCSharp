using System;

namespace Aki.TDConfigMgr.Action;

public static class EJigsawPieceStateExtensions
{
	public static string ToEnumString(this EJigsawPieceState value)
	{
		return value switch
		{
			EJigsawPieceState.Disable => "Disable", 
			EJigsawPieceState.Correct => "Correct", 
			EJigsawPieceState.Incorrect => "Incorrect", 
			_ => value.ToString(), 
		};
	}

	public static EJigsawPieceState FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EJigsawPieceState 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EJigsawPieceState value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EJigsawPieceState.Disable;
			return false;
		}
		switch (name)
		{
		case "Disable":
			value = EJigsawPieceState.Disable;
			return true;
		case "Correct":
			value = EJigsawPieceState.Correct;
			return true;
		case "Incorrect":
			value = EJigsawPieceState.Incorrect;
			return true;
		default:
			value = EJigsawPieceState.Disable;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Disable", "Correct", "Incorrect" };
	}

	public static EJigsawPieceState[] GetValues()
	{
		return new EJigsawPieceState[3]
		{
			EJigsawPieceState.Disable,
			EJigsawPieceState.Correct,
			EJigsawPieceState.Incorrect
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Disable", "Correct", "Incorrect" };
	}
}
