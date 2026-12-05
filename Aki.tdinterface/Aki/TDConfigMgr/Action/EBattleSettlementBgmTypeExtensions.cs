using System;

namespace Aki.TDConfigMgr.Action;

public static class EBattleSettlementBgmTypeExtensions
{
	public static string ToEnumString(this EBattleSettlementBgmType value)
	{
		if (value == EBattleSettlementBgmType.BattleSoundWave)
		{
			return "BattleSoundWave";
		}
		return value.ToString();
	}

	public static EBattleSettlementBgmType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EBattleSettlementBgmType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EBattleSettlementBgmType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EBattleSettlementBgmType.BattleSoundWave;
			return false;
		}
		if (name == "BattleSoundWave")
		{
			value = EBattleSettlementBgmType.BattleSoundWave;
			return true;
		}
		value = EBattleSettlementBgmType.BattleSoundWave;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "BattleSoundWave" };
	}

	public static EBattleSettlementBgmType[] GetValues()
	{
		return new EBattleSettlementBgmType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "BattleSoundWave" };
	}
}
