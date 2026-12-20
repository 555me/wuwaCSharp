using System;

namespace Aki.TDConfigMgr.Component;

public static class EProceduralVisualTypeExtensions
{
	public static string ToEnumString(this EProceduralVisualType value)
	{
		return value switch
		{
			EProceduralVisualType.LookAt => "LookAt", 
			EProceduralVisualType.SearchlightRotate => "SearchlightRotate", 
			EProceduralVisualType.SyncPlayerCameraRotation => "SyncPlayerCameraRotation", 
			_ => value.ToString(), 
		};
	}

	public static EProceduralVisualType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EProceduralVisualType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EProceduralVisualType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EProceduralVisualType.LookAt;
			return false;
		}
		switch (name)
		{
		case "LookAt":
			value = EProceduralVisualType.LookAt;
			return true;
		case "SearchlightRotate":
			value = EProceduralVisualType.SearchlightRotate;
			return true;
		case "SyncPlayerCameraRotation":
			value = EProceduralVisualType.SyncPlayerCameraRotation;
			return true;
		default:
			value = EProceduralVisualType.LookAt;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "LookAt", "SearchlightRotate", "SyncPlayerCameraRotation" };
	}

	public static EProceduralVisualType[] GetValues()
	{
		return new EProceduralVisualType[3]
		{
			EProceduralVisualType.LookAt,
			EProceduralVisualType.SearchlightRotate,
			EProceduralVisualType.SyncPlayerCameraRotation
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "LookAt", "SearchlightRotate", "SyncPlayerCameraRotation" };
	}
}
