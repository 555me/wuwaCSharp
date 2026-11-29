using System;

namespace Aki.TDConfigMgr.Action;

public static class EToggleDragActorPlayTypeExtensions
{
	public static string ToEnumString(this EToggleDragActorPlayType value)
	{
		return value switch
		{
			EToggleDragActorPlayType.Enable => "Enable", 
			EToggleDragActorPlayType.Disable => "Disable", 
			_ => value.ToString(), 
		};
	}

	public static EToggleDragActorPlayType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EToggleDragActorPlayType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EToggleDragActorPlayType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EToggleDragActorPlayType.Enable;
			return false;
		}
		if (!(name == "Enable"))
		{
			if (name == "Disable")
			{
				value = EToggleDragActorPlayType.Disable;
				return true;
			}
			value = EToggleDragActorPlayType.Enable;
			return false;
		}
		value = EToggleDragActorPlayType.Enable;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Enable", "Disable" };
	}

	public static EToggleDragActorPlayType[] GetValues()
	{
		return new EToggleDragActorPlayType[2]
		{
			EToggleDragActorPlayType.Enable,
			EToggleDragActorPlayType.Disable
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Enable", "Disable" };
	}
}
