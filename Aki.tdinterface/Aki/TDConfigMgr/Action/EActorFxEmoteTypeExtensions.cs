using System;

namespace Aki.TDConfigMgr.Action;

public static class EActorFxEmoteTypeExtensions
{
	public static string ToEnumString(this EActorFxEmoteType value)
	{
		return value switch
		{
			EActorFxEmoteType.Play => "Play", 
			EActorFxEmoteType.Stop => "Stop", 
			_ => value.ToString(), 
		};
	}

	public static EActorFxEmoteType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EActorFxEmoteType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EActorFxEmoteType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EActorFxEmoteType.Play;
			return false;
		}
		if (!(name == "Play"))
		{
			if (name == "Stop")
			{
				value = EActorFxEmoteType.Stop;
				return true;
			}
			value = EActorFxEmoteType.Play;
			return false;
		}
		value = EActorFxEmoteType.Play;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Play", "Stop" };
	}

	public static EActorFxEmoteType[] GetValues()
	{
		return new EActorFxEmoteType[2]
		{
			EActorFxEmoteType.Play,
			EActorFxEmoteType.Stop
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Play", "Stop" };
	}
}
