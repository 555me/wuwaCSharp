using System;

namespace Aki.TDConfigMgr.Component;

public static class EInteractTurnAroundExtensions
{
	public static string ToEnumString(this EInteractTurnAround value)
	{
		return value switch
		{
			EInteractTurnAround.FaceEachOther => "FaceEachOther", 
			EInteractTurnAround.FaceEachOtherWithRecoveryImmediately => "FaceEachOtherWithRecoveryImmediately", 
			EInteractTurnAround.PlayerTurnToInteractor => "PlayerTurnToInteractor", 
			_ => value.ToString(), 
		};
	}

	public static EInteractTurnAround FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EInteractTurnAround 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EInteractTurnAround value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EInteractTurnAround.FaceEachOther;
			return false;
		}
		switch (name)
		{
		case "FaceEachOther":
			value = EInteractTurnAround.FaceEachOther;
			return true;
		case "FaceEachOtherWithRecoveryImmediately":
			value = EInteractTurnAround.FaceEachOtherWithRecoveryImmediately;
			return true;
		case "PlayerTurnToInteractor":
			value = EInteractTurnAround.PlayerTurnToInteractor;
			return true;
		default:
			value = EInteractTurnAround.FaceEachOther;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "FaceEachOther", "FaceEachOtherWithRecoveryImmediately", "PlayerTurnToInteractor" };
	}

	public static EInteractTurnAround[] GetValues()
	{
		return new EInteractTurnAround[3]
		{
			EInteractTurnAround.FaceEachOther,
			EInteractTurnAround.FaceEachOtherWithRecoveryImmediately,
			EInteractTurnAround.PlayerTurnToInteractor
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "FaceEachOther", "FaceEachOtherWithRecoveryImmediately", "PlayerTurnToInteractor" };
	}
}
