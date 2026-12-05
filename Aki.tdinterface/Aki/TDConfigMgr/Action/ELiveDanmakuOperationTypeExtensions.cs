using System;

namespace Aki.TDConfigMgr.Action;

public static class ELiveDanmakuOperationTypeExtensions
{
	public static string ToEnumString(this ELiveDanmakuOperationType value)
	{
		return value switch
		{
			ELiveDanmakuOperationType.Load => "Load", 
			ELiveDanmakuOperationType.Unload => "Unload", 
			ELiveDanmakuOperationType.StartInteract => "StartInteract", 
			ELiveDanmakuOperationType.StopInteract => "StopInteract", 
			_ => value.ToString(), 
		};
	}

	public static ELiveDanmakuOperationType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELiveDanmakuOperationType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELiveDanmakuOperationType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELiveDanmakuOperationType.Load;
			return false;
		}
		switch (name)
		{
		case "Load":
			value = ELiveDanmakuOperationType.Load;
			return true;
		case "Unload":
			value = ELiveDanmakuOperationType.Unload;
			return true;
		case "StartInteract":
			value = ELiveDanmakuOperationType.StartInteract;
			return true;
		case "StopInteract":
			value = ELiveDanmakuOperationType.StopInteract;
			return true;
		default:
			value = ELiveDanmakuOperationType.Load;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Load", "Unload", "StartInteract", "StopInteract" };
	}

	public static ELiveDanmakuOperationType[] GetValues()
	{
		return new ELiveDanmakuOperationType[4]
		{
			ELiveDanmakuOperationType.Load,
			ELiveDanmakuOperationType.Unload,
			ELiveDanmakuOperationType.StartInteract,
			ELiveDanmakuOperationType.StopInteract
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Load", "Unload", "StartInteract", "StopInteract" };
	}
}
