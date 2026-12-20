using System;

namespace Aki.TDConfigMgr.Component;

public static class EHitBulletTypeExtensions
{
	public static string ToEnumString(this EHitBulletType value)
	{
		return value switch
		{
			EHitBulletType.OnlyDropAttack => "OnlyDropAttack", 
			EHitBulletType.CrystalAttack => "CrystalAttack", 
			EHitBulletType.PlayerAttack => "PlayerAttack", 
			EHitBulletType.FixedBulletId => "FixedBulletId", 
			EHitBulletType.AllCharacterAttack => "AllCharacterAttack", 
			EHitBulletType.PlayerOrThrenodianAttack => "PlayerOrThrenodianAttack", 
			EHitBulletType.MechaAttack => "MechaAttack", 
			_ => value.ToString(), 
		};
	}

	public static EHitBulletType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EHitBulletType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EHitBulletType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EHitBulletType.OnlyDropAttack;
			return false;
		}
		switch (name)
		{
		case "OnlyDropAttack":
			value = EHitBulletType.OnlyDropAttack;
			return true;
		case "CrystalAttack":
			value = EHitBulletType.CrystalAttack;
			return true;
		case "PlayerAttack":
			value = EHitBulletType.PlayerAttack;
			return true;
		case "FixedBulletId":
			value = EHitBulletType.FixedBulletId;
			return true;
		case "AllCharacterAttack":
			value = EHitBulletType.AllCharacterAttack;
			return true;
		case "PlayerOrThrenodianAttack":
			value = EHitBulletType.PlayerOrThrenodianAttack;
			return true;
		case "MechaAttack":
			value = EHitBulletType.MechaAttack;
			return true;
		default:
			value = EHitBulletType.OnlyDropAttack;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[7] { "OnlyDropAttack", "CrystalAttack", "PlayerAttack", "FixedBulletId", "AllCharacterAttack", "PlayerOrThrenodianAttack", "MechaAttack" };
	}

	public static EHitBulletType[] GetValues()
	{
		return new EHitBulletType[7]
		{
			EHitBulletType.OnlyDropAttack,
			EHitBulletType.CrystalAttack,
			EHitBulletType.PlayerAttack,
			EHitBulletType.FixedBulletId,
			EHitBulletType.AllCharacterAttack,
			EHitBulletType.PlayerOrThrenodianAttack,
			EHitBulletType.MechaAttack
		};
	}

	public static string[] GetNames()
	{
		return new string[7] { "OnlyDropAttack", "CrystalAttack", "PlayerAttack", "FixedBulletId", "AllCharacterAttack", "PlayerOrThrenodianAttack", "MechaAttack" };
	}
}
