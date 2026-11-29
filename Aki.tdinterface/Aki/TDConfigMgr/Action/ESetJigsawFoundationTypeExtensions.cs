using System;

namespace Aki.TDConfigMgr.Action;

public static class ESetJigsawFoundationTypeExtensions
{
	public static string ToEnumString(this ESetJigsawFoundationType value)
	{
		if (value == ESetJigsawFoundationType.SetPieceState)
		{
			return "SetPieceState";
		}
		return value.ToString();
	}

	public static ESetJigsawFoundationType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESetJigsawFoundationType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESetJigsawFoundationType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESetJigsawFoundationType.SetPieceState;
			return false;
		}
		if (name == "SetPieceState")
		{
			value = ESetJigsawFoundationType.SetPieceState;
			return true;
		}
		value = ESetJigsawFoundationType.SetPieceState;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "SetPieceState" };
	}

	public static ESetJigsawFoundationType[] GetValues()
	{
		return new ESetJigsawFoundationType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "SetPieceState" };
	}
}
