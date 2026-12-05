using System;

namespace Aki.TDConfigMgr.Action;

public static class ERogueRewardReceiveTypeExtensions
{
	public static string ToEnumString(this ERogueRewardReceiveType value)
	{
		return value switch
		{
			ERogueRewardReceiveType.ReceiveByCount => "ReceiveByCount", 
			ERogueRewardReceiveType.ReceiveByEnergy => "ReceiveByEnergy", 
			_ => value.ToString(), 
		};
	}

	public static ERogueRewardReceiveType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERogueRewardReceiveType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERogueRewardReceiveType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERogueRewardReceiveType.ReceiveByCount;
			return false;
		}
		if (!(name == "ReceiveByCount"))
		{
			if (name == "ReceiveByEnergy")
			{
				value = ERogueRewardReceiveType.ReceiveByEnergy;
				return true;
			}
			value = ERogueRewardReceiveType.ReceiveByCount;
			return false;
		}
		value = ERogueRewardReceiveType.ReceiveByCount;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "ReceiveByCount", "ReceiveByEnergy" };
	}

	public static ERogueRewardReceiveType[] GetValues()
	{
		return new ERogueRewardReceiveType[2]
		{
			ERogueRewardReceiveType.ReceiveByCount,
			ERogueRewardReceiveType.ReceiveByEnergy
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "ReceiveByCount", "ReceiveByEnergy" };
	}
}
