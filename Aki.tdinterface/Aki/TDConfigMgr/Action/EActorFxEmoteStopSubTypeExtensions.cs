using System;

namespace Aki.TDConfigMgr.Action;

public static class EActorFxEmoteStopSubTypeExtensions
{
	public static string ToEnumString(this EActorFxEmoteStopSubType value)
	{
		return value switch
		{
			EActorFxEmoteStopSubType.StopAll => "StopAll", 
			EActorFxEmoteStopSubType.StopSockets => "StopSockets", 
			_ => value.ToString(), 
		};
	}

	public static EActorFxEmoteStopSubType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EActorFxEmoteStopSubType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EActorFxEmoteStopSubType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EActorFxEmoteStopSubType.StopAll;
			return false;
		}
		if (!(name == "StopAll"))
		{
			if (name == "StopSockets")
			{
				value = EActorFxEmoteStopSubType.StopSockets;
				return true;
			}
			value = EActorFxEmoteStopSubType.StopAll;
			return false;
		}
		value = EActorFxEmoteStopSubType.StopAll;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "StopAll", "StopSockets" };
	}

	public static EActorFxEmoteStopSubType[] GetValues()
	{
		return new EActorFxEmoteStopSubType[2]
		{
			EActorFxEmoteStopSubType.StopAll,
			EActorFxEmoteStopSubType.StopSockets
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "StopAll", "StopSockets" };
	}
}
