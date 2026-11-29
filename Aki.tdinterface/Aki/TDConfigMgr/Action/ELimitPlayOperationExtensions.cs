using System;

namespace Aki.TDConfigMgr.Action;

public static class ELimitPlayOperationExtensions
{
	public static string ToEnumString(this ELimitPlayOperation value)
	{
		return value switch
		{
			ELimitPlayOperation.AllowCamera => "AllowCamera", 
			ELimitPlayOperation.AllowAction => "AllowAction", 
			ELimitPlayOperation.AllowMove => "AllowMove", 
			ELimitPlayOperation.AllowMoveNew => "AllowMoveNew", 
			ELimitPlayOperation.AllowUi => "AllowUi", 
			ELimitPlayOperation.AllowMouse => "AllowMouse", 
			ELimitPlayOperation.BlockAll => "BlockAll", 
			_ => value.ToString(), 
		};
	}

	public static ELimitPlayOperation FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELimitPlayOperation 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELimitPlayOperation value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELimitPlayOperation.AllowCamera;
			return false;
		}
		switch (name)
		{
		case "AllowCamera":
			value = ELimitPlayOperation.AllowCamera;
			return true;
		case "AllowAction":
			value = ELimitPlayOperation.AllowAction;
			return true;
		case "AllowMove":
			value = ELimitPlayOperation.AllowMove;
			return true;
		case "AllowMoveNew":
			value = ELimitPlayOperation.AllowMoveNew;
			return true;
		case "AllowUi":
			value = ELimitPlayOperation.AllowUi;
			return true;
		case "AllowMouse":
			value = ELimitPlayOperation.AllowMouse;
			return true;
		case "BlockAll":
			value = ELimitPlayOperation.BlockAll;
			return true;
		default:
			value = ELimitPlayOperation.AllowCamera;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[7] { "AllowCamera", "AllowAction", "AllowMove", "AllowMoveNew", "AllowUi", "AllowMouse", "BlockAll" };
	}

	public static ELimitPlayOperation[] GetValues()
	{
		return new ELimitPlayOperation[7]
		{
			ELimitPlayOperation.AllowCamera,
			ELimitPlayOperation.AllowAction,
			ELimitPlayOperation.AllowMove,
			ELimitPlayOperation.AllowMoveNew,
			ELimitPlayOperation.AllowUi,
			ELimitPlayOperation.AllowMouse,
			ELimitPlayOperation.BlockAll
		};
	}

	public static string[] GetNames()
	{
		return new string[7] { "AllowCamera", "AllowAction", "AllowMove", "AllowMoveNew", "AllowUi", "AllowMouse", "BlockAll" };
	}
}
