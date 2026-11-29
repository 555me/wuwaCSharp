using System;

namespace Aki.TDConfigMgr.Action;

public static class ESceneInteractionOperationTypeExtensions
{
	public static string ToEnumString(this ESceneInteractionOperationType value)
	{
		return value switch
		{
			ESceneInteractionOperationType.Enable => "Enable", 
			ESceneInteractionOperationType.Disable => "Disable", 
			_ => value.ToString(), 
		};
	}

	public static ESceneInteractionOperationType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESceneInteractionOperationType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESceneInteractionOperationType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESceneInteractionOperationType.Enable;
			return false;
		}
		if (!(name == "Enable"))
		{
			if (name == "Disable")
			{
				value = ESceneInteractionOperationType.Disable;
				return true;
			}
			value = ESceneInteractionOperationType.Enable;
			return false;
		}
		value = ESceneInteractionOperationType.Enable;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Enable", "Disable" };
	}

	public static ESceneInteractionOperationType[] GetValues()
	{
		return new ESceneInteractionOperationType[2]
		{
			ESceneInteractionOperationType.Enable,
			ESceneInteractionOperationType.Disable
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Enable", "Disable" };
	}
}
