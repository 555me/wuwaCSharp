using System;

namespace Aki.TDConfigMgr.Action;

public static class ESceneActorEventTypeExtensions
{
	public static string ToEnumString(this ESceneActorEventType value)
	{
		return value switch
		{
			ESceneActorEventType.PlayMusicPlants => "PlayMusicPlants", 
			ESceneActorEventType.PlayMusicLights => "PlayMusicLights", 
			ESceneActorEventType.Projection3dTo2d => "Projection3dTo2d", 
			_ => value.ToString(), 
		};
	}

	public static ESceneActorEventType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESceneActorEventType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESceneActorEventType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESceneActorEventType.PlayMusicPlants;
			return false;
		}
		switch (name)
		{
		case "PlayMusicPlants":
			value = ESceneActorEventType.PlayMusicPlants;
			return true;
		case "PlayMusicLights":
			value = ESceneActorEventType.PlayMusicLights;
			return true;
		case "Projection3dTo2d":
			value = ESceneActorEventType.Projection3dTo2d;
			return true;
		default:
			value = ESceneActorEventType.PlayMusicPlants;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "PlayMusicPlants", "PlayMusicLights", "Projection3dTo2d" };
	}

	public static ESceneActorEventType[] GetValues()
	{
		return new ESceneActorEventType[3]
		{
			ESceneActorEventType.PlayMusicPlants,
			ESceneActorEventType.PlayMusicLights,
			ESceneActorEventType.Projection3dTo2d
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "PlayMusicPlants", "PlayMusicLights", "Projection3dTo2d" };
	}
}
