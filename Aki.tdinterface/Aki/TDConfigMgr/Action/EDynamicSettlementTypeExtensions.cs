using System;

namespace Aki.TDConfigMgr.Action;

public static class EDynamicSettlementTypeExtensions
{
	public static string ToEnumString(this EDynamicSettlementType value)
	{
		return value switch
		{
			EDynamicSettlementType.Battle => "Battle", 
			EDynamicSettlementType.SoaringChallenge => "SoaringChallenge", 
			_ => value.ToString(), 
		};
	}

	public static EDynamicSettlementType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDynamicSettlementType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDynamicSettlementType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDynamicSettlementType.Battle;
			return false;
		}
		if (!(name == "Battle"))
		{
			if (name == "SoaringChallenge")
			{
				value = EDynamicSettlementType.SoaringChallenge;
				return true;
			}
			value = EDynamicSettlementType.Battle;
			return false;
		}
		value = EDynamicSettlementType.Battle;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Battle", "SoaringChallenge" };
	}

	public static EDynamicSettlementType[] GetValues()
	{
		return new EDynamicSettlementType[2]
		{
			EDynamicSettlementType.Battle,
			EDynamicSettlementType.SoaringChallenge
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Battle", "SoaringChallenge" };
	}
}
